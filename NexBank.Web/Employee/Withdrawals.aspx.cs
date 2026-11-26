using System;
using NexBank.BLL.Services;
using NexBank.Common.Constants;
using NexBank.Common.Exceptions;

namespace NexBank.Web.Employee
{
    public partial class Withdrawals : global::NexBank.Web.BasePage
    {
        private readonly AccountService _accountService = new AccountService();

        protected override string RequiredPermission
        {
            get { return PermissionCodes.AcctWithdraw; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Cash Withdrawal");
            }
        }

        protected void btnLookup_Click(object sender, EventArgs e)
        {
            ShowAccountInfo(txtAccountNumber.Text.Trim());
        }

        protected void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                decimal amount;
                if (!decimal.TryParse(txtAmount.Text.Trim(), out amount) || amount <= 0)
                {
                    ShowMessage("Please enter a valid amount.", false);
                    return;
                }

                var account = _accountService.GetAccountByNumber(txtAccountNumber.Text.Trim());
                if (account == null)
                {
                    ShowMessage("Account not found.", false);
                    pnlAccountInfo.Visible = false;
                    return;
                }

                BindAccountInfo(account);

                var result = _accountService.Withdraw(account.AccountId, amount, txtNarration.Text.Trim(), CurrentUser);

                ShowMessage(string.Format(
                    "Success. Ref: {0} | New Balance: Rs:  {1:N2} | IFSC: {2}",
                    result.TransactionReference,
                    result.NewBalance,
                    string.IsNullOrWhiteSpace(account.IFSCCode) ? "-" : account.IFSCCode), true);

                txtAmount.Text = string.Empty;
            }
            catch (InsufficientBalanceException)
            {
                ShowMessage("Insufficient balance for this withdrawal.", false);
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
                ShowMessage("An unexpected error occurred while posting the withdrawal.", false);
            }
        }

        private void ShowAccountInfo(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                ShowMessage("Enter an account number to lookup.", false);
                pnlAccountInfo.Visible = false;
                return;
            }

            var account = _accountService.GetAccountByNumber(accountNumber);
            if (account == null)
            {
                ShowMessage("Account not found.", false);
                pnlAccountInfo.Visible = false;
                return;
            }

            BindAccountInfo(account);
            pnlMessage.Visible = false;
        }

        private void BindAccountInfo(NexBank.DAL.Repositories.AccountInfo account)
        {
            litHolder.Text = Encode(account.CustomerName ?? account.CustomerCode ?? "-");
            litBranch.Text = Encode(account.BranchName ?? account.BranchCode ?? "-");
            litIFSC.Text = Encode(string.IsNullOrWhiteSpace(account.IFSCCode) ? "-" : account.IFSCCode);
            litBalance.Text = account.AvailableBalance.ToString("N2");
            litStatus.Text = Encode(account.AccountStatus.ToString());
            pnlAccountInfo.Visible = true;
        }

        private void ShowMessage(string message, bool success)
        {
            litMessage.Text = Encode(message);
            pnlMessage.CssClass = success ? "alert alert-success" : "alert alert-danger";
            pnlMessage.Visible = true;
        }
    }
}
