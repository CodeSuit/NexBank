using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NexBank.Common.Constants;
using NexBank.Common.Enums;
using NexBank.DAL.Helpers;

namespace NexBank.DAL.Repositories
{
    public class TransferInfo
    {
        public long TransferId { get; set; }
        public string TransferReference { get; set; }
        public int FromAccountId { get; set; }
        public int? ToAccountId { get; set; }
        public decimal Amount { get; set; }
        public TransferType TransferType { get; set; }
        public TransferStatus Status { get; set; }
        public string IdempotencyKey { get; set; }
        public string Narration { get; set; }
        public int InitiatedBy { get; set; }
        public DateTime InitiatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public string FailureReason { get; set; }
        public string FromAccountNumber { get; set; }
        public string ToAccountNumber { get; set; }
    }

    public class ApprovalRequestInfo
    {
        public int ApprovalRequestId { get; set; }
        public string RequestReference { get; set; }
        public string RequestType { get; set; }
        public string EntityType { get; set; }
        public long EntityId { get; set; }
        public decimal? Amount { get; set; }
        public int RequestedBy { get; set; }
        public string RequestedByUsername { get; set; }
        public DateTime RequestedAt { get; set; }
        public int? BranchId { get; set; }
        public string BranchCode { get; set; }
        public ApprovalStatus CurrentStatus { get; set; }
        public byte RequiredApprovalLevel { get; set; }
        public byte CurrentApprovalLevel { get; set; }
        public string Remarks { get; set; }
    }

    public class TransferRepository
    {
        public TransferInfo Create(int fromAccountId, int? toAccountId, decimal amount, TransferType transferType,
            string idempotencyKey, string narration, int initiatedBy, out string transferReference, out byte status)
        {
            transferReference = null;
            status = 0;
            long transferId = 0;

            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = DbHelper.CreateCommand(StoredProcedures.TransferCreate, conn))
                {
                    DbHelper.AddParameter(cmd, "@FromAccountId", fromAccountId, SqlDbType.Int);
                    DbHelper.AddParameter(cmd, "@ToAccountId", toAccountId.HasValue ? (object)toAccountId.Value : DBNull.Value, SqlDbType.Int);
                    DbHelper.AddParameter(cmd, "@Amount", amount, SqlDbType.Decimal);
                    cmd.Parameters["@Amount"].Precision = 18;
                    cmd.Parameters["@Amount"].Scale = 2;
                    DbHelper.AddParameter(cmd, "@TransferType", (byte)transferType, SqlDbType.TinyInt);
                    DbHelper.AddParameter(cmd, "@IdempotencyKey", idempotencyKey, SqlDbType.NVarChar, 64);
                    DbHelper.AddParameter(cmd, "@Narration", narration, SqlDbType.NVarChar, 300);
                    DbHelper.AddParameter(cmd, "@InitiatedBy", initiatedBy, SqlDbType.Int);
                    DbHelper.AddOutputParameter(cmd, "@TransferReference", SqlDbType.NVarChar, 40);
                    DbHelper.AddOutputParameter(cmd, "@TransferId", SqlDbType.BigInt);
                    DbHelper.AddOutputParameter(cmd, "@Status", SqlDbType.TinyInt);

                    cmd.ExecuteNonQuery();

                    transferReference = cmd.Parameters["@TransferReference"].Value as string;
                    transferId = DbHelper.GetOutputValue<long>(cmd, "@TransferId");
                    status = DbHelper.GetOutputValue<byte>(cmd, "@Status");
                }
            }

