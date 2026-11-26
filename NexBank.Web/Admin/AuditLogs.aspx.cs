using System;
using System.Data;
using System.Data.SqlClient;
using NexBank.Common.Constants;
using NexBank.DAL.Helpers;

namespace NexBank.Web.Admin
{
    public partial class AuditLogs : BasePage
    {
        protected override string RequiredPermission { get { return PermissionCodes.AdminAuditView; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Audit Logs");
                BindRows();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblFilterError.Text = String.Empty;
            DateTime fromDate, toDate;
            bool hasFrom = DateTime.TryParse(txtFrom.Text, out fromDate);
            bool hasTo = DateTime.TryParse(txtTo.Text, out toDate);
            if (!String.IsNullOrWhiteSpace(txtFrom.Text) && !hasFrom)
            {
                lblFilterError.Text = "Enter a valid start date.";
                return;
            }
            if (!String.IsNullOrWhiteSpace(txtTo.Text) && !hasTo)
            {
                lblFilterError.Text = "Enter a valid end date.";
                return;
            }
            if (hasFrom && hasTo && fromDate.Date > toDate.Date)
            {
                lblFilterError.Text = "The start date cannot be later than the end date.";
                return;
            }
            BindRows();
        }

        private void BindRows()
        {
            DateTime fromDate, toDate;
            bool hasFrom = DateTime.TryParse(txtFrom.Text, out fromDate);
            bool hasTo = DateTime.TryParse(txtTo.Text, out toDate);
            if (hasTo) toDate = toDate.Date.AddDays(1);

            const string sql = @"
SELECT TOP (500)
       a.AuditLogId,
       a.CreatedAt,
       ISNULL(u.Username, N'[deleted user]') AS Username,
       a.Action,
       a.EntityType,
       a.EntityId,
       a.IpAddress,
       a.UserAgent
FROM dbo.AuditLogs AS a
LEFT JOIN dbo.Users AS u ON u.UserId = a.UserId
WHERE (@Search = N'' OR u.Username LIKE @Like OR a.Action LIKE @Like
       OR a.EntityType LIKE @Like OR CONVERT(nvarchar(100), a.EntityId) LIKE @Like
       OR a.IpAddress LIKE @Like)
  AND (@HasFrom = 0 OR a.CreatedAt >= @FromDate)
  AND (@HasTo = 0 OR a.CreatedAt < @ToDate)
ORDER BY a.CreatedAt DESC, a.AuditLogId DESC;";

            using (SqlConnection connection = DbHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                string search = (txtSearch.Text ?? String.Empty).Trim();
                command.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = search;
                command.Parameters.Add("@Like", SqlDbType.NVarChar, 102).Value = "%" + search + "%";
                command.Parameters.Add("@HasFrom", SqlDbType.Bit).Value = hasFrom;
                command.Parameters.Add("@FromDate", SqlDbType.DateTime2).Value = hasFrom ? (object)fromDate.Date : DBNull.Value;
                command.Parameters.Add("@HasTo", SqlDbType.Bit).Value = hasTo;
                command.Parameters.Add("@ToDate", SqlDbType.DateTime2).Value = hasTo ? (object)toDate : DBNull.Value;

                DataTable table = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(command)) adapter.Fill(table);
                gv.DataSource = table;
                gv.DataBind();
            }
        }
    }
}
