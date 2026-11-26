using System;
using System.Data;
using System.Data.SqlClient;
using NexBank.Common.Constants;
using NexBank.DAL.Helpers;

namespace NexBank.Web.Admin
{
    public partial class Dashboard : BasePage
    {
        protected override string[] RequiredAnyPermissions
        {
            get
            {
                return new[]
                {
                    PermissionCodes.AdminUsers,
                    PermissionCodes.AdminRoles,
                    PermissionCodes.AdminBranches,
                    PermissionCodes.AdminSettings,
                    PermissionCodes.AdminAuditView
                };
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Admin Dashboard");
                lnkCustomerDirectory.Visible = HasPermission("CUST.VIEW_ALL");
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            try
            {
                using (var conn = DbHelper.CreateConnection())
                {
                    conn.Open();

                    using (var cmd = new SqlCommand(@"
                        SELECT
                            (SELECT COUNT(*) FROM dbo.Users) AS TotalUsers,
                            (SELECT COUNT(*) FROM dbo.Users WHERE Status = 1) AS ActiveUsers,
                            (SELECT COUNT(*) FROM dbo.Users WHERE Status = 3) AS LockedUsers,
                            (SELECT COUNT(*) FROM dbo.Roles WHERE IsActive = 1) AS Roles,
                            (SELECT COUNT(*) FROM dbo.Permissions WHERE IsActive = 1) AS Permissions,
                            (SELECT COUNT(*) FROM dbo.Branches WHERE IsActive = 1) AS Branches,
                            (SELECT COUNT(*) FROM dbo.Regions WHERE IsActive = 1) AS Regions,
                            (SELECT COUNT(*) FROM dbo.Employees WHERE EmploymentStatus = 1) AS Employees,
                            (SELECT COUNT(*) FROM dbo.LoginHistory WHERE LoginStatus = 1 AND CreatedAt >= DATEADD(hour, -24, SYSUTCDATETIME())) AS Logins24h,
                            (SELECT COUNT(*) FROM dbo.Customers) AS Customers
                        ", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            litUsers.Text = Convert.ToInt32(reader["TotalUsers"]).ToString("N0");
                            litUsersActive.Text = Convert.ToInt32(reader["ActiveUsers"]).ToString("N0");
                            litLocked.Text = Convert.ToInt32(reader["LockedUsers"]).ToString("N0");
                            litRoles.Text = Convert.ToInt32(reader["Roles"]).ToString("N0");
                            litPermissions.Text = Convert.ToInt32(reader["Permissions"]).ToString("N0");
                            litBranches.Text = Convert.ToInt32(reader["Branches"]).ToString("N0");
                            litRegions.Text = Convert.ToInt32(reader["Regions"]).ToString("N0");
                            litEmployees.Text = Convert.ToInt32(reader["Employees"]).ToString("N0");
                            litLogins24h.Text = Convert.ToInt32(reader["Logins24h"]).ToString("N0");
                            litCustomers.Text = Convert.ToInt32(reader["Customers"]).ToString("N0");
                        }
                    }

                    using (var cmd = new SqlCommand(@"
                        SELECT
                            CASE Status WHEN 1 THEN 'Active' WHEN 2 THEN 'Inactive' WHEN 3 THEN 'Locked' WHEN 4 THEN 'Suspended' ELSE 'Other' END AS StatusName,
                            CASE UserType WHEN 1 THEN 'Employee' WHEN 2 THEN 'Customer' WHEN 3 THEN 'System' ELSE 'Other' END AS UserTypeName,
                            COUNT(*) AS Cnt
                        FROM dbo.Users
                        GROUP BY Status, UserType
                        ORDER BY Status, UserType", conn))
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        gvUserStatus.DataSource = dt;
                        gvUserStatus.DataBind();
                    }

                    using (var cmd = new SqlCommand(@"
                        SELECT TOP 10 a.CreatedAt, ISNULL(u.Username, '-') AS Username, a.Action, a.IpAddress
                        FROM dbo.AuditLogs a
                        LEFT JOIN dbo.Users u ON a.UserId = u.UserId
                        WHERE a.Action LIKE '%LOGIN%' OR a.Action LIKE '%PASSWORD%' OR a.Action LIKE '%ROLE%'
                           OR a.Action LIKE '%ADMIN%' OR a.Action LIKE '%USER%'
                        ORDER BY a.CreatedAt DESC", conn))
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        gvSecurity.DataSource = dt;
                        gvSecurity.DataBind();
                    }

                    using (var cmd = new SqlCommand(@"
                        SELECT TOP 10 CreatedAt, UsernameAttempt, IpAddress, FailureReason
                        FROM dbo.LoginHistory
                        WHERE LoginStatus = 2 AND CreatedAt >= DATEADD(day, -7, SYSUTCDATETIME())
                        ORDER BY CreatedAt DESC", conn))
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        gvFailedLogins.DataSource = dt;
                        gvFailedLogins.DataBind();
                    }
                }
            }
            catch
            {
                litUsers.Text = litUsersActive.Text = litRoles.Text = litPermissions.Text =
                    litBranches.Text = litRegions.Text = litEmployees.Text = litLogins24h.Text = litCustomers.Text = "-";
                litLocked.Text = "0";
            }
        }
    }
}
