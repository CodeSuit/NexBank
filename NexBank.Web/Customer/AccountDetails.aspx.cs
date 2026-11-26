using System;
using NexBank.BLL.Services;
using NexBank.Common.Constants;

namespace NexBank.Web.Customer
{
    public partial class AccountDetails : BasePage
    {
        private readonly AccountService _accountService = new AccountService();

        protected override string RequiredPermission
        {
            get { return PermissionCodes.AcctViewOwn; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Account Details");

                int accountId;
                if (!int.TryParse(Request.QueryString["id"], out accountId))
                {
                    ShowError("Invalid account.");
                    return;
                }

                var account = _accountService.GetAccount(accountId, CurrentUser);
                if (account == null)
                {
                    ShowError("Account not found.");
                    return;
                }

                litAccountNo.Text = Encode(account.AccountNumber);
                litBalance.Text = account.CurrentBalance.ToString("N2");
                litTypeStatus.Text = account.AccountType + " / " + account.AccountStatus;
                litBranch.Text = Encode(account.BranchName ?? account.BranchCode ?? "-");
                litIFSC.Text = Encode(string.IsNullOrWhiteSpace(account.IFSCCode) ? "-" : account.IFSCCode);
                litBranchAddress.Text = Encode(string.IsNullOrWhiteSpace(account.BranchAddress) ? "-" : account.BranchAddress);
                lnkPassbook.NavigateUrl = "Passbook.aspx?id=" + accountId;

                var ledger = _accountService.GetTransactionHistory(accountId, CurrentUser, 50);
                gvLedger.DataSource = ledger;
                gvLedger.DataBind();

                pnlDetails.Visible = true;
            }
        }

        private void ShowError(string msg)
        {
            litError.Text = Encode(msg);
            pnlError.Visible = true;
        }
    }
}
