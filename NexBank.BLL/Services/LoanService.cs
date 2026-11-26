using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using NexBank.BLL.Models;
using NexBank.Common.Constants;
using NexBank.Common.Enums;
using NexBank.Common.Exceptions;
using NexBank.DAL.Repositories;
using NexBank.DAL.Helpers;

namespace NexBank.BLL.Services
{
    /// <summary>
    /// Loan application, review and repayment schedule services.
    /// </summary>
    public class LoanService
    {
        private readonly LoanRepository _loanRepo = new LoanRepository();
        private readonly AccountRepository _accountRepo = new AccountRepository();
        private readonly UserRepository _userRepo = new UserRepository();
        private readonly TransferRepository _transferRepo = new TransferRepository();
        private readonly CustomerRepository _customerRepo = new CustomerRepository();

        public List<LoanProductInfo> GetProducts()
        {
            return _loanRepo.GetActiveProducts();
        }

        public LoanApplicationResult Apply(int customerId, int productId, decimal amount, int tenureMonths,
            string purpose, int? branchId, AuthenticatedUser currentUser)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");

            if (!currentUser.HasPermission(PermissionCodes.LoanApply) && currentUser.UserType != UserType.Customer)
                throw new AuthorizationException("You do not have permission to apply for a loan.");

            if (currentUser.UserType == UserType.Customer)
            {
                var customer = _customerRepo.GetByUserId(currentUser.UserId);
                if (customer == null)
                    throw new BusinessRuleException("Customer profile not found.");
                customerId = customer.CustomerId;
                branchId = customer.BranchId;
            }

            var product = _loanRepo.GetProductById(productId);
            if (product == null || !product.IsActive)
                throw new BusinessRuleException("Invalid or inactive loan product.");

            if (amount < product.MinAmount || amount > product.MaxAmount)
                throw new BusinessRuleException(string.Format("Amount must be between {0:N0} and {1:N0}.", product.MinAmount, product.MaxAmount));

            if (tenureMonths < product.MinTenureMonths || tenureMonths > product.MaxTenureMonths)
                throw new BusinessRuleException(string.Format("Tenure must be between {0} and {1} months.", product.MinTenureMonths, product.MaxTenureMonths));

            string appNo;
            int appId = _loanRepo.CreateApplication(customerId, productId, amount, tenureMonths, purpose, branchId, currentUser.UserId, out appNo);

            // Optional: create approval request for higher amounts
            if (amount >= 500000m)
            {
                string aprRef;
                _transferRepo.CreateApproval("LoanApproval", "LoanApplication", appId, amount,
                    currentUser.UserId, branchId, 1, "Loan application requires approval", out aprRef);
            }

            _userRepo.InsertAudit(currentUser.UserId, "LOAN_APPLY", "LoanApplication", appId.ToString(),
                null, string.Format("Product={0}, Amount={1}, Tenure={2}", product.ProductCode, amount, tenureMonths));

            decimal emi = CalculateEMI(amount, product.InterestRate, tenureMonths);

            return new LoanApplicationResult
            {
                Success = true,
                ApplicationId = appId,
                ApplicationNumber = appNo,
                EstimatedEMI = emi,
                InterestRate = product.InterestRate,
                Message = "Loan application submitted successfully."
            };
        }

        public LoanApplicationResult Apply(int productId, decimal amount, int tenureMonths,
            string purpose, AuthenticatedUser currentUser)
        {
            return Apply(0, productId, amount, tenureMonths, purpose, null, currentUser);
        }

        public List<LoanApplicationInfo> GetMyApplications(int customerId, AuthenticatedUser currentUser)
        {
            if (currentUser == null) throw new AuthorizationException("Authentication required.");
            customerId = ResolveCustomerId(customerId, currentUser);
            return _loanRepo.GetApplicationsByCustomer(customerId);
        }

        public List<LoanApplicationInfo> GetMyApplications(AuthenticatedUser currentUser)
        {
            return GetMyApplications(0, currentUser);
        }

