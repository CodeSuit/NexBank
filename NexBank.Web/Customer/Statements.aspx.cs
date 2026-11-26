using System;
using System.Data;
using NexBank.BLL.Services;
using NexBank.Common.Constants;
using NexBank.Common.Helpers;

namespace NexBank.Web.Customer
{
    public partial class Statements : BasePage
    {
        private readonly ReportService _reports = new ReportService();
        private readonly AccountService _accounts = new AccountService();

        protected override string RequiredPermission { get { return PermissionCodes.AcctViewOwn; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFrom.Text = DateTime.Today.AddMonths(-1).ToString("yyyy-MM-dd");
                txtTo.Text = DateTime.Today.ToString("yyyy-MM-dd");
                var m = Master as MasterPages.Main;
                if (m != null) m.SetPageTitle("Statements");
            }
        }

        DataTable LoadData()
        {
            DateTime f, t;
            DateTime.TryParse(txtFrom.Text, out f);
            DateTime.TryParse(txtTo.Text, out t);
            var accounts = _accounts.GetCustomerAccounts(CurrentUser);
            if (accounts.Count == 0)
                return new DataTable();
            return _reports.Transactions(CurrentUser, accounts[0].AccountId, f, t, null);
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            gv.DataSource = LoadData();
            gv.DataBind();
            Session["Stmt"] = gv.DataSource;
        }

        protected void btnExcel_Click(object sender, EventArgs e)
        {
            var dt = Session["Stmt"] as DataTable ?? LoadData();
            var bytes = ReportExportHelper.ToExcelXml(dt, "Statement");
            ReportExportHelper.WriteDownload(Response, bytes, "NexBank_Statement.xls", "application/vnd.ms-excel");
        }
    }
}
