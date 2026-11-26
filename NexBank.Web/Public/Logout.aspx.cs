using System;
using System.Web.UI;
using NexBank.BLL.Services;

namespace NexBank.Web.Public
{
    public partial class Logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var user = SessionHelper.GetAuthenticatedUser();
            if (user != null)
            {
                var authService = new AuthService();
                authService.Logout(user.UserId, SessionHelper.GetClientIpAddress(), SessionHelper.GetUserAgent());
            }

            SessionHelper.SignOut();
            Response.Redirect("~/Public/Login.aspx", true);
        }
    }
}
