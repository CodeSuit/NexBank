using System;
using System.Web.UI;
using NexBank.BLL.Models;
using NexBank.BLL.Services;

namespace NexBank.Web.Public
{
    public partial class AdminLogin : Page
    {
        private readonly AuthService _authService = new AuthService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && SessionHelper.IsAuthenticated())
            {
                var user = SessionHelper.GetAuthenticatedUser();
                if (user != null && (user.HasPermission("ADMIN.USERS") || user.HasAnyRole("APP_ADMIN", "SYS_ADMIN")))
                    Response.Redirect("~/Admin/Dashboard.aspx", true);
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

            // Restrict this portal to admin roles only
            if (!result.User.HasPermission("ADMIN.USERS") &&
                !result.User.HasPermission("ADMIN.ROLES") &&
                !result.User.HasPermission("ADMIN.SETTINGS") &&
                !result.User.HasAnyRole("APP_ADMIN", "SYS_ADMIN", "DBA"))
            {
                litError.Text = "This account is not authorized for the Administration portal.";
                pnlError.Visible = true;
                txtPassword.Text = string.Empty;
                return;
            }

            SessionHelper.SetAuthenticatedUser(result.User);
            if (result.User.MustChangePassword)
                Response.Redirect("~/Public/ChangePassword.aspx?mustchange=1", true);
            Response.Redirect("~/Admin/Dashboard.aspx", true);
        }
    }
}
