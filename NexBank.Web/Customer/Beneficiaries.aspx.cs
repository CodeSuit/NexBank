using System;
using System.Web.UI.WebControls;
using NexBank.BLL.Services;
using NexBank.Common.Constants;
using NexBank.Common.Exceptions;

namespace NexBank.Web.Customer
{
    public partial class Beneficiaries : BasePage
    {
        private readonly BeneficiaryService _service = new BeneficiaryService();

        protected override string RequiredPermission
        {
            get { return PermissionCodes.XferBeneficiaryManage; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Beneficiaries");
                BindList();
            }
        }

        private void BindList()
        {
            try
            {
                gvBeneficiaries.DataSource = _service.GetMyBeneficiaries(CurrentUser);
                gvBeneficiaries.DataBind();
            }
            catch (AuthorizationException ex)
            {
                ShowMessage(ex.Message, false);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _service.AddBeneficiary(txtName.Text, txtAccountNumber.Text,
                    txtIFSC.Text, txtBankName.Text, null, txtNickname.Text, CurrentUser);

                ShowMessage("Beneficiary added (verification pending in full workflow).", true);
                txtName.Text = txtAccountNumber.Text = txtNickname.Text = string.Empty;
                BindList();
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

        protected void gvBeneficiaries_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Remove") return;
            int id;
            if (!int.TryParse(e.CommandArgument.ToString(), out id)) return;

            try
            {
                _service.RemoveBeneficiary(id, CurrentUser);
                ShowMessage("Beneficiary removed.", true);
                BindList();
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, false);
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
