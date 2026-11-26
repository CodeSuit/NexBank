using System;
using System.Linq;
using NexBank.BLL.Services;
using NexBank.Common.Constants;

namespace NexBank.Web.Customer
{
    public partial class Dashboard : BasePage
    {
        private readonly AccountService _accountService = new AccountService();

        protected override string RequiredPermission
        {
            get { return PermissionCodes.DashCustomer; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Customer Dashboard");

                litCustomerName.Text = Encode(CurrentUser.Username);
                BindAccounts();
            }
        }

        private void BindAccounts()
        {
            try
            {
                var accounts = _accountService.GetCustomerAccounts(CurrentUser);

                gvAccounts.DataSource = accounts;
                gvAccounts.DataBind();

                litAccountCount.Text = accounts.Count.ToString();
                litTotalBalance.Text = accounts.Sum(a => a.CurrentBalance).ToString("N2");
            }
            catch
            {
                gvAccounts.DataSource = null;
                gvAccounts.DataBind();
            }
        }

        protected void gvAccounts_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            // Reserved for future actions
        }
    }
}
