using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NexBank.Common.Constants;
using NexBank.DAL.Helpers;

namespace NexBank.Web.Regional
{
    public partial class Dashboard : BasePage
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
                if (master != null) master.SetPageTitle("Regional dashboard");
                LoadReport();
            }
        }

        private void LoadReport()
        {
            try
            {
                using (var conn = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(@"SELECT r.RegionCode, r.RegionName,
 (SELECT COUNT(*) FROM dbo.Branches b WHERE b.RegionId=r.RegionId AND b.IsActive=1) AS Branches,
 (SELECT COUNT(*) FROM dbo.Customers c INNER JOIN dbo.Branches b ON b.BranchId=c.BranchId WHERE b.RegionId=r.RegionId AND b.IsActive=1 AND c.CustomerStatus=1) AS ActiveCustomers,
 (SELECT COUNT(*) FROM dbo.Accounts a INNER JOIN dbo.Branches b ON b.BranchId=a.BranchId WHERE b.RegionId=r.RegionId AND b.IsActive=1 AND a.AccountStatus=1) AS ActiveAccounts,
 CAST(ISNULL((SELECT SUM(a.CurrentBalance) FROM dbo.Accounts a INNER JOIN dbo.Branches b ON b.BranchId=a.BranchId WHERE b.RegionId=r.RegionId AND b.IsActive=1 AND a.AccountStatus=1),0) AS DECIMAL(18,2)) AS Deposits,
 (SELECT COUNT(*) FROM dbo.Employees e INNER JOIN dbo.Branches b ON b.BranchId=e.BranchId WHERE b.RegionId=r.RegionId AND b.IsActive=1 AND e.EmploymentStatus=1) AS Employees
 FROM dbo.Regions r WHERE r.IsActive=1 ORDER BY r.RegionName", conn))
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    cmd.CommandTimeout = 60;
                    var table = new DataTable();
                    adapter.Fill(table);
                    litReport.Text = RenderTable(table);
                }
            }
            catch (SqlException)
            {
                litReport.Text = "<div class='alert alert-danger'>Unable to load this report. Verify the database migration and reporting table availability, then check the application error log.</div>";
            }
        }

        private string RenderTable(DataTable table)
        {
            if (table.Rows.Count == 0)
                return "<div class='alert alert-info'>No records match this report yet.</div>";

            var html = new StringBuilder();
            html.Append("<div class='exec-report shadow-sm'><div class='d-flex justify-content-between align-items-center mb-3'><strong>Report results</strong><span class='text-secondary small'>");
            html.Append(table.Rows.Count.ToString("N0")).Append(" records</span></div><div class='table-responsive'><table class='table table-hover table-striped align-middle mb-0'><thead class='table-light'><tr>");
            foreach (DataColumn col in table.Columns)
                html.Append("<th scope='col'>").Append(Server.HtmlEncode(col.ColumnName)).Append("</th>");
            html.Append("</tr></thead><tbody>");
            foreach (DataRow row in table.Rows)
            {
                html.Append("<tr>");
                foreach (DataColumn col in table.Columns)
                {
                    object value = row[col];
                    string display = value == DBNull.Value ? "-" :
                        (value is DateTime ? ((DateTime)value).ToString("dd-MMM-yyyy HH:mm") :
                        (value is decimal || value is double || value is float ? Convert.ToDecimal(value).ToString("N2") : Convert.ToString(value)));
                    html.Append("<td>").Append(Server.HtmlEncode(display)).Append("</td>");
                }
                html.Append("</tr>");
            }
            html.Append("</tbody></table></div></div>");
            return html.ToString();
        }
    }
}
