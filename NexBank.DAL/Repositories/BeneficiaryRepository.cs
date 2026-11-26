using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NexBank.DAL.Helpers;

namespace NexBank.DAL.Repositories
{
    public class BeneficiaryInfo
    {
        public int BeneficiaryId { get; set; }
        public int CustomerId { get; set; }
        public string BeneficiaryName { get; set; }
        public string AccountNumber { get; set; }
        public string IFSCCode { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string Nickname { get; set; }
        public byte VerificationStatus { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BeneficiaryRepository
    {
        public List<BeneficiaryInfo> GetByCustomerId(int customerId)
        {
            var list = new List<BeneficiaryInfo>();
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT BeneficiaryId, CustomerId, BeneficiaryName, AccountNumber, IFSCCode,
                           BankName, BranchName, Nickname, VerificationStatus, IsActive, CreatedAt
                    FROM dbo.Beneficiaries
                    WHERE CustomerId = @CustomerId AND IsActive = 1
                    ORDER BY BeneficiaryName", conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new BeneficiaryInfo
                            {
                                BeneficiaryId = Convert.ToInt32(reader["BeneficiaryId"]),
                                CustomerId = Convert.ToInt32(reader["CustomerId"]),
                                BeneficiaryName = reader["BeneficiaryName"].ToString(),
                                AccountNumber = reader["AccountNumber"].ToString(),
                                IFSCCode = reader["IFSCCode"] == DBNull.Value ? null : reader["IFSCCode"].ToString(),
                                BankName = reader["BankName"] == DBNull.Value ? null : reader["BankName"].ToString(),
                                BranchName = reader["BranchName"] == DBNull.Value ? null : reader["BranchName"].ToString(),
                                Nickname = reader["Nickname"] == DBNull.Value ? null : reader["Nickname"].ToString(),
                                VerificationStatus = Convert.ToByte(reader["VerificationStatus"]),
                                IsActive = Convert.ToBoolean(reader["IsActive"]),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                            });
                        }
                    }
                }
            }
            return list;
        }

        public int Add(int customerId, string name, string accountNumber, string ifsc, string bankName,
            string branchName, string nickname, int createdBy)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    INSERT INTO dbo.Beneficiaries
                        (CustomerId, BeneficiaryName, AccountNumber, IFSCCode, BankName, BranchName, Nickname, VerificationStatus, IsActive, CreatedBy)
                    VALUES
                        (@CustomerId, @Name, @AccountNumber, @IFSC, @BankName, @BranchName, @Nickname, 0, 1, @CreatedBy);
                    SELECT SCOPE_IDENTITY();", conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@AccountNumber", accountNumber);
                    cmd.Parameters.AddWithValue("@IFSC", (object)ifsc ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BankName", (object)bankName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BranchName", (object)branchName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Nickname", (object)nickname ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void Deactivate(int beneficiaryId, int customerId)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    UPDATE dbo.Beneficiaries SET IsActive = 0
                    WHERE BeneficiaryId = @Id AND CustomerId = @CustomerId", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", beneficiaryId);
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
