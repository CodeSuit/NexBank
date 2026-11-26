using System;
using NexBank.BLL.Services;
using NexBank.Common.Constants;

namespace NexBank.Web.Customer
{
    public partial class Accounts : BasePage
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
                if (master != null) master.SetPageTitle("My Accounts");

                var accounts = _accountService.GetCustomerAccounts(CurrentUser);
                gvAccounts.DataSource = accounts;
                gvAccounts.DataBind();
            }
        }
    }
}
