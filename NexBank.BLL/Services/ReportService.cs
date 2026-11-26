using System;
using System.Data;
using NexBank.BLL.Models;
using NexBank.Common.Constants;
using NexBank.Common.Exceptions;
using NexBank.DAL.Repositories;

namespace NexBank.BLL.Services
{
    public class ReportService
    {
        private readonly ReportRepository _repo = new ReportRepository();

        public DataTable BranchPerformance(AuthenticatedUser user)
        {
            EnsureReportAccess(user, PermissionCodes.ReportBranch, PermissionCodes.ReportBankWide, PermissionCodes.DashCeo);
            return _repo.GetBranchPerformance();
        }

        public DataTable AccountSummary(AuthenticatedUser user, int? branchId = null, int? customerId = null)
        {
            if (user == null) throw new AuthorizationException("Authentication required.");

            if (user.UserType == Common.Enums.UserType.Customer)
            {
                // Customers only their own – caller must pass correct customerId
                if (!user.HasPermission(PermissionCodes.AcctViewOwn))
                    throw new AuthorizationException("Not allowed.");
            }
            else if (!user.HasPermission(PermissionCodes.AcctViewBranch) &&
                     !user.HasPermission(PermissionCodes.ReportBranch) &&
                     !user.HasPermission(PermissionCodes.ReportBankWide))
            {
                throw new AuthorizationException("Not allowed to view account summary report.");
            }

            return _repo.GetAccountSummary(branchId, customerId);
        }

        public DataTable Transactions(AuthenticatedUser user, int? accountId, DateTime? from, DateTime? to, int? branchId)
        {
            if (user == null) throw new AuthorizationException("Authentication required.");
            return _repo.GetTransactionHistory(accountId, from, to, branchId);
        }

        public DataTable LoanPortfolio(AuthenticatedUser user)
        {
            EnsureReportAccess(user, PermissionCodes.LoanViewPortfolio, PermissionCodes.ReportBankWide, PermissionCodes.DashCeo);
            return _repo.GetLoanPortfolio();
        }

        public DataTable PendingApprovals(AuthenticatedUser user, int? branchId = null)
        {
            EnsureReportAccess(user, PermissionCodes.ApprView, PermissionCodes.ReportBranch);
            return _repo.GetPendingApprovals(branchId);
        }

        public DataTable LoginHistory(AuthenticatedUser user, DateTime? from, DateTime? to)
        {
            EnsureReportAccess(user, PermissionCodes.AdminAuditView, PermissionCodes.ReportAudit);
            return _repo.GetLoginHistory(from, to);
        }

        public DataTable AuditEvents(AuthenticatedUser user, DateTime? from, DateTime? to)
        {
            EnsureReportAccess(user, PermissionCodes.AdminAuditView, PermissionCodes.ReportAudit);
            return _repo.GetAuditEvents(from, to);
        }

        private static void EnsureReportAccess(AuthenticatedUser user, params string[] anyOf)
        {
            if (user == null) throw new AuthorizationException("Authentication required.");
            foreach (var p in anyOf)
            {
                if (user.HasPermission(p)) return;
            }
            throw new AuthorizationException("You do not have permission to run this report.");
        }
    }
}
