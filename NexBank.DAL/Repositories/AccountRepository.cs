
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NexBank.Common.Enums;
using NexBank.DAL.Helpers;

namespace NexBank.DAL.Repositories
{
    public class AccountInfo
    {
        public int AccountId { get; set; }
        public string AccountNumber { get; set; }
        public int CustomerId { get; set; }
        public int BranchId { get; set; }
        public AccountType AccountType { get; set; }
        public string CurrencyCode { get; set; }
        public AccountStatus AccountStatus { get; set; }
        public DateTime? OpenedDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        public decimal? InterestRate { get; set; }
        public decimal MinimumBalance { get; set; }
        public decimal? DailyWithdrawalLimit { get; set; }
        public decimal? DailyTransferLimit { get; set; }
        public decimal CurrentBalance { get; set; }
        public decimal AvailableBalance { get; set; }
        public DateTime? LastTransactionAt { get; set; }
        public DateTime CreatedAt { get; set; }

        public string BranchName { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string IFSCCode { get; set; }
        public string BranchCode { get; set; }
        public string BranchAddress { get; set; }
    }

    public class LedgerEntryInfo
    {
        public long LedgerEntryId { get; set; }
        public int AccountId { get; set; }
        public string TransactionReference { get; set; }
        public string EntryType { get; set; }
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string TransactionType { get; set; }
        public string Narration { get; set; }
        public DateTime ValueDate { get; set; }
        public DateTime PostedAt { get; set; }
        public int? PostedBy { get; set; }
    }

    public class AccountRepository
    {
        // =====================================================
        // GET ACCOUNT BY ID
        // =====================================================

        public AccountInfo GetById(int accountId)
        {
            const string sql = @"
                SELECT
                    a.AccountId,
                    a.AccountNumber,
                    a.CustomerId,
                    a.BranchId,
                    a.AccountType,
                    a.CurrencyCode,
                    a.AccountStatus,
                    a.OpenedDate,
                    a.ClosedDate,
                    a.InterestRate,
                    a.MinimumBalance,
                    a.DailyWithdrawalLimit,
                    a.DailyTransferLimit,
                    a.CurrentBalance,
                    a.AvailableBalance,
                    a.LastTransactionAt,
                    a.CreatedAt,
                    c.CustomerCode,
                   CASE
    WHEN c.CustomerType = 1 THEN
        LTRIM(RTRIM(CONCAT(
            c.FirstName, ' ',
            c.MiddleName, ' ',
            c.LastName
        )))
    ELSE
        c.BusinessName
END AS CustomerName,
                    b.BranchName,
                    b.IFSCCode,
                    b.BranchCode,
                    LTRIM(RTRIM(CONCAT(
                        b.AddressLine1, ' ',
                        ISNULL(b.AddressLine2, ''), ' ',
                        b.City, ', ',
                        b.State, ' ',
                        b.PostalCode
                    ))) AS BranchAddress
                FROM dbo.Accounts a
                INNER JOIN dbo.Customers c
                    ON c.CustomerId = a.CustomerId
                INNER JOIN dbo.Branches b
                    ON b.BranchId = a.BranchId
                WHERE a.AccountId = @AccountId;";

            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@AccountId", SqlDbType.Int).Value =
                    accountId;

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? MapAccount(reader) : null;
                }
            }
        }

        // =====================================================
        // GET ACCOUNT BY ACCOUNT NUMBER
        // =====================================================

