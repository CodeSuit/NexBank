using System;
using System.Data;
using System.Data.SqlClient;
using NexBank.DAL.Helpers;

namespace NexBank.Web.Public
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                BindActiveBranches();
        }

        private void BindActiveBranches()
        {
            try
            {
                const string sql = @"
                    SELECT BranchCode, BranchName, AddressLine1, City, State, PostalCode,
                           ISNULL(NULLIF(Phone, ''), 'Contact branch for details') AS Phone,
                           ISNULL(NULLIF(Email, ''), 'Email not available') AS Email
                    FROM dbo.Branches
                    WHERE IsActive = 1
                    ORDER BY State, City, BranchName;";

                using (SqlConnection connection = DbHelper.CreateConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    DataTable branches = new DataTable();
                    adapter.Fill(branches);

                    rptBranches.DataSource = branches;
                    rptBranches.DataBind();

                    litBranchCount.Text = branches.Rows.Count.ToString();
                    pnlNoBranches.Visible = branches.Rows.Count == 0;
                    pnlBranchError.Visible = false;
                }
            }
            catch (Exception)
            {
                rptBranches.DataSource = null;
                rptBranches.DataBind();
                litBranchCount.Text = "0";
                pnlNoBranches.Visible = false;
                pnlBranchError.Visible = true;
                litBranchMessage.Text = "Branch information is temporarily unavailable. Please try again later.";
            }
        }
    }
}
