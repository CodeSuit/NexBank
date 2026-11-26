using System;
using System.Collections.Generic;
using NexBank.BLL.Models;
using NexBank.Common.Constants;
using NexBank.Common.Enums;
using NexBank.Common.Exceptions;
using NexBank.DAL.Repositories;
using System.Data;
using System.Data.SqlClient;
using NexBank.DAL.Helpers;

namespace NexBank.BLL.Services
{
    public class TransferService
    {
        private readonly TransferRepository _transferRepo;
        private readonly AccountRepository _accountRepo;
        private readonly UserRepository _userRepo;

        public TransferService()
        {
            _transferRepo = new TransferRepository();
            _accountRepo = new AccountRepository();
            _userRepo = new UserRepository();
        }

        /// <summary>
        /// Initiates an internal transfer between two accounts.
        /// High-value transfers require maker-checker approval.
        /// Uses idempotency key to prevent duplicates.
        /// </summary>
        public TransferResult InitiateInternalTransfer(
            string fromAccountNumber,
            string toAccountNumber,
            decimal amount,
            string narration,
            string idempotencyKey,
            AuthenticatedUser currentUser)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");

            if (!currentUser.HasPermission(PermissionCodes.XferInitiate) &&
                !currentUser.HasPermission(PermissionCodes.AcctDeposit)) // employees may also initiate
            {
                // Customers need XFER.INITIATE
                if (currentUser.UserType == UserType.Customer && !currentUser.HasPermission(PermissionCodes.XferInitiate))
                    throw new AuthorizationException("You do not have permission to initiate transfers.");
            }

            if (amount <= 0)
                throw new BusinessRuleException("Transfer amount must be greater than zero.");

            if (string.IsNullOrWhiteSpace(idempotencyKey))
                idempotencyKey = Guid.NewGuid().ToString("N");

            var fromAccount = _accountRepo.GetByAccountNumber(fromAccountNumber);
            if (fromAccount == null)
                throw new BusinessRuleException("Source account not found.");

            var toAccount = _accountRepo.GetByAccountNumber(toAccountNumber);
            if (toAccount == null)
                throw new BusinessRuleException("Destination account not found.");

            if (fromAccount.AccountId == toAccount.AccountId)
                throw new BusinessRuleException("Source and destination accounts must be different.");

            if (fromAccount.AccountStatus != AccountStatus.Active || toAccount.AccountStatus != AccountStatus.Active)
                throw new BusinessRuleException("Both accounts must be active.");

            if (fromAccount.AvailableBalance < amount)
                throw new InsufficientBalanceException();

            // Create transfer record (idempotent)
            string transferRef;
            byte status;
            var transfer = _transferRepo.Create(
                fromAccount.AccountId,
                toAccount.AccountId,
                amount,
                TransferType.Internal,
                idempotencyKey,
                narration ?? "Internal fund transfer",
                currentUser.UserId,
                out transferRef,
                out status);

            // High-value → require approval
            if (amount >= AppConstants.HighValueTransferThreshold)
            {
                string aprRef;
                int approvalId = _transferRepo.CreateApproval(
                    "HighValueTransfer",
                    "Transfer",
                    transfer.TransferId,
                    amount,
                    currentUser.UserId,
                    fromAccount.BranchId,
                    1, // one level approval for demo
                    "High-value transfer requires approval",
                    out aprRef);

                // Update transfer status conceptually to PendingApproval (status already Initiated=0;
                // in full version we would update Status = 1)
                _userRepo.InsertAudit(currentUser.UserId, "TRANSFER_PENDING_APPROVAL", "Transfer",
                    transfer.TransferId.ToString(), null,
                    string.Format("Amount={0}, Ref={1}, Approval={2}", amount, transferRef, aprRef));

                return new TransferResult
                {
                    Success = true,
                    RequiresApproval = true,
                    TransferId = transfer.TransferId,
                    TransferReference = transferRef,
                    ApprovalReference = aprRef,
                    Message = "Transfer submitted for approval (high-value)."
                };
            }

