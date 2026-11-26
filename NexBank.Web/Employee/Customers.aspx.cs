using System;
using System.Data;
using System.Data.SqlClient;
using NexBank.Common.Constants;
using NexBank.DAL.Helpers;
using System.Globalization;
using System.Web.UI.WebControls;

namespace NexBank.Web.Employee
{
    public partial class Customers : global::NexBank.Web.BasePage
    {
        protected override string[] RequiredAnyPermissions
        {
            get { return new[] { PermissionCodes.CustViewBranch, "CUST.VIEW_ALL" }; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Customers");
                if (gvCustomers.Columns.Count > 0) gvCustomers.Columns[gvCustomers.Columns.Count - 1].Visible = CurrentUser.HasAnyRole("BRANCH_MGR");
                BindCustomers();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvCustomers.PageIndex = 0;
            BindCustomers();
        }

        protected void gvCustomers_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            gvCustomers.PageIndex = e.NewPageIndex;
            BindCustomers();
        }

        protected void gvCustomers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeactivateCustomer") return;
            if (!CurrentUser.HasAnyRole("BRANCH_MGR")) { ShowError("Only a Branch Manager can deactivate a customer."); return; }
            var control = e.CommandSource as System.Web.UI.Control;
            var row = control == null ? null : control.NamingContainer as GridViewRow;
            if (row == null) return;
            int customerId = Convert.ToInt32(gvCustomers.DataKeys[row.RowIndex].Value, CultureInfo.InvariantCulture);
            try { DeactivateCustomer(customerId); BindCustomers(); ShowError("Customer deactivated. The customer login is disabled and historical records are retained.", false); }
            catch (InvalidOperationException ex) { ShowError(ex.Message); }
            catch (Exception ex) { System.Diagnostics.Trace.TraceError("Customer deactivation failed for customer {0}, user {1}: {2}", customerId, CurrentUser.UserId, ex); ShowError("Customer could not be deactivated. No changes were committed."); }
        }