        public List<LoanApplicationInfo> GetPendingApplications(AuthenticatedUser currentUser, int? branchId = null)
        {
            if (currentUser == null) throw new AuthorizationException("Authentication required.");
            if (!currentUser.HasPermission(PermissionCodes.LoanReview) && !currentUser.HasPermission(PermissionCodes.LoanApprove))
                throw new AuthorizationException("You do not have permission to review loan applications.");

            return _loanRepo.GetPendingApplications(branchId);
        }

        /// <summary>
        /// Approve and optionally disburse (credit customer account via ledger).
        /// Status 3 = Approved, 5 = Disbursed.
        /// </summary>
        public LoanDecisionResult ApproveAndDisburse(int applicationId, decimal? approvedAmount, int? approvedTenure,
            string remarks, int? disbursementAccountId, AuthenticatedUser currentUser)
        {
            if (currentUser == null) throw new AuthorizationException("Authentication required.");
            if (!currentUser.HasPermission(PermissionCodes.LoanApprove) && !currentUser.HasPermission(PermissionCodes.LoanReview))
                throw new AuthorizationException("You do not have permission to approve loans.");

            var app = _loanRepo.GetApplicationById(applicationId);
            if (app == null) throw new BusinessRuleException("Application not found.");
            if (app.ApplicationStatus != 1 && app.ApplicationStatus != 2)
                throw new BusinessRuleException("Application is not in a reviewable state.");

            var product = _loanRepo.GetProductById(app.LoanProductId);
            decimal principal = approvedAmount ?? app.RequestedAmount;
            int tenure = approvedTenure ?? app.RequestedTenureMonths;
            decimal rate = product.InterestRate;

            if (principal < product.MinAmount || principal > product.MaxAmount)
                throw new BusinessRuleException("Approved amount outside product limits.");

            decimal emi = CalculateEMI(principal, rate, tenure);
            DateTime maturity = DateTime.UtcNow.Date.AddMonths(tenure);

            // Mark approved
            _loanRepo.UpdateApplicationStatus(applicationId, 3, currentUser.UserId, principal, tenure, rate, remarks);

            // Create loan + schedule
            string loanNo;
            int loanId = _loanRepo.CreateLoan(applicationId, app.CustomerId, disbursementAccountId,
                principal, rate, tenure, emi, maturity, out loanNo);

            var schedule = BuildRepaymentSchedule(loanId, principal, rate, tenure, emi, DateTime.UtcNow.Date);
            _loanRepo.InsertRepaymentSchedule(loanId, schedule);

            // Simulate disbursement: credit customer account if provided
            if (disbursementAccountId.HasValue)
            {
                try
                {
                    string txnRef;
                    _accountRepo.PostDeposit(disbursementAccountId.Value, principal,
                        "Loan disbursement " + loanNo + " (simulated)", currentUser.UserId, out txnRef);

                    _loanRepo.UpdateApplicationStatus(applicationId, 5, currentUser.UserId, principal, tenure, rate,
                        (remarks ?? "") + " | Disbursed Ref: " + txnRef);
                }
                catch (Exception ex)
                {
                    _userRepo.InsertAudit(currentUser.UserId, "LOAN_DISBURSE_FAILED", "Loan", loanId.ToString(), null, ex.Message);
                    return new LoanDecisionResult
                    {
                        Success = true,
                        LoanId = loanId,
                        LoanNumber = loanNo,
                        EMIAmount = emi,
                        Message = "Loan approved and schedule created, but disbursement failed: " + ex.Message
                    };
                }
            }

            _userRepo.InsertAudit(currentUser.UserId, "LOAN_APPROVED", "Loan", loanId.ToString(), null,
                string.Format("Principal={0}, EMI={1}, LoanNo={2}", principal, emi, loanNo));

            return new LoanDecisionResult
            {
                Success = true,
                LoanId = loanId,
                LoanNumber = loanNo,
                EMIAmount = emi,
                Message = "Loan approved" + (disbursementAccountId.HasValue ? " and disbursed (simulated)." : ".")
            };
        }

