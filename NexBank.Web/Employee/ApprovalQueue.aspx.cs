using System;
using System.Web.UI.WebControls;
using NexBank.BLL.Services;
using NexBank.Common.Constants;
using NexBank.Common.Exceptions;
using System.Data;
using System.Data.SqlClient;
using NexBank.DAL.Helpers;

namespace NexBank.Web.Employee
{
    public partial class ApprovalQueue : global::NexBank.Web.BasePage
    {
        private readonly TransferService _transferService = new TransferService();

        protected override string[] RequiredAnyPermissions
        {
            get
            {
                return new[] { PermissionCodes.ApprView, PermissionCodes.ApprDecide, PermissionCodes.XferApprove };
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Approval Queue");
                BindApprovals();
            }
        }

        private void BindApprovals()
        {
            try
            {
                int branchId;
                using (var conn = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(@"SELECT TOP 1 BranchId FROM dbo.Employees
                    WHERE UserId=@UserId AND EmploymentStatus=1 AND BranchId IS NOT NULL", conn))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = CurrentUser.UserId;
                    conn.Open();
                    object value = cmd.ExecuteScalar();
                    if (value == null || value == DBNull.Value)
                    {
                        ShowMessage("Your employee profile is not assigned to an active branch. Contact an administrator.", false);
                        gvApprovals.DataSource = null;
                        gvApprovals.DataBind();
                        return;
                    }
                    branchId = Convert.ToInt32(value);
                }

                // Approval queue is scoped to the authenticated employee's actual branch.
                var list = _transferService.GetPendingApprovals(CurrentUser, branchId);
                gvApprovals.DataSource = list;
                gvApprovals.DataBind();
            }
            catch (AuthorizationException ex)
            {
                ShowMessage(ex.Message, false);
            }
            catch
            {
                gvApprovals.DataSource = null;
                gvApprovals.DataBind();
            }
        }

        protected void gvApprovals_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Approve" && e.CommandName != "Reject")
                return;

            int id;
            if (!int.TryParse(e.CommandArgument.ToString(), out id))
                return;

            try
            {
                bool approve = e.CommandName == "Approve";
                var result = _transferService.DecideApproval(id, approve,
                    approve ? "Approved via queue" : "Rejected via queue", CurrentUser);

                ShowMessage(result.Message, result.Success);
                BindApprovals();
            }
            catch (BusinessRuleException ex)
            {
                ShowMessage(ex.Message, false);
            }
            catch (AuthorizationException ex)
            {
                ShowMessage(ex.Message, false);
            }
            catch (Exception)
            {
                ShowMessage("Decision failed.", false);
            }
        }

        private void ShowMessage(string message, bool success)
        {
            litMessage.Text = Encode(message);
            pnlMessage.CssClass = success ? "alert alert-success" : "alert alert-danger";
            pnlMessage.Visible = true;
        }
    }
}
