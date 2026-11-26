using System;
using System.Linq;
using NexBank.BLL.Services;
using NexBank.Common.Constants;
using NexBank.Common.Enums;
using NexBank.Common.Exceptions;

namespace NexBank.Web.Customer
{
    public partial class LoanSchedule : BasePage
    {
        private readonly LoanService _loanService = new LoanService();
        private readonly AccountService _accountService = new AccountService();

        protected override string RequiredPermission
        {
            get { return PermissionCodes.LoanApply; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Repayment Schedule");
                BindSchedule();
            }
        }

        private void BindSchedule()
        {
            int loanId;
            if (!int.TryParse(Request.QueryString["id"], out loanId))
            {
                if (litError != null)
                {
                    litError.Text = "Invalid loan.";
                    pnlError.Visible = true;
                }
                return;
            }

            try
            {
                var loan = _loanService.GetLoan(loanId, CurrentUser);
                if (loan == null)
                {
                    ShowPageError("Loan not found.");
                    return;
                }

                if (litLoanNo != null) litLoanNo.Text = Encode(loan.LoanNumber);
                if (litPrincipal != null) litPrincipal.Text = loan.PrincipalAmount.ToString("N2");
                if (litEmi != null) litEmi.Text = loan.EMIAmount.ToString("N2");
                if (litRate != null) litRate.Text = loan.InterestRate.ToString("N2");

                var schedule = _loanService.GetSchedule(loanId, CurrentUser);
                gvSchedule.DataSource = schedule;
                gvSchedule.DataBind();

                var accounts = _accountService.GetCustomerAccounts(CurrentUser)
                    .Where(a => a.AccountStatus == AccountStatus.Active &&
                                (a.AccountType == AccountType.Savings || a.AccountType == AccountType.Current)).ToList();
                ddlPaymentAccount.Items.Clear();
                ddlPaymentAccount.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select account --", ""));
                foreach (var account in accounts)
                {
                    string suffix = account.AccountNumber.Length > 4
                        ? account.AccountNumber.Substring(account.AccountNumber.Length - 4)
                        : account.AccountNumber;
                    ddlPaymentAccount.Items.Add(new System.Web.UI.WebControls.ListItem(
                        string.Format("Account ending {0} · Available Rs: {1:N2}", suffix, account.AvailableBalance),
                        account.AccountId.ToString()));
                }

                var firstUnpaid = schedule.FirstOrDefault(s => s.Status != 1);
                bool hasPayableInstallment = firstUnpaid != null && (firstUnpaid.Status == 0 || firstUnpaid.Status == 2);
                pnlPay.Visible = loan.LoanStatus == 1 && hasPayableInstallment;
                btnPayEmi.Enabled = accounts.Count > 0;
                if (accounts.Count == 0 && pnlPay.Visible && litPayMsg != null)
                    litPayMsg.Text = "<div class='alert alert-warning mt-3 mb-0'>No active account is available for this payment.</div>";
                if (pnlDetails != null) pnlDetails.Visible = true;
            }
            catch (AuthorizationException)
            {
                ShowPageError("This loan is not available to your customer login.");
            }
            catch (Exception)
            {
                ShowPageError("The loan schedule could not be loaded. Please retry or contact your branch.");
            }
        }

        private void ShowPageError(string message)
        {
            if (litError != null) litError.Text = Encode(message);
            if (pnlError != null) pnlError.Visible = true;
            if (pnlDetails != null) pnlDetails.Visible = false;
        }

        protected void btnPayEmi_Click(object sender, EventArgs e)
        {
            Page.Validate("PayEmi");
            if (!Page.IsValid) return;

            try
            {
                int loanId;
                if (!int.TryParse(Request.QueryString["id"], out loanId)) return;

                int accountId;
                if (!int.TryParse(ddlPaymentAccount.SelectedValue, out accountId))
                {
                    if (litPayMsg != null)
                        litPayMsg.Text = "<span class='text-danger ms-2'>Select an active account to pay from.</span>";
                    return;
                }

                var schedule = _loanService.GetSchedule(loanId, CurrentUser);
                var nextItem = schedule.FirstOrDefault(s => s.Status != 1);
                int next = nextItem != null && (nextItem.Status == 0 || nextItem.Status == 2)
                    ? nextItem.InstallmentNumber : 0;

                if (next == 0)
                {
                    if (litPayMsg != null)
                        litPayMsg.Text = "<span class='text-secondary ms-2'>No payable installment is available. Contact your branch if the schedule shows a partial payment.</span>";
                    return;
                }

                string refNo = _loanService.PayInstallment(loanId, next, accountId, CurrentUser);
                if (litPayMsg != null)
                    litPayMsg.Text = "<span class='text-success ms-2'>Paid. Ref: " + Encode(refNo) + "</span>";

                BindSchedule();
            }
            catch (BusinessRuleException ex)
            {
                if (litPayMsg != null)
                    litPayMsg.Text = "<span class='text-danger ms-2'>" + Encode(ex.Message) + "</span>";
            }
            catch (AuthorizationException ex)
            {
                if (litPayMsg != null)
                    litPayMsg.Text = "<span class='text-danger ms-2'>" + Encode(ex.Message) + "</span>";
            }
            catch (Exception)
            {
                if (litPayMsg != null)
                    litPayMsg.Text = "<span class='text-danger ms-2'>Payment could not be completed. Refresh the schedule and check your account before retrying.</span>";
            }
        }
    }
}
