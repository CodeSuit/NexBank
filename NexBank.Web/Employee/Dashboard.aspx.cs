
using System;
using System.Data;
using System.Data.SqlClient;
using NexBank.Common.Constants;
using NexBank.DAL.Helpers;

namespace NexBank.Web.Employee
{
    public partial class Dashboard : global::NexBank.Web.BasePage
    {
        protected override string RequiredPermission
        {
            get { return null; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;

                if (master != null)
                    master.SetPageTitle("Employee Dashboard");

                BindHeader();
                BindRoleActions();
                BindAccounts();
            }
        }

        private void BindHeader()
        {
            if (CurrentUser.Roles != null &&
                CurrentUser.Roles.Count > 0)
            {
                litRole.Text = Encode(
                    CurrentUser.Roles[0].RoleName);
            }
            else
            {
                litRole.Text = Encode(
                    CurrentUser.UserType.ToString());
            }
        }

        private void BindRoleActions()
        {
            bool isManager =
                CurrentUser.HasAnyRole("BRANCH_MGR");

            bool canActivate =
                CurrentUser.HasPermission(
                    PermissionCodes.AcctActivate);

            pnlAccountActivation.Visible =
                isManager && canActivate;

            pnlAccountDeactivation.Visible =
                isManager && canActivate;

            pnlCseActions.Visible =
                CurrentUser.HasAnyRole("CSE");

            pnlTellerActions.Visible =
                CurrentUser.HasAnyRole("TELLER");

            pnlBmActions.Visible =
                isManager;
        }

        private void BindAccounts()
        {
            pnlDataMessage.Visible = false;
            litDataMessage.Text = string.Empty;

            gvAccounts.DataSource = null;
            gvAccounts.DataBind();

            try
            {
                using (SqlConnection conn =
                    DbHelper.CreateConnection())
                {
                    conn.Open();

                    int branchId = 0;
                    string branchName = string.Empty;

                    // STEP 1: Get employee branch

                    using (SqlCommand cmd =
                        new SqlCommand(@"
                            SELECT TOP 1
                                e.BranchId,
                                b.BranchName
                            FROM dbo.Employees e
                            LEFT JOIN dbo.Branches b
                                ON b.BranchId = e.BranchId
                            WHERE e.UserId = @UserId
                              AND e.EmploymentStatus = 1
                            ORDER BY e.BranchId;
                        ", conn))
                    {
                        cmd.Parameters.Add(
                            "@UserId",
                            SqlDbType.Int
                        ).Value = CurrentUser.UserId;

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ShowMessage(
                                    "No active employee record or branch assignment was found. Contact your administrator."
                                );

                                litBranch.Text = "Unassigned";
                                return;
                            }

                            if (reader["BranchId"] == DBNull.Value)
                            {
                                ShowMessage(
                                    "Your employee profile does not have a branch assigned."
                                );

                                litBranch.Text = "Unassigned";
                                return;
                            }

                            branchId = Convert.ToInt32(
                                reader["BranchId"]);

                            branchName =
                                reader["BranchName"] == DBNull.Value
                                ? "Branch #" + branchId
                                : Convert.ToString(
                                    reader["BranchName"]);
                        }
                    }

                    litBranch.Text = Encode(branchName);

                    // STEP 2: Get recent branch accounts
                    // Customer information is joined directly.

                    DataTable dt = new DataTable();

                    using (SqlCommand cmd =
                        new SqlCommand(@"
                            SELECT TOP 6
                                a.AccountId,
                                a.AccountNumber,
                                c.CustomerCode,

                                LTRIM(RTRIM(
                                    ISNULL(c.FirstName, '') + ' ' +
                                    ISNULL(c.MiddleName + ' ', '') +
                                    ISNULL(c.LastName, '')
                                )) AS CustomerName,

                                a.AccountType,

                                CASE
                                    WHEN a.AccountStatus = 1
                                        THEN 'Active'
                                    WHEN a.AccountStatus = 0
                                        THEN 'Pending'
                                    ELSE 'Other'
                                END AS AccountStatus,

                                a.CurrentBalance

                            FROM dbo.Accounts a

                            LEFT JOIN dbo.Customers c
                                ON c.CustomerId = a.CustomerId
                               AND c.BranchId = a.BranchId

                            WHERE a.BranchId = @BranchId

                            ORDER BY a.CreatedAt DESC;
                        ", conn))
                    {
                        cmd.Parameters.Add(
                            "@BranchId",
                            SqlDbType.Int
                        ).Value = branchId;

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }

                    // STEP 3: Bind GridView

                    gvAccounts.DataSource = dt;
                    gvAccounts.DataBind();

                    if (dt.Rows.Count == 0)
                    {
                        ShowMessage(
                            "No accounts are available for your assigned branch."
                        );
                    }
                }
            }
            catch (Exception)
            {
                gvAccounts.DataSource = null;
                gvAccounts.DataBind();

                ShowMessage(
                    "Unable to load branch accounts. Check database connectivity, employee assignment and account data."
                );
            }
        }

        private void ShowMessage(string message)
        {
            litDataMessage.Text = Encode(message);
            pnlDataMessage.Visible = true;
        }
    }
}
