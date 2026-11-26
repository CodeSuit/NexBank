using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NexBank.DAL.Helpers;

namespace NexBank.DAL.Repositories
{
    public class ReportRepository
    {
        public DataTable GetBranchPerformance()
        {
            return Query(@"
                SELECT BranchCode, BranchName, RegionName, TotalCustomers, TotalAccounts,
                       TotalDeposits, TotalEmployees
                FROM dbo.vw_BranchPerformance
                ORDER BY TotalDeposits DESC");
        }

        public DataTable GetAccountSummary(int? branchId = null, int? customerId = null)
        {
            string sql = @"
                SELECT AccountNumber, CustomerCode, CustomerName, AccountType, AccountStatus,
                       CurrentBalance, AvailableBalance, BranchCode, BranchName, OpenedDate
                FROM dbo.vw_AccountSummary WHERE 1=1";
            if (branchId.HasValue) sql += " AND BranchId = @BranchId";
            if (customerId.HasValue) sql += " AND CustomerId = @CustomerId";
            sql += " ORDER BY AccountNumber";

            return Query(sql, cmd =>
            {
                if (branchId.HasValue) cmd.Parameters.AddWithValue("@BranchId", branchId.Value);
                if (customerId.HasValue) cmd.Parameters.AddWithValue("@CustomerId", customerId.Value);
            });
        }

        public DataTable GetTransactionHistory(int? accountId, DateTime? fromDate, DateTime? toDate, int? branchId, int maxRows = 5000)
        {
            string sql = @"
                SELECT TOP (@MaxRows)
                       AccountNumber, CustomerCode, CustomerName, TransactionReference, EntryType,
                       Amount, BalanceAfter, TransactionType, Narration, ValueDate, PostedAt, BranchCode
                FROM dbo.vw_TransactionHistory WHERE 1=1";
            if (accountId.HasValue) sql += " AND AccountId = @AccountId";
            if (branchId.HasValue) sql += " AND BranchCode IN (SELECT BranchCode FROM dbo.Branches WHERE BranchId = @BranchId)";
            if (fromDate.HasValue) sql += " AND PostedAt >= @FromDate";
            if (toDate.HasValue) sql += " AND PostedAt < DATEADD(day, 1, @ToDate)";
            sql += " ORDER BY PostedAt DESC";

            return Query(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@MaxRows", maxRows);
                if (accountId.HasValue) cmd.Parameters.AddWithValue("@AccountId", accountId.Value);
                if (branchId.HasValue) cmd.Parameters.AddWithValue("@BranchId", branchId.Value);
                if (fromDate.HasValue) cmd.Parameters.AddWithValue("@FromDate", fromDate.Value.Date);
                if (toDate.HasValue) cmd.Parameters.AddWithValue("@ToDate", toDate.Value.Date);
            });
        }

        public DataTable GetLoanPortfolio()
        {
            return Query(@"
                SELECT LoanNumber, CustomerName, CustomerCode, ProductName, PrincipalAmount,
                       OutstandingPrincipal, InterestRate, TenureMonths, EMIAmount,
                       LoanStatus, DisbursedAt, MaturityDate
                FROM dbo.vw_LoanPortfolio
                ORDER BY DisbursedAt DESC");
        }

        public DataTable GetPendingApprovals(int? branchId = null)
        {
            string sql = @"
                SELECT RequestReference, RequestType, EntityType, Amount, RequestedByUsername,
                       RequestedAt, BranchCode, RequiredApprovalLevel, CurrentApprovalLevel
                FROM dbo.vw_PendingApprovals WHERE 1=1";
            if (branchId.HasValue) sql += " AND BranchId = @BranchId";
            sql += " ORDER BY RequestedAt";

            return Query(sql, cmd =>
            {
                if (branchId.HasValue) cmd.Parameters.AddWithValue("@BranchId", branchId.Value);
            });
        }

        public DataTable GetLoginHistory(DateTime? fromDate, DateTime? toDate, int maxRows = 1000)
        {
            string sql = @"
                SELECT TOP (@MaxRows)
                       h.CreatedAt, u.Username, h.UsernameAttempt, h.LoginStatus, h.IpAddress, h.FailureReason
                FROM dbo.LoginHistory h
                LEFT JOIN dbo.Users u ON h.UserId = u.UserId
                WHERE 1=1";
            if (fromDate.HasValue) sql += " AND h.CreatedAt >= @FromDate";
            if (toDate.HasValue) sql += " AND h.CreatedAt < DATEADD(day, 1, @ToDate)";
            sql += " ORDER BY h.CreatedAt DESC";

            return Query(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@MaxRows", maxRows);
                if (fromDate.HasValue) cmd.Parameters.AddWithValue("@FromDate", fromDate.Value.Date);
                if (toDate.HasValue) cmd.Parameters.AddWithValue("@ToDate", toDate.Value.Date);
            });
        }

        public DataTable GetAuditEvents(DateTime? fromDate, DateTime? toDate, int maxRows = 1000)
        {
            string sql = @"
                SELECT TOP (@MaxRows)
                       a.CreatedAt, u.Username, a.Action, a.EntityType, a.EntityId, a.IpAddress
                FROM dbo.AuditLogs a
                LEFT JOIN dbo.Users u ON a.UserId = u.UserId
                WHERE 1=1";
            if (fromDate.HasValue) sql += " AND a.CreatedAt >= @FromDate";
            if (toDate.HasValue) sql += " AND a.CreatedAt < DATEADD(day, 1, @ToDate)";
            sql += " ORDER BY a.CreatedAt DESC";

            return Query(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@MaxRows", maxRows);
                if (fromDate.HasValue) cmd.Parameters.AddWithValue("@FromDate", fromDate.Value.Date);
                if (toDate.HasValue) cmd.Parameters.AddWithValue("@ToDate", toDate.Value.Date);
            });
        }

        private static DataTable Query(string sql, Action<SqlCommand> paramAction = null)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    paramAction?.Invoke(cmd);
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }
    }
}
