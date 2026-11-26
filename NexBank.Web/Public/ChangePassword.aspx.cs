using System;
using System.Web.UI;
using NexBank.BLL.Services;
using NexBank.Common.Exceptions;

namespace NexBank.Web.Public
{
    public partial class ChangePassword : BasePage
    {
        private readonly AuthService _authService = new AuthService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && CurrentUser != null && !CurrentUser.MustChangePassword)
                lnkContinue.Visible = true;
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            if (!Page.IsValid)
                return;

            try
            {
                _authService.ChangePassword(CurrentUser.UserId, txtCurrentPassword.Text,
                    txtNewPassword.Text, CurrentUser);

                CurrentUser.MustChangePassword = false;
                SessionHelper.SetAuthenticatedUser(CurrentUser);
                txtCurrentPassword.Text = string.Empty;
                txtNewPassword.Text = string.Empty;
                txtConfirmPassword.Text = string.Empty;
                ShowMessage("Your password has been changed. Continue to NexBank.", true);
                lnkContinue.Visible = true;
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
                ShowMessage("We could not update your password. Please try again.", false);
            }
        }

        private void ShowMessage(string message, bool success)
        {
            litMessage.Text = Server.HtmlEncode(message);
            pnlMessage.CssClass = success ? "alert alert-success" : "alert alert-danger";
            pnlMessage.Visible = true;
        }
    }
}
