using System;
using System.Web.UI;
using NexBank.BLL.Models;
using NexBank.BLL.Services;
using NexBank.Common.Enums;

namespace NexBank.Web.Public
{
    public partial class StaffLogin : Page
    {
        private readonly AuthService _authService = new AuthService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && SessionHelper.IsAuthenticated())
            {
                var u = SessionHelper.GetAuthenticatedUser();
                if (u != null && u.UserType == UserType.Employee && !u.HasPermission("ADMIN.USERS") && !u.HasPermission("DASH.CEO"))
                    Response.Redirect("~/Employee/Dashboard.aspx", true);
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            pnlError.Visible = false;
            if (!Page.IsValid) return;

            var result = _authService.Login(new LoginRequest
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                IpAddress = SessionHelper.GetClientIpAddress(),
                UserAgent = SessionHelper.GetUserAgent()
            });

            if (!result.Success)
            {
                litError.Text = Server.HtmlEncode(result.Message);
                pnlError.Visible = true;
                txtPassword.Text = string.Empty;
                return;
            }

            var user = result.User;
            bool isStaff =
                user.UserType == UserType.Employee ||
                user.HasPermission("DASH.BRANCH") ||
                user.HasAnyRole("BRANCH_MGR", "TELLER", "CSE", "OPS", "REGIONAL_MGR", "CREDIT_OFFICER");

            bool isAdminOnly = user.HasPermission("ADMIN.USERS") && !user.HasPermission("ACCT.DEPOSIT");
            bool isExecOnly = user.HasPermission("DASH.CEO") && !user.HasPermission("ACCT.DEPOSIT");

            if (!isStaff || isAdminOnly || isExecOnly)
            {
                litError.Text = "This account is not authorized for the Staff / Branch portal. Use Admin or CEO login if applicable.";
                pnlError.Visible = true;
                txtPassword.Text = string.Empty;
                return;
            }

            SessionHelper.SetAuthenticatedUser(user);
            if (user.MustChangePassword)
            {
                Response.Redirect("~/Public/ChangePassword.aspx?mustchange=1", true);
                return;
            }

            if (user.HasAnyRole("BRANCH_MGR"))
                Response.Redirect("~/Branch/Dashboard.aspx", true);

            Response.Redirect("~/Employee/Dashboard.aspx", true);
        }
    }
}