        public LoanDecisionResult Reject(int applicationId, string remarks, AuthenticatedUser currentUser)
        {
            if (currentUser == null) throw new AuthorizationException("Authentication required.");
            if (!currentUser.HasPermission(PermissionCodes.LoanApprove) && !currentUser.HasPermission(PermissionCodes.LoanReview))
                throw new AuthorizationException("You do not have permission to reject loans.");

            var app = _loanRepo.GetApplicationById(applicationId);
            if (app == null) throw new BusinessRuleException("Application not found.");

            _loanRepo.UpdateApplicationStatus(applicationId, 4, currentUser.UserId, null, null, null, remarks);
            _userRepo.InsertAudit(currentUser.UserId, "LOAN_REJECTED", "LoanApplication", applicationId.ToString(), null, remarks);

            return new LoanDecisionResult { Success = true, Message = "Application rejected." };
        }

        public List<LoanInfo> GetMyLoans(int customerId, AuthenticatedUser currentUser)
        {
            if (currentUser == null) throw new AuthorizationException("Authentication required.");
            customerId = ResolveCustomerId(customerId, currentUser);
            return _loanRepo.GetLoansByCustomer(customerId);
        }

        public List<LoanInfo> GetMyLoans(AuthenticatedUser currentUser)
        {
            return GetMyLoans(0, currentUser);
        }

        public List<LoanInfo> GetBranchLoans(string searchText, AuthenticatedUser currentUser)
        {
            if (currentUser == null) throw new AuthorizationException("Authentication required.");
            if (currentUser.UserType != UserType.Employee || !currentUser.HasPermission(PermissionCodes.LoanEmiPay))
                throw new AuthorizationException("You do not have permission to process branch EMI payments.");

            int? branchId = _loanRepo.GetActiveEmployeeBranchId(currentUser.UserId);
            if (!branchId.HasValue)
                throw new AuthorizationException("Your active employee profile has no branch assignment.");

            return _loanRepo.GetLoansByBranch(branchId.Value, searchText);
        }

        public LoanInfo GetLoan(int loanId, AuthenticatedUser currentUser)
        {
            if (currentUser == null) throw new AuthorizationException("Authentication required.");
            EnsureLoanAccess(loanId, currentUser);
            return _loanRepo.GetLoanById(loanId);
        }

        public List<LoanRepaymentInfo> GetSchedule(int loanId, AuthenticatedUser currentUser)
        {
            if (currentUser == null) throw new AuthorizationException("Authentication required.");
            EnsureLoanAccess(loanId, currentUser);
            return _loanRepo.GetRepaymentSchedule(loanId);
        }

        /// <summary>
        /// Standard EMI formula using the reducing-balance method.
        /// EMI = P * r * (1+r)^n / ((1+r)^n - 1) where r = monthly rate.
        /// </summary>
        public static decimal CalculateEMI(decimal principal, decimal annualRatePercent, int tenureMonths)
        {
            if (principal <= 0 || tenureMonths <= 0) return 0;
            if (annualRatePercent <= 0) return Math.Round(principal / tenureMonths, 2);

            double p = (double)principal;
            double r = (double)annualRatePercent / 12.0 / 100.0;
            double n = tenureMonths;
            double emi = p * r * Math.Pow(1 + r, n) / (Math.Pow(1 + r, n) - 1);
            return Math.Round((decimal)emi, 2);
        }

        private int ResolveCustomerId(int requestedCustomerId, AuthenticatedUser currentUser)
        {
            if (currentUser.UserType != UserType.Customer)
                return requestedCustomerId;

            var customer = _customerRepo.GetByUserId(currentUser.UserId);
            if (customer == null)
                throw new BusinessRuleException("Customer profile not found.");
            return customer.CustomerId;
        }

