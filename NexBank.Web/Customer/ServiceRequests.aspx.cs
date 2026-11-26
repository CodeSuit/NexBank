using System;
using System.Data;
using System.Data.SqlClient;
using NexBank.Common.Enums;
using NexBank.DAL.Helpers;

namespace NexBank.Web.Customer
{
    public partial class ServiceRequests : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (CurrentUser.UserType != UserType.Customer)
            { Response.Redirect("~/Error/AccessDenied.aspx", true); return; }
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Service requests");
                BindRequests();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string type = (ddlRequestType.SelectedValue ?? "").Trim();
            string subject = (txtSubject.Text ?? "").Trim();
            string description = (txtDescription.Text ?? "").Trim();
            if (subject.Length < 4 || description.Length < 10 || description.Length > 2000 || type.Length == 0)
            { ShowMessage("Select a service and enter a subject (at least 4 characters) and details (at least 10 characters).", false); return; }
            try
            {
                using (var conn = DbHelper.CreateConnection())
                {
                    conn.Open();
                    int customerId, branchId;
                    using (var cmd = new SqlCommand("SELECT CustomerId, ISNULL(BranchId,0) FROM dbo.Customers WHERE UserId=@UserId AND CustomerStatus=1", conn))
                    {
                        cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = CurrentUser.UserId;
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) { ShowMessage("Your active customer profile was not found. Please contact your branch.", false); return; }
                            customerId = Convert.ToInt32(reader.GetValue(0)); branchId = Convert.ToInt32(reader.GetValue(1));
                        }
                    }
                    using (var tx = conn.BeginTransaction())
                    {
                        string requestNo = "SR" + DateTime.UtcNow.ToString("yyMMddHHmmss") + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
                        int requestId;
                        using (var cmd = new SqlCommand(@"INSERT dbo.ServiceRequests(RequestNumber,CustomerId,RequestType,Subject,Description,Status,Priority,BranchId)
                            VALUES(@No,@CustomerId,@Type,@Subject,@Description,0,2,@BranchId); SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tx))
                        {
                            cmd.Parameters.Add("@No", SqlDbType.NVarChar, 30).Value = requestNo;
                            cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                            cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 50).Value = type;
                            cmd.Parameters.Add("@Subject", SqlDbType.NVarChar, 200).Value = subject;
                            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 2000).Value = (object)description ?? DBNull.Value;
                            cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = branchId > 0 ? (object)branchId : DBNull.Value;
                            requestId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        using (var cmd = new SqlCommand(@"INSERT dbo.AuditLogs(UserId,Action,EntityType,EntityId,NewValues) VALUES(@UserId,'SERVICE_REQUEST_CREATED','ServiceRequest',@Id,@Values)", conn, tx))
                        {
                            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = CurrentUser.UserId;
                            cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = requestId.ToString();
                            cmd.Parameters.Add("@Values", SqlDbType.NVarChar, -1).Value = "{\"requestNumber\":\"" + requestNo + "\",\"type\":\"" + type + "\"}";
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                        txtSubject.Text = ""; txtDescription.Text = "";
                        ShowMessage("Your service request was submitted. Reference: " + requestNo, true);
                    }
                }
                BindRequests();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Service request submission failed for user {0}: {1}", CurrentUser.UserId, ex);
                ShowMessage("We could not submit your request. Please try again or contact your branch.", false);
            }
        }

        protected void gvRequests_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName != "CancelRequest") return;
            int id; if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
            try
            {
                using (var conn = DbHelper.CreateConnection())
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    {
                        int changed;
                        using (var cmd = new SqlCommand(@"UPDATE sr SET Status=4 FROM dbo.ServiceRequests sr INNER JOIN dbo.Customers c ON c.CustomerId=sr.CustomerId WHERE sr.ServiceRequestId=@Id AND c.UserId=@UserId AND sr.Status=0", conn, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = CurrentUser.UserId;
                            changed = cmd.ExecuteNonQuery();
                        }
                        if (changed > 0)
                        {
                            using (var cmd = new SqlCommand("INSERT dbo.AuditLogs(UserId,Action,EntityType,EntityId,NewValues) VALUES(@UserId,'SERVICE_REQUEST_CANCELLED','ServiceRequest',@Id,'{\"status\":4}')", conn, tx))
                            { cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = CurrentUser.UserId; cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = id.ToString(); cmd.ExecuteNonQuery(); }
                        }
                        tx.Commit();
                        ShowMessage(changed > 0 ? "Your request has been cancelled." : "This request cannot be cancelled because it is no longer open.", changed > 0);
                    }
                }
                BindRequests();
            }
            catch (Exception ex)
            { System.Diagnostics.Trace.TraceError("Service request cancellation failed for user {0}: {1}", CurrentUser.UserId, ex); ShowMessage("The request could not be cancelled. Please try again.", false); }
        }

        private void BindRequests()
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(@"SELECT sr.ServiceRequestId,sr.RequestNumber,
                CASE sr.RequestType WHEN 'ACCOUNT_STATEMENT' THEN 'Account statement' WHEN 'CHEQUE_BOOK' THEN 'Cheque book' WHEN 'DEBIT_CARD' THEN 'Debit card' WHEN 'CONTACT_UPDATE' THEN 'Update contact details' WHEN 'KYC_UPDATE' THEN 'KYC update' WHEN 'ACCOUNT_CLOSURE' THEN 'Account closure enquiry' ELSE 'Other' END RequestType,
                sr.Subject,sr.Status,sr.CreatedAt,CASE sr.Status WHEN 0 THEN 'Open' WHEN 1 THEN 'In progress' WHEN 2 THEN 'Resolved' WHEN 3 THEN 'Closed' WHEN 4 THEN 'Cancelled' ELSE 'Unknown' END StatusText
                FROM dbo.ServiceRequests sr INNER JOIN dbo.Customers c ON c.CustomerId=sr.CustomerId WHERE c.UserId=@UserId ORDER BY sr.CreatedAt DESC", conn))
            {
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = CurrentUser.UserId;
                var table = new DataTable(); using (var adapter = new SqlDataAdapter(cmd)) adapter.Fill(table);
                gvRequests.DataSource = table; gvRequests.DataBind();
            }
        }

        private void ShowMessage(string message, bool success)
        {
            litMessage.Text = Encode(message); pnlMessage.CssClass = success ? "alert alert-success" : "alert alert-danger"; pnlMessage.Visible = true;
        }
    }
}
