using System;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using NexBank.BLL.Services;
using NexBank.Common.Constants;
using NexBank.Common.Exceptions;
using NexBank.DAL.Helpers;

namespace NexBank.Web.Employee
{
    public partial class LoanReview : global::NexBank.Web.BasePage
    {
        private readonly LoanService _loanService = new LoanService();
        private readonly AccountService _accountService = new AccountService();

        protected override string[] RequiredAnyPermissions
        {
            get { return new[] { PermissionCodes.LoanReview, PermissionCodes.LoanApprove }; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Loan Review");
                BindApps();
            }
        }

        private void BindApps()
        {
            try
            {
                int? branchId = GetAssignedBranchId();
                if (!branchId.HasValue)
                {
                    gvApps.DataSource = null;
                    gvApps.DataBind();
                    ShowMessage("No active branch is assigned to your staff profile. Ask an administrator to correct your branch assignment.", false);
                    return;
                }
                gvApps.DataSource = _loanService.GetPendingApplications(CurrentUser, branchId.Value);
                gvApps.DataBind();
            }
            catch (AuthorizationException ex)
            {
                ShowMessage(ex.Message, false);
            }
            catch
            {
                gvApps.DataSource = null;
                gvApps.DataBind();
                ShowMessage("Loan applications could not be loaded. Check the database connection and whether demo or customer applications have been added.", false);
            }
        }

        protected void gvApps_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int appId;
            if (!int.TryParse(e.CommandArgument.ToString(), out appId)) return;

            try
            {
                if (e.CommandName == "Approve")
                {
                    int? branchId = GetAssignedBranchId();
                    if (!branchId.HasValue) throw new AuthorizationException("Your staff profile has no active branch assignment.");
                    var app = _loanService.GetPendingApplications(CurrentUser, branchId.Value)
                        .FirstOrDefault(a => a.LoanApplicationId == appId);
                    if (app == null) throw new AuthorizationException("This application is not in your branch review queue.");

                    int? accountId = null;
                    var accounts = _accountService.GetCustomerAccounts(app.CustomerId, CurrentUser);
                    var first = accounts.FirstOrDefault(a => a.AccountStatus == NexBank.Common.Enums.AccountStatus.Active);
                    if (first == null) throw new BusinessRuleException("This customer has no active account for loan disbursement.");
                    accountId = first.AccountId;

                    var result = _loanService.ApproveAndDisburse(appId, null, null,
                        "Approved by " + CurrentUser.Username, accountId, CurrentUser);

                    ShowMessage(result.Message + " Loan: " + result.LoanNumber + " EMI: Rs: " + result.EMIAmount.ToString("N2"), true);
                }
                else if (e.CommandName == "Reject")
                {
                    var result = _loanService.Reject(appId, "Rejected by " + CurrentUser.Username, CurrentUser);
                    ShowMessage(result.Message, true);
                }

                BindApps();
            }
            catch (BusinessRuleException ex)
            {
                ShowMessage(ex.Message, false);
            }
            catch (AuthorizationException ex)
            {
                ShowMessage(ex.Message, false);
            }
            catch (Exception ex)
            {
                ShowMessage("Operation failed: " + ex.Message, false);
            }
        }

        private int? GetAssignedBranchId()
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(@"SELECT TOP 1 BranchId FROM dbo.Employees
                WHERE UserId=@UserId AND EmploymentStatus=1 AND BranchId IS NOT NULL", conn))
            {
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = CurrentUser.UserId;
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result == null || result == DBNull.Value ? (int?)null : Convert.ToInt32(result);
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