        public static List<LoanRepaymentInfo> BuildRepaymentSchedule(int loanId, decimal principal,
            decimal annualRatePercent, int tenureMonths, decimal emi, DateTime startDate)
        {
            var schedule = new List<LoanRepaymentInfo>();
            decimal outstanding = principal;
            double monthlyRate = (double)annualRatePercent / 12.0 / 100.0;

            for (int i = 1; i <= tenureMonths; i++)
            {
                decimal interest = Math.Round(outstanding * (decimal)monthlyRate, 2);
                decimal principalComp = emi - interest;
                if (i == tenureMonths)
                {
                    // Last installment: adjust to clear outstanding
                    principalComp = outstanding;
                    emi = principalComp + interest;
                }
                if (principalComp > outstanding) principalComp = outstanding;

                schedule.Add(new LoanRepaymentInfo
                {
                    LoanId = loanId,
                    InstallmentNumber = i,
                    DueDate = startDate.AddMonths(i),
                    PrincipalComponent = Math.Round(principalComp, 2),
                    InterestComponent = interest,
                    TotalDue = Math.Round(principalComp + interest, 2),
                    AmountPaid = 0,
                    Status = 0
                });

                outstanding -= principalComp;
                if (outstanding < 0) outstanding = 0;
            }
            return schedule;
        }

        /// <summary>
        /// Pay a loan installment by debiting the customer account (simulated ledger withdrawal).
        /// </summary>
        public string PayInstallment(int loanId, int installmentNumber, int fromAccountId,
            AuthenticatedUser user, bool staffAssisted = false)
        {
            if (user == null)
                throw new AuthorizationException("Authentication required.");

            bool isStaffAssisted = EnsureLoanAccess(loanId, user);
            if (isStaffAssisted && !staffAssisted)
                throw new AuthorizationException("Confirm that the customer authorized this branch-assisted debit.");
            if (!isStaffAssisted && staffAssisted)
                throw new AuthorizationException("Customer portal payments cannot be marked as staff-assisted.");

            try
            {
                return _loanRepo.PayInstallment(loanId, installmentNumber, fromAccountId,
                    user.UserId, isStaffAssisted);
            }
            catch (SqlException ex)
            {
                switch (ex.Number)
                {
                    case 50005:
                        throw new BusinessRuleException("The selected account does not have enough available balance for this EMI.");
                    case 51001:
                        throw new BusinessRuleException("Loan not found.");
                    case 51002:
                        throw new BusinessRuleException("Only active loans can receive EMI payments.");
                    case 51003:
                        throw new AuthorizationException("Your login is no longer active. Sign in again.");
                    case 51004:
                        throw new AuthorizationException("This customer login cannot pay this loan.");
                    case 51005:
                        throw new AuthorizationException("Your branch role cannot process payments for this loan.");
                    case 51007:
                        throw new BusinessRuleException("Choose an active savings or current account owned by this customer.");
                    case 51008:
                        throw new BusinessRuleException("Installment not found.");
                    case 51009:
                        throw new BusinessRuleException("This installment is already paid or cannot be paid in full.");
                    case 51010:
                        throw new BusinessRuleException("Pay installments in schedule order, starting with the earliest unpaid installment.");
                    case 51011:
                    case 51012:
                        throw new BusinessRuleException("The loan changed during payment. Refresh the schedule before retrying.");
                    default:
                        throw;
                }
            }
        }

        private bool EnsureLoanAccess(int loanId, AuthenticatedUser user)
        {
            if (user.UserType == UserType.Customer)
            {
                if (!user.HasPermission(PermissionCodes.LoanApply) ||
                    !_loanRepo.CanCustomerAccessLoan(loanId, user.UserId))
                    throw new AuthorizationException("This loan is not available to your customer login.");
                return false;
            }

            if (user.UserType == UserType.Employee && user.HasPermission(PermissionCodes.LoanEmiPay) &&
                _loanRepo.CanEmployeeAccessLoan(loanId, user.UserId))
                return true;

            throw new AuthorizationException("You do not have access to this loan.");
        }
    }

    public class LoanApplicationResult
    {
        public bool Success { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationNumber { get; set; }
        public decimal EstimatedEMI { get; set; }
        public decimal InterestRate { get; set; }
        public string Message { get; set; }
    }

    public class LoanDecisionResult
    {
        public bool Success { get; set; }
        public int LoanId { get; set; }
        public string LoanNumber { get; set; }
        public decimal EMIAmount { get; set; }
        public string Message { get; set; }
    }
}