        public AccountInfo GetByAccountNumber(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                return null;

            const string sql = @"
                SELECT
                    a.AccountId,
                    a.AccountNumber,
                    a.CustomerId,
                    a.BranchId,
                    a.AccountType,
                    a.CurrencyCode,
                    a.AccountStatus,
                    a.OpenedDate,
                    a.ClosedDate,
                    a.InterestRate,
                    a.MinimumBalance,
                    a.DailyWithdrawalLimit,
                    a.DailyTransferLimit,
                    a.CurrentBalance,
                    a.AvailableBalance,
                    a.LastTransactionAt,
                    a.CreatedAt,
                    c.CustomerCode,
                   CASE
    WHEN c.CustomerType = 1 THEN
        LTRIM(RTRIM(CONCAT(
            c.FirstName, ' ',
            c.MiddleName, ' ',
            c.LastName
        )))
    ELSE
        c.BusinessName
END AS CustomerName,
                    b.BranchName,
                    b.IFSCCode,
                    b.BranchCode,
                    LTRIM(RTRIM(CONCAT(
                        b.AddressLine1, ' ',
                        ISNULL(b.AddressLine2, ''), ' ',
                        b.City, ', ',
                        b.State, ' ',
                        b.PostalCode
                    ))) AS BranchAddress
                FROM dbo.Accounts a
                INNER JOIN dbo.Customers c
                    ON c.CustomerId = a.CustomerId
                INNER JOIN dbo.Branches b
                    ON b.BranchId = a.BranchId
                WHERE a.AccountNumber = @AccountNumber;";

            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@AccountNumber",
                    SqlDbType.NVarChar,
                    20
                ).Value = accountNumber.Trim();

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? MapAccount(reader) : null;
                }
            }
        }

        // =====================================================
        // GET ACCOUNTS BY CUSTOMER
        // =====================================================

        public List<AccountInfo> GetByCustomerId(int customerId)
        {
            const string sql = @"
                SELECT
                    a.*,
                    c.CustomerCode,
                    CASE
    WHEN c.CustomerType = 1 THEN
        LTRIM(RTRIM(CONCAT(
            c.FirstName, ' ',
            c.MiddleName, ' ',
            c.LastName
        )))
    ELSE
        c.BusinessName
END AS CustomerName,
                    b.BranchName,
                    b.IFSCCode,
                    b.BranchCode,
                    LTRIM(RTRIM(CONCAT(
                        b.AddressLine1, ' ',
                        ISNULL(b.AddressLine2, ''), ' ',
                        b.City, ', ',
                        b.State, ' ',
                        b.PostalCode
                    ))) AS BranchAddress
                FROM dbo.Accounts a
                INNER JOIN dbo.Customers c
                    ON c.CustomerId = a.CustomerId
                INNER JOIN dbo.Branches b
                    ON b.BranchId = a.BranchId
                WHERE a.CustomerId = @Id
                ORDER BY a.CreatedAt DESC;";

            return GetAccounts(sql, customerId);
        }

        // =====================================================
        // GET ACCOUNTS BY BRANCH
        // =====================================================

        public List<AccountInfo> GetByBranchId(int branchId)
        {
            const string sql = @"
                SELECT
                    a.*,
                    c.CustomerCode,
                    CASE
    WHEN c.CustomerType = 1 THEN
        LTRIM(RTRIM(CONCAT(
            c.FirstName, ' ',
            c.MiddleName, ' ',
            c.LastName
        )))
    ELSE
        c.BusinessName
END AS CustomerName,
                    b.BranchName,
                    b.IFSCCode,
                    b.BranchCode,
                    LTRIM(RTRIM(CONCAT(
                        b.AddressLine1, ' ',
                        ISNULL(b.AddressLine2, ''), ' ',
                        b.City, ', ',
                        b.State, ' ',
                        b.PostalCode
                    ))) AS BranchAddress
                FROM dbo.Accounts a
                INNER JOIN dbo.Customers c
                    ON c.CustomerId = a.CustomerId
                INNER JOIN dbo.Branches b
                    ON b.BranchId = a.BranchId
                WHERE a.BranchId = @Id
                ORDER BY a.CreatedAt DESC;";

            return GetAccounts(sql, branchId);
        }

        // =====================================================
        // COMMON ACCOUNT LIST METHOD
        // =====================================================

        private static List<AccountInfo> GetAccounts(string sql, int id)
        {
            var results = new List<AccountInfo>();

            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(MapAccount(reader));
                    }
                }
            }

            return results;
        }

        // =====================================================
        // GET ACCOUNT LEDGER / PASSBOOK ENTRIES
        // =====================================================

        public List<LedgerEntryInfo> GetLedgerEntries(
            int accountId,
            int maxRows)
        {
            var results = new List<LedgerEntryInfo>();

            if (maxRows < 1)
                maxRows = 1;

            if (maxRows > 500)
                maxRows = 500;

            const string sql = @"
                SELECT TOP (@MaxRows)
                    LedgerEntryId,
                    AccountId,
                    TransactionReference,
                    EntryType,
                    Amount,
                    BalanceAfter,
                    TransactionType,
                    Narration,
                    ValueDate,
                    PostedAt,
                    PostedBy
                FROM dbo.AccountLedger
                WHERE AccountId = @AccountId
                ORDER BY PostedAt DESC, LedgerEntryId DESC;";

            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaxRows", SqlDbType.Int).Value =
                    maxRows;

                cmd.Parameters.Add("@AccountId", SqlDbType.Int).Value =
                    accountId;

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(new LedgerEntryInfo
                        {
                            LedgerEntryId =
                                Convert.ToInt64(reader["LedgerEntryId"]),

                            AccountId =
                                Convert.ToInt32(reader["AccountId"]),

                            TransactionReference =
                                Convert.ToString(reader["TransactionReference"]),

                            EntryType =
                                Convert.ToString(reader["EntryType"]),

                            Amount =
                                Convert.ToDecimal(reader["Amount"]),

                            BalanceAfter =
                                Convert.ToDecimal(reader["BalanceAfter"]),

                            TransactionType =
                                Convert.ToString(reader["TransactionType"]),

                            Narration =
                                reader["Narration"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["Narration"]),

                            ValueDate =
                                Convert.ToDateTime(reader["ValueDate"]),

                            PostedAt =
                                Convert.ToDateTime(reader["PostedAt"]),

                            PostedBy =
                                reader["PostedBy"] == DBNull.Value
                                    ? (int?)null
                                    : Convert.ToInt32(reader["PostedBy"])
                        });
                    }
                }
            }

            return results;
        }

        // =====================================================
        // POST DEPOSIT
        // =====================================================

        public decimal PostDeposit(
            int accountId,
            decimal amount,
            string narration,
            int postedBy,
            out string transactionReference)
        {
            return PostLedgerEntry(
                accountId,
                amount,
                narration,
                postedBy,
                "C",
                "Deposit",
                out transactionReference
            );
        }

        // =====================================================
        // POST WITHDRAWAL
        // =====================================================

        public decimal PostWithdrawal(
            int accountId,
            decimal amount,
            string narration,
            int postedBy,
            out string transactionReference)
        {
            return PostLedgerEntry(
                accountId,
                amount,
                narration,
                postedBy,
                "D",
                "Withdrawal",
                out transactionReference
            );
        }

        // =====================================================
        // COMMON LEDGER POSTING METHOD
        // =====================================================

        private static decimal PostLedgerEntry(
            int accountId,
            decimal amount,
            string narration,
            int postedBy,
            string entryType,
            string transactionType,
            out string transactionReference)
        {
            transactionReference =
                transactionType.Substring(0, 3).ToUpperInvariant()
                + DateTime.UtcNow.ToString("yyyyMMddHHmmss")
                + Guid.NewGuid().ToString("N").Substring(0, 8);

            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateCommand(
                "dbo.usp_Ledger_PostEntry",
                conn))
            {
                DbHelper.AddParameter(
                    cmd, "@AccountId", accountId, SqlDbType.Int);

                DbHelper.AddParameter(
                    cmd, "@TransactionReference",
                    transactionReference, SqlDbType.NVarChar, 40);

                DbHelper.AddParameter(
                    cmd, "@EntryType", entryType, SqlDbType.Char, 1);

                DbHelper.AddParameter(
                    cmd, "@Amount", amount, SqlDbType.Decimal);

                cmd.Parameters["@Amount"].Precision = 18;
                cmd.Parameters["@Amount"].Scale = 2;

                DbHelper.AddParameter(
                    cmd, "@TransactionType",
                    transactionType, SqlDbType.NVarChar, 30);

                DbHelper.AddParameter(
                    cmd, "@Narration",
                    narration, SqlDbType.NVarChar, 300);

                DbHelper.AddParameter(
                    cmd, "@PostedBy", postedBy, SqlDbType.Int);

                DbHelper.AddOutputParameter(
                    cmd, "@NewBalance", SqlDbType.Decimal);

                cmd.Parameters["@NewBalance"].Precision = 18;
                cmd.Parameters["@NewBalance"].Scale = 2;

                DbHelper.AddOutputParameter(
                    cmd, "@LedgerEntryId", SqlDbType.BigInt);

                conn.Open();

                cmd.ExecuteNonQuery();

                return DbHelper.GetOutputValue<decimal>(
                    cmd, "@NewBalance");
            }
        }

        // =====================================================
        // MAP ACCOUNT DATA
        // =====================================================

        private static AccountInfo MapAccount(IDataRecord reader)
        {
            return new AccountInfo
            {
                AccountId =
                    Convert.ToInt32(reader["AccountId"]),

                AccountNumber =
                    Convert.ToString(reader["AccountNumber"]),

                CustomerId =
                    Convert.ToInt32(reader["CustomerId"]),

                BranchId =
                    Convert.ToInt32(reader["BranchId"]),

                AccountType =
                    (AccountType)Convert.ToByte(reader["AccountType"]),

                CurrencyCode =
                    reader["CurrencyCode"] == DBNull.Value
                        ? "INR"
                        : Convert.ToString(reader["CurrencyCode"]),

                AccountStatus =
                    (AccountStatus)Convert.ToByte(reader["AccountStatus"]),

                OpenedDate =
                    reader["OpenedDate"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(reader["OpenedDate"]),

                ClosedDate =
                    HasColumn(reader, "ClosedDate")
                    && reader["ClosedDate"] != DBNull.Value
                        ? (DateTime?)Convert.ToDateTime(reader["ClosedDate"])
                        : null,

                InterestRate =
                    HasColumn(reader, "InterestRate")
                    && reader["InterestRate"] != DBNull.Value
                        ? (decimal?)Convert.ToDecimal(reader["InterestRate"])
                        : null,

                MinimumBalance =
                    HasColumn(reader, "MinimumBalance")
                    && reader["MinimumBalance"] != DBNull.Value
                        ? Convert.ToDecimal(reader["MinimumBalance"])
                        : 0m,

                DailyWithdrawalLimit =
                    HasColumn(reader, "DailyWithdrawalLimit")
                    && reader["DailyWithdrawalLimit"] != DBNull.Value
                        ? (decimal?)Convert.ToDecimal(
                            reader["DailyWithdrawalLimit"])
                        : null,

                DailyTransferLimit =
                    HasColumn(reader, "DailyTransferLimit")
                    && reader["DailyTransferLimit"] != DBNull.Value
                        ? (decimal?)Convert.ToDecimal(
                            reader["DailyTransferLimit"])
                        : null,

                CurrentBalance =
                    Convert.ToDecimal(reader["CurrentBalance"]),

                AvailableBalance =
                    Convert.ToDecimal(reader["AvailableBalance"]),

                LastTransactionAt =
                    HasColumn(reader, "LastTransactionAt")
                    && reader["LastTransactionAt"] != DBNull.Value
                        ? (DateTime?)Convert.ToDateTime(
                            reader["LastTransactionAt"])
                        : null,

                CreatedAt =
                    HasColumn(reader, "CreatedAt")
                    && reader["CreatedAt"] != DBNull.Value
                        ? Convert.ToDateTime(reader["CreatedAt"])
                        : DateTime.MinValue,

                CustomerCode =
                    HasColumn(reader, "CustomerCode")
                    && reader["CustomerCode"] != DBNull.Value
                        ? Convert.ToString(reader["CustomerCode"])
                        : null,

                CustomerName =
                    HasColumn(reader, "CustomerName")
                    && reader["CustomerName"] != DBNull.Value
                        ? Convert.ToString(reader["CustomerName"])
                        : null,

                BranchName =
                    HasColumn(reader, "BranchName")
                    && reader["BranchName"] != DBNull.Value
                        ? Convert.ToString(reader["BranchName"])
                        : null,

                IFSCCode =
                    HasColumn(reader, "IFSCCode")
                    && reader["IFSCCode"] != DBNull.Value
                        ? Convert.ToString(reader["IFSCCode"])
                        : null,

                BranchCode =
                    HasColumn(reader, "BranchCode")
                    && reader["BranchCode"] != DBNull.Value
                        ? Convert.ToString(reader["BranchCode"])
                        : null,

                BranchAddress =
                    HasColumn(reader, "BranchAddress")
                    && reader["BranchAddress"] != DBNull.Value
                        ? Convert.ToString(reader["BranchAddress"])
                        : null
            };
        }

        // =====================================================
        // CHECK WHETHER DATA READER CONTAINS A COLUMN
        // =====================================================

        private static bool HasColumn(
            IDataRecord reader,
            string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (string.Equals(
                    reader.GetName(i),
                    columnName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
