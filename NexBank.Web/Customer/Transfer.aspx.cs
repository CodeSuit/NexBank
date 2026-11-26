using System;
using System.Web.UI.WebControls;
using NexBank.BLL.Services;
using NexBank.Common.Constants;
using NexBank.Common.Exceptions;

namespace NexBank.Web.Customer
{
    public partial class Transfer : BasePage
    {
        private readonly AccountService _accountService = new AccountService();
        private readonly TransferService _transferService = new TransferService();

        protected override string RequiredPermission
        {
            get { return PermissionCodes.XferInitiate; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Fund Transfer");

                // Generate idempotency key once per form load
                hfIdempotencyKey.Value = Guid.NewGuid().ToString("N");

                var accounts = _accountService.GetCustomerAccounts(CurrentUser);
                ddlFromAccount.Items.Clear();
                foreach (var a in accounts)
                {
                    ddlFromAccount.Items.Add(new ListItem(
                        a.AccountNumber + " (Rs:  " + a.CurrentBalance.ToString("N2") + ")",
                        a.AccountNumber));
                }
            }
        }

        protected void btnTransfer_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                decimal amount;
                if (!decimal.TryParse(txtAmount.Text.Trim(), out amount) || amount <= 0)
                {
                    ShowMessage("Enter a valid amount.", false);
                    return;
                }

                string fromAcc = ddlFromAccount.SelectedValue;
                string toAcc = txtToAccount.Text.Trim();
                string key = hfIdempotencyKey.Value;
                if (string.IsNullOrEmpty(key))
                    key = Guid.NewGuid().ToString("N");

                var result = _transferService.InitiateInternalTransfer(
                    fromAcc, toAcc, amount, txtNarration.Text.Trim(), key, CurrentUser);

                ShowMessage(result.Message +
                    (result.RequiresApproval
                        ? " Approval Ref: " + result.ApprovalReference
                        : " Txn Ref: " + result.TransferReference), true);

                // New key for next attempt
                hfIdempotencyKey.Value = Guid.NewGuid().ToString("N");
                txtAmount.Text = string.Empty;
            }
            catch (InsufficientBalanceException)
            {
                ShowMessage("Insufficient balance.", false);
            }
            catch (AuthorizationException ex)
            {
                ShowMessage(ex.Message, false);
            }
            catch (BusinessRuleException ex)
            {
                ShowMessage(ex.Message, false);
            }
            catch (Exception)
            {
                ShowMessage("Transfer failed due to an unexpected error.", false);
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
