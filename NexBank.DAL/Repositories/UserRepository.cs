using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NexBank.Common.Constants;
using NexBank.Common.Enums;
using NexBank.DAL.Helpers;

namespace NexBank.DAL.Repositories
{
    public class UserInfo
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
        public UserType UserType { get; set; }
        public UserStatus Status { get; set; }
        public int FailedLoginAttempts { get; set; }
        public DateTime? LastFailedLoginAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public bool MustChangePassword { get; set; }
        public bool IsMfaEnabled { get; set; }
        public string MfaSecret { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class RoleInfo
    {
        public int RoleId { get; set; }
        public string RoleCode { get; set; }
        public string RoleName { get; set; }
        public byte HierarchyLevel { get; set; }
    }

    public class PermissionInfo
    {
        public int PermissionId { get; set; }
        public string PermissionCode { get; set; }
        public string PermissionName { get; set; }
        public string Module { get; set; }
    }

    public class UserRepository
    {
                public UserInfo GetById(int userId)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT * FROM dbo.Users WHERE UserId = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", userId);
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        if (dt.Rows.Count == 0) return null;
                        return MapUser(dt.Rows[0]);
                    }
                }
            }
        }

        public UserInfo GetByUsername(string username)
        {
            var dt = DbHelper.ExecuteDataTable(StoredProcedures.UserGetByUsername, cmd =>
            {
                DbHelper.AddParameter(cmd, "@Username", username, SqlDbType.NVarChar, 50);
            });

            if (dt.Rows.Count == 0)
                return null;

            var row = dt.Rows[0];
            return MapUser(row);
        }

        public void UpdateLoginSuccess(int userId)
        {
            DbHelper.ExecuteNonQuery(StoredProcedures.UserUpdateLoginSuccess, cmd =>
            {
                DbHelper.AddParameter(cmd, "@UserId", userId, SqlDbType.Int);
            });
        }

        public void UpdateLoginFailure(int userId, int maxAttempts = AppConstants.MaxFailedLoginAttempts)
        {
            DbHelper.ExecuteNonQuery(StoredProcedures.UserUpdateLoginFailure, cmd =>
            {
                DbHelper.AddParameter(cmd, "@UserId", userId, SqlDbType.Int);
                DbHelper.AddParameter(cmd, "@MaxAttempts", maxAttempts, SqlDbType.Int);
            });
        }

        public void InsertLoginHistory(int? userId, string usernameAttempt, LoginStatus status,
            string ipAddress = null, string userAgent = null, string failureReason = null)
        {
            DbHelper.ExecuteNonQuery(StoredProcedures.LoginHistoryInsert, cmd =>
            {
                DbHelper.AddParameter(cmd, "@UserId", userId.HasValue ? (object)userId.Value : DBNull.Value, SqlDbType.Int);
                DbHelper.AddParameter(cmd, "@UsernameAttempt", usernameAttempt, SqlDbType.NVarChar, 50);
                DbHelper.AddParameter(cmd, "@LoginStatus", (byte)status, SqlDbType.TinyInt);
                DbHelper.AddParameter(cmd, "@IpAddress", ipAddress, SqlDbType.NVarChar, 45);
                DbHelper.AddParameter(cmd, "@UserAgent", userAgent, SqlDbType.NVarChar, 500);
                DbHelper.AddParameter(cmd, "@FailureReason", failureReason, SqlDbType.NVarChar, 200);
            });
        }

        public void GetRolesAndPermissions(int userId, out List<RoleInfo> roles, out List<PermissionInfo> permissions)
        {
            roles = new List<RoleInfo>();
            permissions = new List<PermissionInfo>();

            var ds = DbHelper.ExecuteDataSet(StoredProcedures.UserGetRolesAndPermissions, cmd =>
            {
                DbHelper.AddParameter(cmd, "@UserId", userId, SqlDbType.Int);
            });

            if (ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    roles.Add(new RoleInfo
                    {
                        RoleId = Convert.ToInt32(row["RoleId"]),
                        RoleCode = row["RoleCode"].ToString(),
                        RoleName = row["RoleName"].ToString(),
                        HierarchyLevel = Convert.ToByte(row["HierarchyLevel"])
                    });
                }
            }

            if (ds.Tables.Count > 1)
            {
                foreach (DataRow row in ds.Tables[1].Rows)
                {
                    permissions.Add(new PermissionInfo
                    {
                        PermissionId = Convert.ToInt32(row["PermissionId"]),
                        PermissionCode = row["PermissionCode"].ToString(),
                        PermissionName = row["PermissionName"].ToString(),
                        Module = row["Module"].ToString()
                    });
                }
            }
        }

        public void InsertAudit(int? userId, string action, string entityType = null, string entityId = null,
            string oldValues = null, string newValues = null, string ipAddress = null, string userAgent = null)
        {
            DbHelper.ExecuteNonQuery(StoredProcedures.AuditInsert, cmd =>
            {
                DbHelper.AddParameter(cmd, "@UserId", userId.HasValue ? (object)userId.Value : DBNull.Value, SqlDbType.Int);
                DbHelper.AddParameter(cmd, "@Action", action, SqlDbType.NVarChar, 100);
                DbHelper.AddParameter(cmd, "@EntityType", entityType, SqlDbType.NVarChar, 50);
                DbHelper.AddParameter(cmd, "@EntityId", entityId, SqlDbType.NVarChar, 50);
                DbHelper.AddParameter(cmd, "@OldValues", oldValues, SqlDbType.NVarChar, -1);
                DbHelper.AddParameter(cmd, "@NewValues", newValues, SqlDbType.NVarChar, -1);
                DbHelper.AddParameter(cmd, "@IpAddress", ipAddress, SqlDbType.NVarChar, 45);
                DbHelper.AddParameter(cmd, "@UserAgent", userAgent, SqlDbType.NVarChar, 500);
            });
        }

        private static UserInfo MapUser(DataRow row)
        {
            return new UserInfo
            {
                UserId = Convert.ToInt32(row["UserId"]),
                Username = row["Username"].ToString(),
                Email = row["Email"].ToString(),
                PasswordHash = row["PasswordHash"].ToString(),
                PasswordSalt = row["PasswordSalt"].ToString(),
                UserType = (UserType)Convert.ToByte(row["UserType"]),
                Status = (UserStatus)Convert.ToByte(row["Status"]),
                FailedLoginAttempts = Convert.ToInt32(row["FailedLoginAttempts"]),
                LastFailedLoginAt = row["LastFailedLoginAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["LastFailedLoginAt"]),
                LastLoginAt = row["LastLoginAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["LastLoginAt"]),
                MustChangePassword = Convert.ToBoolean(row["MustChangePassword"]),
                IsMfaEnabled = Convert.ToBoolean(row["IsMfaEnabled"]),
                MfaSecret = row["MfaSecret"] == DBNull.Value ? null : row["MfaSecret"].ToString(),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"])
            };
        }

        public void UpdatePasswordHash(int userId, string passwordHash, string passwordSalt, bool mustChangePassword = false)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    UPDATE dbo.Users
                    SET PasswordHash = @Hash, PasswordSalt = @Salt,
                        MustChangePassword = @MustChange, PasswordChangedAt = SYSUTCDATETIME(),
                        FailedLoginAttempts = 0, LastFailedLoginAt = NULL
                    WHERE UserId = @UserId", conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Hash", passwordHash);
                    cmd.Parameters.AddWithValue("@Salt", passwordSalt);
                    cmd.Parameters.AddWithValue("@MustChange", mustChangePassword);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("The password was not updated because the user record no longer exists.");
                }
            }
        }

        public void SetUserStatus(int userId, byte status)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("UPDATE dbo.Users SET Status = @Status, FailedLoginAttempts = 0, LastFailedLoginAt = NULL WHERE UserId = @UserId", conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        //Added

        public void ActivateCustomer(int userId)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Activate the customer record.
                        using (var cmd = new SqlCommand(@"
                    UPDATE dbo.Customers
                    SET CustomerStatus = 1
                    WHERE UserId = @UserId
                      AND CustomerStatus IN (1, 2)", conn, transaction))
                        {
                            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                            int customerRows = cmd.ExecuteNonQuery();

                            if (customerRows == 0)
                                throw new InvalidOperationException(
                                    "Customer record not found or cannot be activated.");
                        }

                        // Activate the associated login account.
                        using (var cmd = new SqlCommand(@"
                    UPDATE dbo.Users
                    SET Status = 1,
                        FailedLoginAttempts = 0,
                        LastFailedLoginAt = NULL
                    WHERE UserId = @UserId
                      AND UserType = 2", conn, transaction))
                        {
                            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                            int userRows = cmd.ExecuteNonQuery();

                            if (userRows == 0)
                                throw new InvalidOperationException(
                                    "Customer login account not found.");
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public System.Data.DataTable ListUsers(int maxRows = 200)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT TOP (@Max) UserId, Username, Email, UserType, Status, FailedLoginAttempts, LastLoginAt, CreatedAt
                    FROM dbo.Users ORDER BY Username", conn))
                {
                    cmd.Parameters.AddWithValue("@Max", maxRows);
                    using (var da = new System.Data.SqlClient.SqlDataAdapter(cmd))
                    {
                        var dt = new System.Data.DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

    }
}