            return new TransferInfo
            {
                TransferId = transferId,
                TransferReference = transferReference,
                FromAccountId = fromAccountId,
                ToAccountId = toAccountId,
                Amount = amount,
                TransferType = transferType,
                Status = (TransferStatus)status,
                IdempotencyKey = idempotencyKey,
                Narration = narration,
                InitiatedBy = initiatedBy,
                InitiatedAt = DateTime.UtcNow
            };
        }

        public void CompleteInternal(long transferId, int postedBy)
        {
            DbHelper.ExecuteNonQuery(StoredProcedures.TransferCompleteInternal, cmd =>
            {
                DbHelper.AddParameter(cmd, "@TransferId", transferId, SqlDbType.BigInt);
                DbHelper.AddParameter(cmd, "@PostedBy", postedBy, SqlDbType.Int);
            });
        }

        public TransferInfo GetById(long transferId)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT t.TransferId, t.TransferReference, t.FromAccountId, t.ToAccountId, t.Amount,
                           t.TransferType, t.Status, t.IdempotencyKey, t.Narration, t.InitiatedBy,
                           t.InitiatedAt, t.ProcessedAt, t.FailureReason,
                           fa.AccountNumber AS FromAccountNumber,
                           ta.AccountNumber AS ToAccountNumber
                    FROM dbo.Transfers t
                    INNER JOIN dbo.Accounts fa ON t.FromAccountId = fa.AccountId
                    LEFT JOIN dbo.Accounts ta ON t.ToAccountId = ta.AccountId
                    WHERE t.TransferId = @TransferId", conn))
                {
                    cmd.Parameters.AddWithValue("@TransferId", transferId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;
                        return MapTransfer(reader);
                    }
                }
            }
        }

        public List<TransferInfo> GetByAccountId(int accountId, int maxRows = 50)
        {
            var list = new List<TransferInfo>();
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT TOP (@MaxRows)
                           t.TransferId, t.TransferReference, t.FromAccountId, t.ToAccountId, t.Amount,
                           t.TransferType, t.Status, t.IdempotencyKey, t.Narration, t.InitiatedBy,
                           t.InitiatedAt, t.ProcessedAt, t.FailureReason,
                           fa.AccountNumber AS FromAccountNumber,
                           ta.AccountNumber AS ToAccountNumber
                    FROM dbo.Transfers t
                    INNER JOIN dbo.Accounts fa ON t.FromAccountId = fa.AccountId
                    LEFT JOIN dbo.Accounts ta ON t.ToAccountId = ta.AccountId
                    WHERE t.FromAccountId = @AccountId OR t.ToAccountId = @AccountId
                    ORDER BY t.InitiatedAt DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@AccountId", accountId);
                    cmd.Parameters.AddWithValue("@MaxRows", maxRows);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(MapTransfer(reader));
                    }
                }
            }
            return list;
        }

        public int CreateApproval(string requestType, string entityType, long entityId, decimal? amount,
            int requestedBy, int? branchId, byte requiredLevel, string remarks, out string requestReference)
        {
            requestReference = null;
            int approvalId = 0;

            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = DbHelper.CreateCommand(StoredProcedures.ApprovalCreate, conn))
                {
                    DbHelper.AddParameter(cmd, "@RequestType", requestType, SqlDbType.NVarChar, 50);
                    DbHelper.AddParameter(cmd, "@EntityType", entityType, SqlDbType.NVarChar, 50);
                    DbHelper.AddParameter(cmd, "@EntityId", entityId, SqlDbType.BigInt);
                    DbHelper.AddParameter(cmd, "@Amount", amount.HasValue ? (object)amount.Value : DBNull.Value, SqlDbType.Decimal);
                    if (amount.HasValue)
                    {
                        cmd.Parameters["@Amount"].Precision = 18;
                        cmd.Parameters["@Amount"].Scale = 2;
                    }
                    DbHelper.AddParameter(cmd, "@RequestedBy", requestedBy, SqlDbType.Int);
                    DbHelper.AddParameter(cmd, "@BranchId", branchId.HasValue ? (object)branchId.Value : DBNull.Value, SqlDbType.Int);
                    DbHelper.AddParameter(cmd, "@RequiredApprovalLevel", requiredLevel, SqlDbType.TinyInt);
                    DbHelper.AddParameter(cmd, "@Remarks", remarks, SqlDbType.NVarChar, 1000);
                    DbHelper.AddOutputParameter(cmd, "@RequestReference", SqlDbType.NVarChar, 40);
                    DbHelper.AddOutputParameter(cmd, "@ApprovalRequestId", SqlDbType.Int);

                    cmd.ExecuteNonQuery();
                    requestReference = cmd.Parameters["@RequestReference"].Value as string;
                    approvalId = DbHelper.GetOutputValue<int>(cmd, "@ApprovalRequestId");
                }
            }
            return approvalId;
        }

        public void DecideApproval(int approvalRequestId, byte action, int actionBy, string remarks)
        {
            DbHelper.ExecuteNonQuery(StoredProcedures.ApprovalDecide, cmd =>
            {
                DbHelper.AddParameter(cmd, "@ApprovalRequestId", approvalRequestId, SqlDbType.Int);
                DbHelper.AddParameter(cmd, "@Action", action, SqlDbType.TinyInt);
                DbHelper.AddParameter(cmd, "@ActionBy", actionBy, SqlDbType.Int);
                DbHelper.AddParameter(cmd, "@Remarks", remarks, SqlDbType.NVarChar, 1000);
            });
        }

        public List<ApprovalRequestInfo> GetPendingApprovals(int? branchId = null, int maxRows = 50)
        {
            var list = new List<ApprovalRequestInfo>();
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT TOP (@MaxRows)
                           ar.ApprovalRequestId, ar.RequestReference, ar.RequestType, ar.EntityType, ar.EntityId,
                           ar.Amount, ar.RequestedBy, u.Username AS RequestedByUsername, ar.RequestedAt,
                           ar.BranchId, b.BranchCode, ar.CurrentStatus, ar.RequiredApprovalLevel,
                           ar.CurrentApprovalLevel, ar.Remarks
                    FROM dbo.ApprovalRequests ar
                    INNER JOIN dbo.Users u ON ar.RequestedBy = u.UserId
                    LEFT JOIN dbo.Branches b ON ar.BranchId = b.BranchId
                    WHERE ar.CurrentStatus = 0";
                if (branchId.HasValue)
                    sql += " AND (ar.BranchId = @BranchId OR ar.BranchId IS NULL)";
                sql += " ORDER BY ar.RequestedAt ASC";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaxRows", maxRows);
                    if (branchId.HasValue)
                        cmd.Parameters.AddWithValue("@BranchId", branchId.Value);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new ApprovalRequestInfo
                            {
                                ApprovalRequestId = Convert.ToInt32(reader["ApprovalRequestId"]),
                                RequestReference = reader["RequestReference"].ToString(),
                                RequestType = reader["RequestType"].ToString(),
                                EntityType = reader["EntityType"].ToString(),
                                EntityId = Convert.ToInt64(reader["EntityId"]),
                                Amount = reader["Amount"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["Amount"]),
                                RequestedBy = Convert.ToInt32(reader["RequestedBy"]),
                                RequestedByUsername = reader["RequestedByUsername"].ToString(),
                                RequestedAt = Convert.ToDateTime(reader["RequestedAt"]),
                                BranchId = reader["BranchId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["BranchId"]),
                                BranchCode = reader["BranchCode"] == DBNull.Value ? null : reader["BranchCode"].ToString(),
                                CurrentStatus = (ApprovalStatus)Convert.ToByte(reader["CurrentStatus"]),
                                RequiredApprovalLevel = Convert.ToByte(reader["RequiredApprovalLevel"]),
                                CurrentApprovalLevel = Convert.ToByte(reader["CurrentApprovalLevel"]),
                                Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public ApprovalRequestInfo GetApprovalById(int approvalRequestId)
        {
            var list = GetPendingApprovals(null, 500);
            // Also fetch non-pending for decision confirmation
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT ar.ApprovalRequestId, ar.RequestReference, ar.RequestType, ar.EntityType, ar.EntityId,
                           ar.Amount, ar.RequestedBy, u.Username AS RequestedByUsername, ar.RequestedAt,
                           ar.BranchId, b.BranchCode, ar.CurrentStatus, ar.RequiredApprovalLevel,
                           ar.CurrentApprovalLevel, ar.Remarks
                    FROM dbo.ApprovalRequests ar
                    INNER JOIN dbo.Users u ON ar.RequestedBy = u.UserId
                    LEFT JOIN dbo.Branches b ON ar.BranchId = b.BranchId
                    WHERE ar.ApprovalRequestId = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", approvalRequestId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;
                        return new ApprovalRequestInfo
                        {
                            ApprovalRequestId = Convert.ToInt32(reader["ApprovalRequestId"]),
                            RequestReference = reader["RequestReference"].ToString(),
                            RequestType = reader["RequestType"].ToString(),
                            EntityType = reader["EntityType"].ToString(),
                            EntityId = Convert.ToInt64(reader["EntityId"]),
                            Amount = reader["Amount"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["Amount"]),
                            RequestedBy = Convert.ToInt32(reader["RequestedBy"]),
                            RequestedByUsername = reader["RequestedByUsername"].ToString(),
                            RequestedAt = Convert.ToDateTime(reader["RequestedAt"]),
                            BranchId = reader["BranchId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["BranchId"]),
                            BranchCode = reader["BranchCode"] == DBNull.Value ? null : reader["BranchCode"].ToString(),
                            CurrentStatus = (ApprovalStatus)Convert.ToByte(reader["CurrentStatus"]),
                            RequiredApprovalLevel = Convert.ToByte(reader["RequiredApprovalLevel"]),
                            CurrentApprovalLevel = Convert.ToByte(reader["CurrentApprovalLevel"]),
                            Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString()
                        };
                    }
                }
            }
        }

        private static TransferInfo MapTransfer(SqlDataReader reader)
        {
            return new TransferInfo
            {
                TransferId = Convert.ToInt64(reader["TransferId"]),
                TransferReference = reader["TransferReference"].ToString(),
                FromAccountId = Convert.ToInt32(reader["FromAccountId"]),
                ToAccountId = reader["ToAccountId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["ToAccountId"]),
                Amount = Convert.ToDecimal(reader["Amount"]),
                TransferType = (TransferType)Convert.ToByte(reader["TransferType"]),
                Status = (TransferStatus)Convert.ToByte(reader["Status"]),
                IdempotencyKey = reader["IdempotencyKey"].ToString(),
                Narration = reader["Narration"] == DBNull.Value ? null : reader["Narration"].ToString(),
                InitiatedBy = Convert.ToInt32(reader["InitiatedBy"]),
                InitiatedAt = Convert.ToDateTime(reader["InitiatedAt"]),
                ProcessedAt = reader["ProcessedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ProcessedAt"]),
                FailureReason = reader["FailureReason"] == DBNull.Value ? null : reader["FailureReason"].ToString(),
                FromAccountNumber = reader["FromAccountNumber"].ToString(),
                ToAccountNumber = reader["ToAccountNumber"] == DBNull.Value ? null : reader["ToAccountNumber"].ToString()
            };
        }
    }
}