        private void DeactivateCustomer(int customerId)
        {
            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open(); using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        int userId;
                        using (var cmd = new SqlCommand(@"SELECT c.UserId FROM dbo.Customers c WITH (UPDLOCK,HOLDLOCK)
                            INNER JOIN dbo.Employees e ON e.BranchId=c.BranchId AND e.UserId=@ApproverId AND e.EmploymentStatus=1
                            WHERE c.CustomerId=@CustomerId AND c.CustomerStatus=1
                              AND EXISTS (SELECT 1 FROM dbo.Accounts a WHERE a.CustomerId=c.CustomerId)
                              AND NOT EXISTS (SELECT 1 FROM dbo.Accounts a WHERE a.CustomerId=c.CustomerId
                                  AND (a.AccountStatus<>3 OR a.CurrentBalance<>0 OR a.AvailableBalance<>0))", conn, tx))
                        {
                            cmd.Parameters.Add("@ApproverId", SqlDbType.Int).Value = CurrentUser.UserId;
                            cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                            object value = cmd.ExecuteScalar();
                            if (value == null || value == DBNull.Value) throw new InvalidOperationException("Customer cannot be deactivated. The customer must belong to your branch, have at least one linked account, and every linked account must be Closed with zero current and available balances.");
                            userId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
                        }
                        using (var cmd = new SqlCommand("UPDATE dbo.Customers SET CustomerStatus=2, UpdatedAt=SYSUTCDATETIME(), UpdatedBy=@UserId WHERE CustomerId=@CustomerId AND CustomerStatus=1", conn, tx))
                        {
                            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = CurrentUser.UserId;
                            cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                            if (cmd.ExecuteNonQuery()!=1) throw new InvalidOperationException("Customer status changed. Refresh and retry.");
                        }
                        if (userId > 0)
                        {
                            using (var cmd = new SqlCommand("UPDATE dbo.Users SET Status=2, UpdatedAt=SYSUTCDATETIME(), UpdatedBy=@ApproverId WHERE UserId=@CustomerUserId AND UserType=2", conn, tx))
                            {
                                cmd.Parameters.Add("@ApproverId", SqlDbType.Int).Value = CurrentUser.UserId;
                                cmd.Parameters.Add("@CustomerUserId", SqlDbType.Int).Value = userId;
                                cmd.ExecuteNonQuery();
                            }
                        }
                        using (var cmd = new SqlCommand(@"INSERT INTO dbo.AuditLogs (UserId,Action,EntityType,EntityId,OldValues,NewValues,IpAddress,UserAgent)
                            VALUES (@UserId,'CUSTOMER_DEACTIVATED','Customer',@EntityId,N'{""customerStatus"":1}',N'{""customerStatus"":2,""loginDisabled"":true}',@Ip,@Agent)", conn, tx))
                        {
                            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = CurrentUser.UserId;
                            cmd.Parameters.Add("@EntityId", SqlDbType.NVarChar,50).Value = customerId.ToString(CultureInfo.InvariantCulture);
                            cmd.Parameters.Add("@Ip", SqlDbType.NVarChar,45).Value = (object)SessionHelper.GetClientIpAddress() ?? DBNull.Value;
                            string agent=SessionHelper.GetUserAgent(); if(agent!=null && agent.Length>500) agent=agent.Substring(0,500);
                            cmd.Parameters.Add("@Agent", SqlDbType.NVarChar,500).Value=(object)agent ?? DBNull.Value;
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        private void ShowError(string message, bool error = true)
        {
            pnlError.Visible = true; pnlError.CssClass = error ? "alert alert-danger" : "alert alert-success"; litError.Text = Server.HtmlEncode(message);
        }

        private void BindCustomers()
        {
            pnlError.Visible = false;
            try
            {
                bool all = HasPermission("CUST.VIEW_ALL");
                using (var conn = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(@"SELECT c.CustomerId, c.CustomerCode,
                    CASE WHEN c.CustomerType=1 THEN LTRIM(RTRIM(ISNULL(c.FirstName,'')+' '+ISNULL(c.MiddleName+' ','')+ISNULL(c.LastName,''))) ELSE ISNULL(c.BusinessName,'') END CustomerName,
                    ISNULL(c.Email,'') Email, ISNULL(c.Mobile,'') Mobile, ISNULL(b.BranchName,'-') BranchName,
                    CASE c.KYCStatus WHEN 0 THEN 'Pending' WHEN 1 THEN 'In progress' WHEN 2 THEN 'Verified' WHEN 3 THEN 'Rejected' WHEN 4 THEN 'Expired' ELSE 'Unknown' END KYCStatusName,
                    c.CreatedAt
                    FROM dbo.Customers c LEFT JOIN dbo.Branches b ON b.BranchId=c.BranchId
                    WHERE (@All=1 OR c.BranchId=(SELECT e.BranchId FROM dbo.Employees e WHERE e.UserId=@UserId AND e.EmploymentStatus=1))
                    AND (@Search='' OR c.CustomerCode LIKE @Pattern OR c.FirstName LIKE @Pattern OR c.MiddleName LIKE @Pattern OR c.LastName LIKE @Pattern OR c.BusinessName LIKE @Pattern OR c.Email LIKE @Pattern OR c.Mobile LIKE @Pattern)
                    AND c.CustomerStatus=1
                    AND (@Kyc='' OR c.KYCStatus=TRY_CONVERT(TINYINT,@Kyc))
                    ORDER BY c.CreatedAt DESC, c.CustomerId DESC", conn))
                {
                    cmd.Parameters.Add("@All", SqlDbType.Bit).Value = all;
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = CurrentUser.UserId;
                    string search = txtSearch.Text.Trim();
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = search;
                    cmd.Parameters.Add("@Pattern", SqlDbType.NVarChar, 202).Value = "%" + search.Replace("%", "[%]").Replace("_", "[_]") + "%";
                    cmd.Parameters.Add("@Kyc", SqlDbType.NVarChar, 4).Value = ddlKyc.SelectedValue;
                    conn.Open();
                    var table = new DataTable();
                    using (var adapter = new SqlDataAdapter(cmd)) adapter.Fill(table);
                    gvCustomers.DataSource = table;
                    gvCustomers.DataBind();
                }
            }
            catch
            {
                pnlError.Visible = true;
                litError.Text = "Customer records could not be loaded. Check database availability and branch assignment.";
            }
        }
    }
}
