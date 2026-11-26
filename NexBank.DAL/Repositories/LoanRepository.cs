using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NexBank.DAL.Helpers;

namespace NexBank.DAL.Repositories
{
    public class LoanProductInfo
    {
        public int LoanProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal InterestRate { get; set; }
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public int MinTenureMonths { get; set; }
        public int MaxTenureMonths { get; set; }
        public bool IsActive { get; set; }
    }

    public class LoanApplicationInfo
    {
        public int LoanApplicationId { get; set; }
        public string ApplicationNumber { get; set; }
        public int CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public int LoanProductId { get; set; }
        public string ProductName { get; set; }
        public decimal RequestedAmount { get; set; }
        public int RequestedTenureMonths { get; set; }
        public string Purpose { get; set; }
        public byte ApplicationStatus { get; set; }
        public DateTime? AppliedAt { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public int? ApprovedTenureMonths { get; set; }
        public decimal? InterestRate { get; set; }
        public string Remarks { get; set; }
        public int? BranchId { get; set; }
    }

    public class LoanInfo
    {
        public int LoanId { get; set; }
        public string LoanNumber { get; set; }
        public int LoanApplicationId { get; set; }
        public int CustomerId { get; set; }
        public int? AccountId { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestRate { get; set; }
        public int TenureMonths { get; set; }
        public decimal EMIAmount { get; set; }
        public decimal OutstandingPrincipal { get; set; }
        public DateTime? DisbursedAt { get; set; }
        public DateTime? MaturityDate { get; set; }
        public byte LoanStatus { get; set; }
        public string ProductName { get; set; }
        public string CustomerName { get; set; }
    }

    public class LoanRepaymentInfo
    {
        public int RepaymentId { get; set; }
        public int LoanId { get; set; }
        public int InstallmentNumber { get; set; }
        public DateTime DueDate { get; set; }
        public decimal PrincipalComponent { get; set; }
        public decimal InterestComponent { get; set; }
        public decimal TotalDue { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime? PaidAt { get; set; }
        public byte Status { get; set; }
        public string TransactionReference { get; set; }
    }

    public class LoanRepository
    {
        public List<LoanProductInfo> GetActiveProducts()
        {
            var list = new List<LoanProductInfo>();
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT LoanProductId, ProductCode, ProductName, InterestRate, MinAmount, MaxAmount,
                           MinTenureMonths, MaxTenureMonths, IsActive
                    FROM dbo.LoanProducts WHERE IsActive = 1 ORDER BY ProductName", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new LoanProductInfo
                        {
                            LoanProductId = Convert.ToInt32(reader["LoanProductId"]),
                            ProductCode = reader["ProductCode"].ToString(),
                            ProductName = reader["ProductName"].ToString(),
                            InterestRate = Convert.ToDecimal(reader["InterestRate"]),
                            MinAmount = Convert.ToDecimal(reader["MinAmount"]),
                            MaxAmount = Convert.ToDecimal(reader["MaxAmount"]),
                            MinTenureMonths = Convert.ToInt32(reader["MinTenureMonths"]),
                            MaxTenureMonths = Convert.ToInt32(reader["MaxTenureMonths"]),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        });
                    }
                }
            }
            return list;
        }

