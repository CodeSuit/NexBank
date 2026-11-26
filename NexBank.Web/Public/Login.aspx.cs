using System;
using System.Web.UI;
using NexBank.BLL.Models;
using NexBank.BLL.Services;
using NexBank.Common.Enums;

namespace NexBank.Web.Public
{
    public partial class Login : Page
    {
        private readonly AuthService _authService = new AuthService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // If already authenticated, redirect to appropriate dashboard
                if (SessionHelper.IsAuthenticated())
                {
                    RedirectToDashboard(SessionHelper.GetAuthenticatedUser());
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            pnlError.Visible = false;

            if (!Page.IsValid)
                return;

            var request = new LoginRequest
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                IpAddress = SessionHelper.GetClientIpAddress(),
                UserAgent = SessionHelper.GetUserAgent()
            };

            LoginResult result = _authService.Login(request);

            if (!result.Success)
            {
                ShowError(result.Message);
                txtPassword.Text = string.Empty;
                return;
            }

            // Store authenticated user in session + Forms Auth cookie
            SessionHelper.SetAuthenticatedUser(result.User);

            // Force password change if required
            if (result.User.MustChangePassword)
            {
                Response.Redirect("~/Public/ChangePassword.aspx?mustchange=1", true);
                return;
            }

            RedirectToDashboard(result.User);
        }

        private void RedirectToDashboard(AuthenticatedUser user)
        {
            if (user == null)
            {
                Response.Redirect("~/Public/Login.aspx", true);
                return;
            }

            // Role-based landing page
            if (user.HasPermission("DASH.CEO") || user.HasAnyRole("CEO", "CFO", "COO"))
            {
                Response.Redirect("~/Executive/CEODashboard.aspx", true);
            }
            else if (user.HasPermission("ADMIN.USERS") || user.HasAnyRole("APP_ADMIN", "SYS_ADMIN"))
            {
                Response.Redirect("~/Admin/Dashboard.aspx", true);
            }
            else if (user.HasAnyRole("BRANCH_MGR"))
            {
                Response.Redirect("~/Branch/Dashboard.aspx", true);
            }
            else if (user.HasPermission("DASH.BRANCH") || user.HasAnyRole("TELLER", "CSE"))
            {
                Response.Redirect("~/Employee/Dashboard.aspx", true);
            }
            else if (user.UserType == UserType.Customer || user.HasPermission("DASH.CUSTOMER"))
            {
                Response.Redirect("~/Customer/Dashboard.aspx", true);
            }
            else
            {
                Response.Redirect("~/Employee/Dashboard.aspx", true);
            }
        }

        private void ShowError(string message)
        {
            litError.Text = Server.HtmlEncode(message);
            pnlError.Visible = true;
        }
    }
}
