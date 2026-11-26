using System;
using System.Web.UI;
using NexBank.BLL.Models;
using NexBank.BLL.Services;

namespace NexBank.Web.Public
{
    public partial class CEOLogin : Page
    {
        private readonly AuthService _authService = new AuthService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && SessionHelper.IsAuthenticated())
            {
                var user = SessionHelper.GetAuthenticatedUser();
                if (user != null && (user.HasPermission("DASH.CEO") || user.HasPermission("REPORT.BANK_WIDE") ||
                    user.HasAnyRole("CEO", "CFO", "COO", "BOARD", "CHAIRMAN")))
                    Response.Redirect("~/Executive/CEODashboard.aspx", true);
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

            // Restrict this portal to executive roles only
            if (!result.User.HasPermission("DASH.CEO") &&
                !result.User.HasPermission("DASH.CFO") &&
                !result.User.HasPermission("REPORT.BANK_WIDE") &&
                !result.User.HasAnyRole("CEO", "CFO", "COO", "BOARD", "CHAIRMAN", "CRO"))
            {
                litError.Text = "This account is not authorized for the Executive portal.";
                pnlError.Visible = true;
                txtPassword.Text = string.Empty;
                return;
            }

            SessionHelper.SetAuthenticatedUser(result.User);
            Response.Redirect("~/Executive/CEODashboard.aspx", true);
        }
    }
}