            // Low-value → complete immediately
            try
            {
                _transferRepo.CompleteInternal(transfer.TransferId, currentUser.UserId);

                _userRepo.InsertAudit(currentUser.UserId, "TRANSFER_COMPLETED", "Transfer",
                    transfer.TransferId.ToString(), null,
                    string.Format("Amount={0}, Ref={1}", amount, transferRef));

                return new TransferResult
                {
                    Success = true,
                    RequiresApproval = false,
                    TransferId = transfer.TransferId,
                    TransferReference = transferRef,
                    Message = "Transfer completed successfully."
                };
            }
            catch (Exception ex)
            {
                if (ex.Message != null && ex.Message.IndexOf("Insufficient balance", StringComparison.OrdinalIgnoreCase) >= 0)
                    throw new InsufficientBalanceException();
                throw new BusinessRuleException("Transfer failed: " + ex.Message);
            }
        }

        public List<ApprovalRequestInfo> GetPendingApprovals(AuthenticatedUser currentUser, int? branchId = null)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");

            if (!currentUser.HasPermission(PermissionCodes.ApprView) &&
                !currentUser.HasPermission(PermissionCodes.ApprDecide) &&
                !currentUser.HasPermission(PermissionCodes.XferApprove))
            {
                throw new AuthorizationException("You do not have permission to view approvals.");
            }

            return _transferRepo.GetPendingApprovals(branchId);
        }

        public ApprovalDecisionResult DecideApproval(int approvalRequestId, bool approve, string remarks, AuthenticatedUser currentUser)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");

            if (!currentUser.HasPermission(PermissionCodes.ApprDecide) &&
                !currentUser.HasPermission(PermissionCodes.XferApprove))
            {
                throw new AuthorizationException("You do not have permission to decide approvals.");
            }

            var request = _transferRepo.GetApprovalById(approvalRequestId);
            if (request == null)
                throw new BusinessRuleException("Approval request not found.");

            if (request.CurrentStatus != ApprovalStatus.Pending)
                throw new BusinessRuleException("Request is not pending.");

            // Branch Managers may decide only requests belonging to their own assigned branch.
            if (currentUser.HasAnyRole("BRANCH_MGR"))
            {
                int? assignedBranch = null;
                using (var conn = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(@"SELECT TOP 1 BranchId FROM dbo.Employees
                    WHERE UserId=@UserId AND EmploymentStatus=1 AND BranchId IS NOT NULL", conn))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = currentUser.UserId;
                    conn.Open();
                    object value = cmd.ExecuteScalar();
                    if (value != null && value != DBNull.Value)
                        assignedBranch = Convert.ToInt32(value);
                }
                if (!assignedBranch.HasValue || !request.BranchId.HasValue ||
                    assignedBranch.Value != request.BranchId.Value)
                    throw new AuthorizationException("You can only approve requests assigned to your own branch.");
            }

            // Self-approval is blocked inside the stored procedure as well
            if (request.RequestedBy == currentUser.UserId)
                throw new BusinessRuleException("You cannot approve your own request.");

            byte action = approve ? (byte)ApprovalAction.Approved : (byte)ApprovalAction.Rejected;
            _transferRepo.DecideApproval(approvalRequestId, action, currentUser.UserId, remarks);

            // If approved and entity is Transfer → complete it
            if (approve && request.EntityType == "Transfer")
            {
                try
                {
                    _transferRepo.CompleteInternal(request.EntityId, currentUser.UserId);
                    _userRepo.InsertAudit(currentUser.UserId, "TRANSFER_APPROVED_COMPLETED", "Transfer",
                        request.EntityId.ToString(), null, "Approved and posted");
                }
                catch (Exception ex)
                {
                    return new ApprovalDecisionResult
                    {
                        Success = true,
                        Message = "Approved, but transfer posting failed: " + ex.Message
                    };
                }
            }

            _userRepo.InsertAudit(currentUser.UserId, approve ? "APPROVAL_APPROVED" : "APPROVAL_REJECTED",
                "ApprovalRequest", approvalRequestId.ToString(), null, remarks);

            return new ApprovalDecisionResult
            {
                Success = true,
                Message = approve ? "Request approved successfully." : "Request rejected."
            };
        }

        public List<TransferInfo> GetAccountTransfers(int accountId, AuthenticatedUser currentUser)
        {
            if (currentUser == null)
                throw new AuthorizationException("Authentication required.");
            return _transferRepo.GetByAccountId(accountId);
        }
    }

    public class TransferResult
    {
        public bool Success { get; set; }
        public bool RequiresApproval { get; set; }
        public long TransferId { get; set; }
        public string TransferReference { get; set; }
        public string ApprovalReference { get; set; }
        public string Message { get; set; }
    }

    public class ApprovalDecisionResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