        public LoanProductInfo GetProductById(int productId)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT LoanProductId, ProductCode, ProductName, InterestRate, MinAmount, MaxAmount,
                           MinTenureMonths, MaxTenureMonths, IsActive
                    FROM dbo.LoanProducts WHERE LoanProductId = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", productId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;
                        return new LoanProductInfo
                        {
                            LoanProductId = Convert.ToInt32(reader["LoanProductId"]),
                            ProductCode = reader["ProductCode"].ToString(),
                            ProductName = reader["ProductName"].ToString(),
                            InterestRate = Convert.ToDecimal(reader["InterestRate"]),
                            MinAmount = Convert.ToDecimal(reader["MinAmount"]),
                            MaxAmount = Convert.ToDecimal(reader["MaxAmount"]),
                            MinTenureMonths = Convert.ToInt32(reader["MinTenureMonths"]),
                            MaxTenureMonths = Convert.ToInt32(reader["MaxTenureMonths"]),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        };
                    }
                }
            }
        }

        public int CreateApplication(int customerId, int productId, decimal amount, int tenureMonths,
            string purpose, int? branchId, int createdBy, out string applicationNumber)
        {
            applicationNumber = "LA" + DateTime.UtcNow.ToString("yyyyMMddHHmmss") +
                                (Math.Abs(Guid.NewGuid().GetHashCode()) % 10000).ToString("D4");

            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    INSERT INTO dbo.LoanApplications
                        (ApplicationNumber, CustomerId, LoanProductId, RequestedAmount, RequestedTenureMonths,
                         Purpose, ApplicationStatus, AppliedAt, BranchId, CreatedBy)
                    VALUES
                        (@AppNo, @CustomerId, @ProductId, @Amount, @Tenure, @Purpose, 1, SYSUTCDATETIME(), @BranchId, @CreatedBy);
                    SELECT SCOPE_IDENTITY();", conn))
                {
                    cmd.Parameters.AddWithValue("@AppNo", applicationNumber);
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                    cmd.Parameters.AddWithValue("@ProductId", productId);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@Tenure", tenureMonths);
                    cmd.Parameters.AddWithValue("@Purpose", (object)purpose ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BranchId", branchId.HasValue ? (object)branchId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public List<LoanApplicationInfo> GetApplicationsByCustomer(int customerId)
        {
            return QueryApplications("WHERE la.CustomerId = @CustomerId", cmd =>
            {
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
            });
        }

        public List<LoanApplicationInfo> GetPendingApplications(int? branchId = null, int maxRows = 50)
        {
            string where = "WHERE la.ApplicationStatus IN (1, 2)"; // Submitted, UnderReview
            if (branchId.HasValue)
                where += " AND la.BranchId = @BranchId";

            return QueryApplications(where + " ORDER BY la.AppliedAt ASC", cmd =>
            {
                if (branchId.HasValue)
                    cmd.Parameters.AddWithValue("@BranchId", branchId.Value);
                // TOP handled in SQL below via maxRows param if needed
            }, maxRows);
        }

        public LoanApplicationInfo GetApplicationById(int applicationId)
        {
            var list = QueryApplications("WHERE la.LoanApplicationId = @Id", cmd =>
            {
                cmd.Parameters.AddWithValue("@Id", applicationId);
            });
            return list.Count > 0 ? list[0] : null;
        }

        public void UpdateApplicationStatus(int applicationId, byte status, int reviewedBy,
            decimal? approvedAmount, int? approvedTenure, decimal? interestRate, string remarks)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    UPDATE dbo.LoanApplications
                    SET ApplicationStatus = @Status,
                        ReviewedBy = @ReviewedBy,
                        ReviewedAt = SYSUTCDATETIME(),
                        ApprovedAmount = @ApprovedAmount,
                        ApprovedTenureMonths = @ApprovedTenure,
                        InterestRate = @InterestRate,
                        Remarks = @Remarks
                    WHERE LoanApplicationId = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", applicationId);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@ReviewedBy", reviewedBy);
                    cmd.Parameters.AddWithValue("@ApprovedAmount", approvedAmount.HasValue ? (object)approvedAmount.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@ApprovedTenure", approvedTenure.HasValue ? (object)approvedTenure.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@InterestRate", interestRate.HasValue ? (object)interestRate.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Remarks", (object)remarks ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int CreateLoan(int applicationId, int customerId, int? accountId, decimal principal,
            decimal interestRate, int tenureMonths, decimal emi, DateTime maturityDate, out string loanNumber)
        {
            loanNumber = "LN" + DateTime.UtcNow.ToString("yyyyMMdd") +
                         (Math.Abs(Guid.NewGuid().GetHashCode()) % 100000).ToString("D5");

            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    INSERT INTO dbo.Loans
                        (LoanNumber, LoanApplicationId, CustomerId, AccountId, PrincipalAmount, InterestRate,
                         TenureMonths, EMIAmount, OutstandingPrincipal, DisbursedAt, MaturityDate, LoanStatus)
                    VALUES
                        (@LoanNo, @AppId, @CustomerId, @AccountId, @Principal, @Rate, @Tenure, @EMI, @Principal, SYSUTCDATETIME(), @Maturity, 1);
                    SELECT SCOPE_IDENTITY();", conn))
                {
                    cmd.Parameters.AddWithValue("@LoanNo", loanNumber);
                    cmd.Parameters.AddWithValue("@AppId", applicationId);
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                    cmd.Parameters.AddWithValue("@AccountId", accountId.HasValue ? (object)accountId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Principal", principal);
                    cmd.Parameters.AddWithValue("@Rate", interestRate);
                    cmd.Parameters.AddWithValue("@Tenure", tenureMonths);
                    cmd.Parameters.AddWithValue("@EMI", emi);
                    cmd.Parameters.AddWithValue("@Maturity", maturityDate);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void InsertRepaymentSchedule(int loanId, List<LoanRepaymentInfo> schedule)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var item in schedule)
                        {
                            using (var cmd = new SqlCommand(@"
                                INSERT INTO dbo.LoanRepayments
                                    (LoanId, InstallmentNumber, DueDate, PrincipalComponent, InterestComponent, TotalDue, AmountPaid, Status)
                                VALUES
                                    (@LoanId, @No, @DueDate, @Principal, @Interest, @Total, 0, 0)", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@LoanId", loanId);
                                cmd.Parameters.AddWithValue("@No", item.InstallmentNumber);
                                cmd.Parameters.AddWithValue("@DueDate", item.DueDate);
                                cmd.Parameters.AddWithValue("@Principal", item.PrincipalComponent);
                                cmd.Parameters.AddWithValue("@Interest", item.InterestComponent);
                                cmd.Parameters.AddWithValue("@Total", item.TotalDue);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<LoanInfo> GetLoansByCustomer(int customerId)
        {
            var list = new List<LoanInfo>();
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT l.LoanId, l.LoanNumber, l.LoanApplicationId, l.CustomerId, l.AccountId,
                           l.PrincipalAmount, l.InterestRate, l.TenureMonths, l.EMIAmount,
                           l.OutstandingPrincipal, l.DisbursedAt, l.MaturityDate, l.LoanStatus,
                           lp.ProductName,
                           CASE WHEN c.CustomerType = 1 THEN c.FirstName + ' ' + ISNULL(c.LastName,'') ELSE c.BusinessName END AS CustomerName
                    FROM dbo.Loans l
                    INNER JOIN dbo.LoanApplications la ON l.LoanApplicationId = la.LoanApplicationId
                    INNER JOIN dbo.LoanProducts lp ON la.LoanProductId = lp.LoanProductId
                    INNER JOIN dbo.Customers c ON l.CustomerId = c.CustomerId
                    WHERE l.CustomerId = @CustomerId
                    ORDER BY l.DisbursedAt DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(MapLoan(reader));
                    }
                }
            }
            return list;
        }

        public int? GetActiveEmployeeBranchId(int userId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(@"
                SELECT TOP 1 e.BranchId
                FROM dbo.Employees e
                INNER JOIN dbo.Users u ON u.UserId = e.UserId
                INNER JOIN dbo.Branches b ON b.BranchId = e.BranchId AND b.IsActive = 1
                WHERE e.UserId = @UserId AND e.EmploymentStatus = 1 AND u.Status = 1", conn))
            {
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                conn.Open();
                object value = cmd.ExecuteScalar();
                return value == null || value == DBNull.Value ? (int?)null : Convert.ToInt32(value);
            }
        }

        public bool CanCustomerAccessLoan(int loanId, int userId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(@"
                SELECT CASE WHEN EXISTS
                (
                    SELECT 1
                    FROM dbo.Loans l
                    INNER JOIN dbo.Customers c ON c.CustomerId = l.CustomerId
                    INNER JOIN dbo.Users u ON u.UserId = c.UserId
                    WHERE l.LoanId = @LoanId AND c.UserId = @UserId
                      AND c.CustomerStatus = 1 AND c.KYCStatus = 2 AND u.Status = 1
                ) THEN 1 ELSE 0 END", conn))
            {
                cmd.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        public bool CanEmployeeAccessLoan(int loanId, int userId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(@"
                SELECT CASE WHEN EXISTS
                (
                    SELECT 1
                    FROM dbo.Loans l
                    INNER JOIN dbo.Customers c ON c.CustomerId = l.CustomerId
                    INNER JOIN dbo.Employees e ON e.BranchId = c.BranchId
                    INNER JOIN dbo.Users u ON u.UserId = e.UserId
                    INNER JOIN dbo.Branches b ON b.BranchId = e.BranchId AND b.IsActive = 1
                    INNER JOIN dbo.UserRoles ur ON ur.UserId = u.UserId AND ur.IsActive = 1
                        AND (ur.ExpiresAt IS NULL OR ur.ExpiresAt > SYSUTCDATETIME())
                    INNER JOIN dbo.RolePermissions rp ON rp.RoleId = ur.RoleId
                    INNER JOIN dbo.Permissions p ON p.PermissionId = rp.PermissionId AND p.IsActive = 1
                    INNER JOIN dbo.Roles r ON r.RoleId = ur.RoleId AND r.IsActive = 1
                    WHERE l.LoanId = @LoanId AND e.UserId = @UserId
                      AND e.EmploymentStatus = 1 AND u.Status = 1 AND u.UserType = 1
                      AND c.CustomerStatus = 1 AND c.KYCStatus = 2 AND p.PermissionCode = N'LOAN.EMI_PAY'
                ) THEN 1 ELSE 0 END", conn))
            {
                cmd.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        public List<LoanInfo> GetLoansByBranch(int branchId, string searchText)
        {
            var list = new List<LoanInfo>();
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT TOP 50 l.LoanId, l.LoanNumber, l.LoanApplicationId, l.CustomerId, l.AccountId,
                           l.PrincipalAmount, l.InterestRate, l.TenureMonths, l.EMIAmount,
                           l.OutstandingPrincipal, l.DisbursedAt, l.MaturityDate, l.LoanStatus,
                           lp.ProductName,
                           CASE WHEN c.CustomerType = 1 THEN c.FirstName + ' ' + ISNULL(c.LastName,'') ELSE c.BusinessName END AS CustomerName
                    FROM dbo.Loans l
                    INNER JOIN dbo.LoanApplications la ON la.LoanApplicationId = l.LoanApplicationId
                    INNER JOIN dbo.LoanProducts lp ON lp.LoanProductId = la.LoanProductId
                    INNER JOIN dbo.Customers c ON c.CustomerId = l.CustomerId
                    WHERE c.BranchId = @BranchId AND c.CustomerStatus = 1 AND c.KYCStatus = 2 AND l.LoanStatus = 1
                      AND (@Search = N'' OR CHARINDEX(@Search, l.LoanNumber) > 0
                           OR CHARINDEX(@Search, c.CustomerCode) > 0
                           OR CHARINDEX(@Search, CASE WHEN c.CustomerType = 1 THEN c.FirstName + ' ' + ISNULL(c.LastName,'') ELSE c.BusinessName END) > 0)
                    ORDER BY l.DisbursedAt DESC, l.LoanId DESC", conn))
                {
                    cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = branchId;
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = (searchText ?? string.Empty).Trim();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) list.Add(MapLoan(reader));
                    }
                }
            }
            return list;
        }

        public string PayInstallment(int loanId, int installmentNumber, int fromAccountId,
            int postedBy, bool staffAssisted)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand("dbo.usp_Loan_PayInstallment", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;
                cmd.Parameters.Add("@InstallmentNumber", SqlDbType.Int).Value = installmentNumber;
                cmd.Parameters.Add("@AccountId", SqlDbType.Int).Value = fromAccountId;
                cmd.Parameters.Add("@PostedBy", SqlDbType.Int).Value = postedBy;
                cmd.Parameters.Add("@StaffAssisted", SqlDbType.Bit).Value = staffAssisted;
                var reference = cmd.Parameters.Add("@TransactionReference", SqlDbType.NVarChar, 40);
                reference.Direction = ParameterDirection.Output;
                conn.Open();
                cmd.ExecuteNonQuery();
                return Convert.ToString(reference.Value);
            }
        }

        public LoanInfo GetLoanById(int loanId)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT l.LoanId, l.LoanNumber, l.LoanApplicationId, l.CustomerId, l.AccountId,
                           l.PrincipalAmount, l.InterestRate, l.TenureMonths, l.EMIAmount,
                           l.OutstandingPrincipal, l.DisbursedAt, l.MaturityDate, l.LoanStatus,
                           lp.ProductName,
                           CASE WHEN c.CustomerType = 1 THEN c.FirstName + ' ' + ISNULL(c.LastName,'') ELSE c.BusinessName END AS CustomerName
                    FROM dbo.Loans l
                    INNER JOIN dbo.LoanApplications la ON l.LoanApplicationId = la.LoanApplicationId
                    INNER JOIN dbo.LoanProducts lp ON la.LoanProductId = lp.LoanProductId
                    INNER JOIN dbo.Customers c ON l.CustomerId = c.CustomerId
                    WHERE l.LoanId = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", loanId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;
                        return MapLoan(reader);
                    }
                }
            }
        }

        public List<LoanRepaymentInfo> GetRepaymentSchedule(int loanId)
        {
            var list = new List<LoanRepaymentInfo>();
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT RepaymentId, LoanId, InstallmentNumber, DueDate, PrincipalComponent,
                           InterestComponent, TotalDue, AmountPaid, PaidAt, Status, TransactionReference
                    FROM dbo.LoanRepayments
                    WHERE LoanId = @LoanId
                    ORDER BY InstallmentNumber", conn))
                {
                    cmd.Parameters.AddWithValue("@LoanId", loanId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new LoanRepaymentInfo
                            {
                                RepaymentId = Convert.ToInt32(reader["RepaymentId"]),
                                LoanId = Convert.ToInt32(reader["LoanId"]),
                                InstallmentNumber = Convert.ToInt32(reader["InstallmentNumber"]),
                                DueDate = Convert.ToDateTime(reader["DueDate"]),
                                PrincipalComponent = Convert.ToDecimal(reader["PrincipalComponent"]),
                                InterestComponent = Convert.ToDecimal(reader["InterestComponent"]),
                                TotalDue = Convert.ToDecimal(reader["TotalDue"]),
                                AmountPaid = Convert.ToDecimal(reader["AmountPaid"]),
                                PaidAt = reader["PaidAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["PaidAt"]),
                                Status = Convert.ToByte(reader["Status"]),
                                TransactionReference = reader["TransactionReference"] == DBNull.Value ? null : reader["TransactionReference"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        private List<LoanApplicationInfo> QueryApplications(string whereClause, Action<SqlCommand> paramAction, int maxRows = 100)
        {
            var list = new List<LoanApplicationInfo>();
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT TOP (" + maxRows + @")
                           la.LoanApplicationId, la.ApplicationNumber, la.CustomerId, c.CustomerCode,
                           CASE WHEN c.CustomerType = 1 THEN c.FirstName + ' ' + ISNULL(c.LastName,'') ELSE c.BusinessName END AS CustomerName,
                           la.LoanProductId, lp.ProductName, la.RequestedAmount, la.RequestedTenureMonths,
                           la.Purpose, la.ApplicationStatus, la.AppliedAt, la.ApprovedAmount,
                           la.ApprovedTenureMonths, la.InterestRate, la.Remarks, la.BranchId
                    FROM dbo.LoanApplications la
                    INNER JOIN dbo.Customers c ON la.CustomerId = c.CustomerId
                    INNER JOIN dbo.LoanProducts lp ON la.LoanProductId = lp.LoanProductId
                    " + whereClause;

                using (var cmd = new SqlCommand(sql, conn))
                {
                    paramAction?.Invoke(cmd);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new LoanApplicationInfo
                            {
                                LoanApplicationId = Convert.ToInt32(reader["LoanApplicationId"]),
                                ApplicationNumber = reader["ApplicationNumber"].ToString(),
                                CustomerId = Convert.ToInt32(reader["CustomerId"]),
                                CustomerCode = reader["CustomerCode"].ToString(),
                                CustomerName = reader["CustomerName"].ToString(),
                                LoanProductId = Convert.ToInt32(reader["LoanProductId"]),
                                ProductName = reader["ProductName"].ToString(),
                                RequestedAmount = Convert.ToDecimal(reader["RequestedAmount"]),
                                RequestedTenureMonths = Convert.ToInt32(reader["RequestedTenureMonths"]),
                                Purpose = reader["Purpose"] == DBNull.Value ? null : reader["Purpose"].ToString(),
                                ApplicationStatus = Convert.ToByte(reader["ApplicationStatus"]),
                                AppliedAt = reader["AppliedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["AppliedAt"]),
                                ApprovedAmount = reader["ApprovedAmount"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["ApprovedAmount"]),
                                ApprovedTenureMonths = reader["ApprovedTenureMonths"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["ApprovedTenureMonths"]),
                                InterestRate = reader["InterestRate"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["InterestRate"]),
                                Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString(),
                                BranchId = reader["BranchId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["BranchId"])
                            });
                        }
                    }
                }
            }
            return list;
        }

        private static LoanInfo MapLoan(SqlDataReader reader)
        {
            return new LoanInfo
            {
                LoanId = Convert.ToInt32(reader["LoanId"]),
                LoanNumber = reader["LoanNumber"].ToString(),
                LoanApplicationId = Convert.ToInt32(reader["LoanApplicationId"]),
                CustomerId = Convert.ToInt32(reader["CustomerId"]),
                AccountId = reader["AccountId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["AccountId"]),
                PrincipalAmount = Convert.ToDecimal(reader["PrincipalAmount"]),
                InterestRate = Convert.ToDecimal(reader["InterestRate"]),
                TenureMonths = Convert.ToInt32(reader["TenureMonths"]),
                EMIAmount = Convert.ToDecimal(reader["EMIAmount"]),
                OutstandingPrincipal = Convert.ToDecimal(reader["OutstandingPrincipal"]),
                DisbursedAt = reader["DisbursedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DisbursedAt"]),
                MaturityDate = reader["MaturityDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["MaturityDate"]),
                LoanStatus = Convert.ToByte(reader["LoanStatus"]),
                ProductName = reader["ProductName"].ToString(),
                CustomerName = reader["CustomerName"].ToString()
            };
        }
    }
}
