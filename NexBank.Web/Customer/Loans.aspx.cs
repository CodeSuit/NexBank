using System;
using System.Web.UI.WebControls;
using NexBank.BLL.Services;
using NexBank.Common.Constants;
using NexBank.Common.Exceptions;
using NexBank.DAL.Repositories;

namespace NexBank.Web.Customer
{
    public partial class Loans : BasePage
    {
        private readonly LoanService _loanService = new LoanService();

        protected override string RequiredPermission
        {
            get { return PermissionCodes.LoanApply; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Loans");

                BindProducts();
                BindApplications();
                BindLoans();
            }
        }

        private void BindProducts()
        {
            var products = _loanService.GetProducts();
            ddlProduct.Items.Clear();
            ddlProduct.Items.Add(new ListItem("-- Select Product --", ""));
            foreach (var p in products)
            {
                ddlProduct.Items.Add(new ListItem(
                    string.Format("{0} ({1}% p.a.)", p.ProductName, p.InterestRate),
                    p.LoanProductId.ToString()));
            }
        }

        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlEmi.Visible = false;
            int productId;
            if (!int.TryParse(ddlProduct.SelectedValue, out productId)) return;

            var products = _loanService.GetProducts();
            LoanProductInfo p = null;
            foreach (var x in products)
                if (x.LoanProductId == productId) { p = x; break; }

            if (p != null)
            {
                litProductInfo.Text = string.Format("Amount: Rs: {0:N0} – Rs: {1:N0} · Tenure: {2}–{3} months · Rate: {4}% p.a.",
                    p.MinAmount, p.MaxAmount, p.MinTenureMonths, p.MaxTenureMonths, p.InterestRate);
            }
        }

        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                int productId;
                decimal amount;
                int tenure;
                if (!int.TryParse(ddlProduct.SelectedValue, out productId) ||
                    !decimal.TryParse(txtAmount.Text, out amount) ||
                    !int.TryParse(txtTenure.Text, out tenure))
                {
                    ShowMessage("Select product and enter amount & tenure.", false);
                    return;
                }

                var products = _loanService.GetProducts();
                LoanProductInfo p = null;
                foreach (var x in products)
                    if (x.LoanProductId == productId) { p = x; break; }
                if (p == null) return;

                decimal emi = LoanService.CalculateEMI(amount, p.InterestRate, tenure);
                litEmi.Text = emi.ToString("N2");
                litRate.Text = p.InterestRate.ToString("N2");
                pnlEmi.Visible = true;
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, false);
            }
        }

        protected void btnApply_Click(object sender, EventArgs e)
        {
            try
            {
                int productId;
                decimal amount;
                int tenure;
                if (!int.TryParse(ddlProduct.SelectedValue, out productId) ||
                    !decimal.TryParse(txtAmount.Text, out amount) ||
                    !int.TryParse(txtTenure.Text, out tenure))
                {
                    ShowMessage("Please fill all required fields.", false);
                    return;
                }

                var result = _loanService.Apply(productId, amount, tenure,
                    txtPurpose.Text.Trim(), CurrentUser);

                ShowMessage(string.Format("{0} Application: {1} · Est. EMI: Rs: {2:N2}",
                    result.Message, result.ApplicationNumber, result.EstimatedEMI), true);

                BindApplications();
            }
            catch (BusinessRuleException ex)
            {
                ShowMessage(ex.Message, false);
            }
            catch (AuthorizationException ex)
            {
                ShowMessage(ex.Message, false);
            }
        }

        private void BindApplications()
        {
            gvApplications.DataSource = _loanService.GetMyApplications(CurrentUser);
            gvApplications.DataBind();
        }

        private void BindLoans()
        {
            gvLoans.DataSource = _loanService.GetMyLoans(CurrentUser);
            gvLoans.DataBind();
        }

        protected string GetAppStatusText(byte status)
        {
            switch (status)
            {
                case 0: return "Draft";
                case 1: return "Submitted";
                case 2: return "Under Review";
                case 3: return "Approved";
                case 4: return "Rejected";
                case 5: return "Disbursed";
                case 6: return "Cancelled";
                default: return status.ToString();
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
