using System;
using System.Data;
using System.Data.SqlClient;
using NexBank.Common.Constants;
using NexBank.DAL.Helpers;

namespace NexBank.Web.Executive
{
    public partial class CEODashboard : BasePage
    {
        protected override string[] RequiredAnyRoles
        {
            get { return new[] { "CEO", "CFO", "COO", "BOARD", "CHAIRMAN", "CRO" }; }
        }

        protected override string[] RequiredAnyPermissions
        {
            get { return new[] { PermissionCodes.DashCeo, PermissionCodes.ReportBankWide }; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("CEO Dashboard");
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
                            (SELECT COUNT(*) FROM dbo.Customers WHERE CustomerStatus = 1) AS TotalCustomers,
                            (SELECT COUNT(*) FROM dbo.Accounts WHERE AccountStatus = 1) AS TotalAccounts,
                            (SELECT ISNULL(SUM(CurrentBalance),0) FROM dbo.Accounts WHERE AccountStatus = 1) AS TotalDeposits,
                            (SELECT COUNT(*) FROM dbo.ApprovalRequests WHERE CurrentStatus = 0) AS PendingApprovals,
                            (SELECT COUNT(*) FROM dbo.Loans WHERE LoanStatus = 1) AS ActiveLoans,
                            (SELECT ISNULL(SUM(OutstandingPrincipal),0) FROM dbo.Loans WHERE LoanStatus = 1) AS LoanOutstanding,
                            (SELECT COUNT(*) FROM dbo.Branches WHERE IsActive = 1) AS Branches,
                            (SELECT COUNT(*) FROM dbo.Employees WHERE EmploymentStatus = 1) AS Employees
                        ", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            litCustomers.Text = Convert.ToInt32(reader["TotalCustomers"]).ToString("N0");
                            litAccounts.Text = Convert.ToInt32(reader["TotalAccounts"]).ToString("N0");
                            litDeposits.Text = Convert.ToDecimal(reader["TotalDeposits"]).ToString("N2");
                            litApprovals.Text = Convert.ToInt32(reader["PendingApprovals"]).ToString("N0");
                            litLoans.Text = Convert.ToInt32(reader["ActiveLoans"]).ToString("N0");
                            litLoanOS.Text = Convert.ToDecimal(reader["LoanOutstanding"]).ToString("N2");
                            litBranches.Text = Convert.ToInt32(reader["Branches"]).ToString("N0");
                            litEmployees.Text = Convert.ToInt32(reader["Employees"]).ToString("N0");
                        }
                    }

                    using (var cmd = new SqlCommand(
                        "SELECT * FROM dbo.vw_BranchPerformance ORDER BY TotalDeposits DESC", conn))
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        gvBranches.DataSource = dt;
                        gvBranches.DataBind();
                    }

                    using (var cmd = new SqlCommand(@"
                        SELECT TOP 8 a.CreatedAt, a.Action, ISNULL(u.Username, '-') AS Username
                        FROM dbo.AuditLogs a
                        LEFT JOIN dbo.Users u ON a.UserId = u.UserId
                        ORDER BY a.CreatedAt DESC", conn))
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        gvAudit.DataSource = dt;
                        gvAudit.DataBind();
                    }
                }
            }
            catch
            {
                litCustomers.Text = litAccounts.Text = litApprovals.Text = litLoans.Text =
                    litBranches.Text = litEmployees.Text = "-";
                litDeposits.Text = litLoanOS.Text = "0.00";
            }
        }
    }
}
