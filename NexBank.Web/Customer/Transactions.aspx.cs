using System;
using System.Web.UI.WebControls;
using NexBank.BLL.Services;
using NexBank.Common.Constants;

namespace NexBank.Web.Customer
{
    public partial class Transactions : BasePage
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
                if (master != null) master.SetPageTitle("Transactions");

                var accounts = _accountService.GetCustomerAccounts(CurrentUser);
                ddlAccount.Items.Clear();
                foreach (var a in accounts)
                    ddlAccount.Items.Add(new ListItem(a.AccountNumber, a.AccountId.ToString()));

                if (ddlAccount.Items.Count > 0)
                    BindLedger();
            }
        }

        protected void ddlAccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindLedger();
        }

        private void BindLedger()
        {
            int accountId;
            if (!int.TryParse(ddlAccount.SelectedValue, out accountId)) return;

            var list = _accountService.GetTransactionHistory(accountId, CurrentUser, 100);
            gvTxn.DataSource = list;
            gvTxn.DataBind();
        }
    }
}
