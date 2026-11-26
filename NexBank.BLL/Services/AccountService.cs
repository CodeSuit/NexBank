using System;
using System.Collections.Generic;
using NexBank.BLL.Models;
using NexBank.Common.Enums;
using NexBank.Common.Exceptions;
using NexBank.DAL.Repositories;
using System.Data;
using System.Data.SqlClient;
using NexBank.DAL.Helpers;

namespace NexBank.BLL.Services
{
    public class AccountService
    {
        private readonly AccountRepository _accountRepo;
        private readonly UserRepository _userRepo;
        private readonly CustomerRepository _customerRepo;

        public AccountService()
        {
            _accountRepo = new AccountRepository();
            _userRepo = new UserRepository();
            _customerRepo = new CustomerRepository();
        }

        public AccountInfo GetAccount(int accountId)
        {
            return _accountRepo.GetById(accountId);
        }

        public AccountInfo GetAccount(int accountId, AuthenticatedUser currentUser)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");

            var account = _accountRepo.GetById(accountId);
            if (account != null && currentUser.UserType == UserType.Customer)
            {
                var customer = _customerRepo.GetByUserId(currentUser.UserId);
                if (customer == null || account.CustomerId != customer.CustomerId)
                    throw new AuthorizationException("You do not have access to this account.");
            }
            return account;
        }

        public AccountInfo GetAccountByNumber(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                return null;
            return _accountRepo.GetByAccountNumber(accountNumber.Trim());
        }

        /// <summary>
        /// Customer can only see their own accounts. Ownership is enforced here.
        /// </summary>
        public List<AccountInfo> GetCustomerAccounts(int customerId, AuthenticatedUser currentUser)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");

            // Resolve customer ownership from the authenticated user, never from page input.
            if (currentUser.UserType == UserType.Customer)
            {
                var customer = _customerRepo.GetByUserId(currentUser.UserId);
                if (customer == null)
                    return new List<AccountInfo>();
                customerId = customer.CustomerId;
            }

            return _accountRepo.GetByCustomerId(customerId);
        }

        public List<AccountInfo> GetCustomerAccounts(AuthenticatedUser currentUser)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");
            var customer = _customerRepo.GetByUserId(currentUser.UserId);
            return customer == null ? new List<AccountInfo>() : _accountRepo.GetByCustomerId(customer.CustomerId);
        }

        public List<AccountInfo> GetBranchAccounts(int branchId, AuthenticatedUser currentUser)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");

            if (!currentUser.HasPermission("ACCT.VIEW_BRANCH") && !currentUser.HasPermission("ACCT.VIEW_OWN"))
                throw new AuthorizationException("You do not have permission to view branch accounts.");

            return _accountRepo.GetByBranchId(branchId);
        }

        public List<LedgerEntryInfo> GetTransactionHistory(int accountId, AuthenticatedUser currentUser, int maxRows = 50)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");

            var account = _accountRepo.GetById(accountId);
            if (account == null)
                throw new BusinessRuleException("Account not found.");

            if (currentUser.UserType == UserType.Customer)
            {
                var customer = _customerRepo.GetByUserId(currentUser.UserId);
                if (customer == null || account.CustomerId != customer.CustomerId)
                    throw new AuthorizationException("You do not have access to this account.");
            }

            return _accountRepo.GetLedgerEntries(accountId, maxRows);
        }

        /// <summary>
        /// Performs a simulated deposit. Uses atomic ledger stored procedure.
        /// </summary>
        private void EnsureEmployeeBranchAccess(AccountInfo account, AuthenticatedUser currentUser)
        {
            if (currentUser.UserType != UserType.Employee)
                return;
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(@"SELECT TOP 1 BranchId FROM dbo.Employees
                WHERE UserId=@UserId AND EmploymentStatus=1 AND BranchId IS NOT NULL", conn))
            {
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = currentUser.UserId;
                conn.Open();
                object branch = cmd.ExecuteScalar();
                if (branch == null || branch == DBNull.Value ||
                    Convert.ToInt32(branch) != account.BranchId)
                    throw new AuthorizationException("You can only transact on accounts assigned to your own branch.");
            }
        }

        public DepositResult Deposit(int accountId, decimal amount, string narration, AuthenticatedUser currentUser)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");

            if (!currentUser.HasPermission("ACCT.DEPOSIT"))
                throw new AuthorizationException("You do not have permission to perform deposits.");

            if (amount <= 0)
                throw new BusinessRuleException("Deposit amount must be greater than zero.");

            var account = _accountRepo.GetById(accountId);
            if (account == null)
                throw new BusinessRuleException("Account not found.");

            if (account.AccountStatus != AccountStatus.Active)
                throw new BusinessRuleException("Account is not active.");

            EnsureEmployeeBranchAccess(account, currentUser);

            string txnRef;
            decimal newBalance = _accountRepo.PostDeposit(accountId, amount, narration ?? "Cash deposit", currentUser.UserId, out txnRef);

            _userRepo.InsertAudit(currentUser.UserId, "DEPOSIT", "Account", accountId.ToString(),
                null, string.Format("Amount={0}, Ref={1}, NewBalance={2}", amount, txnRef, newBalance));

            return new DepositResult
            {
                Success = true,
                TransactionReference = txnRef,
                NewBalance = newBalance,
                Message = "Deposit completed successfully."
            };
        }

        /// <summary>
        /// Performs a simulated withdrawal. Uses atomic ledger stored procedure.
        /// </summary>
        public WithdrawalResult Withdraw(int accountId, decimal amount, string narration, AuthenticatedUser currentUser)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");

            if (!currentUser.HasPermission("ACCT.WITHDRAW"))
                throw new AuthorizationException("You do not have permission to perform withdrawals.");

            if (amount <= 0)
                throw new BusinessRuleException("Withdrawal amount must be greater than zero.");

            var account = _accountRepo.GetById(accountId);
            if (account == null)
                throw new BusinessRuleException("Account not found.");

            if (account.AccountStatus != AccountStatus.Active)
                throw new BusinessRuleException("Account is not active.");

            EnsureEmployeeBranchAccess(account, currentUser);

            if (account.AvailableBalance < amount)
                throw new InsufficientBalanceException();

            try
            {
                string txnRef;
                decimal newBalance = _accountRepo.PostWithdrawal(accountId, amount, narration ?? "Cash withdrawal", currentUser.UserId, out txnRef);

                _userRepo.InsertAudit(currentUser.UserId, "WITHDRAWAL", "Account", accountId.ToString(),
                    null, string.Format("Amount={0}, Ref={1}, NewBalance={2}", amount, txnRef, newBalance));

                return new WithdrawalResult
                {
                    Success = true,
                    TransactionReference = txnRef,
                    NewBalance = newBalance,
                    Message = "Withdrawal completed successfully."
                };
            }
            catch (Exception ex)
            {
                if (ex.Message != null && ex.Message.IndexOf("Insufficient balance", StringComparison.OrdinalIgnoreCase) >= 0)
                    throw new InsufficientBalanceException();
                throw;
            }
        }
    }

    public class DepositResult
    {
        public bool Success { get; set; }
        public string TransactionReference { get; set; }
        public decimal NewBalance { get; set; }
        public string Message { get; set; }
    }

    public class WithdrawalResult
    {
        public bool Success { get; set; }
        public string TransactionReference { get; set; }
        public decimal NewBalance { get; set; }
        public string Message { get; set; }
    }
}
