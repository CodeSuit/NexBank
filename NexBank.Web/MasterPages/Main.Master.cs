using System;
using System.Linq;
using System.Web.UI;
using NexBank.BLL.Models;
using NexBank.Common.Enums;
using NexBank.Common.Constants;

namespace NexBank.Web.MasterPages
{
    public partial class Main : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindUserInfo();
                ConfigureNavigation();
            }
        }

        private void BindUserInfo()
        {
            var user = SessionHelper.GetAuthenticatedUser();
            if (user == null)
            {
                litUserName.Text = "Guest";
                litUserRole.Text = "-";
                return;
            }

            litUserName.Text = Server.HtmlEncode(user.Username);
            if (user.Roles != null && user.Roles.Count > 0)
                litUserRole.Text = Server.HtmlEncode(user.Roles[0].RoleName);
            else
                litUserRole.Text = user.UserType.ToString();
        }

        private void ConfigureNavigation()
        {
            var user = SessionHelper.GetAuthenticatedUser();
            if (user == null) return;

            bool isCustomer = user.UserType == UserType.Customer || user.HasPermission(PermissionCodes.DashCustomer);
            bool isEmployee = user.UserType == UserType.Employee;
            bool isBm = user.HasAnyRole("BRANCH_MGR");
            bool isCse = user.HasAnyRole("CSE");
            bool isTeller = user.HasAnyRole("TELLER");

            if (isCustomer)
                phCustomerNav.Visible = true;

            if (isEmployee &&
                (user.HasPermission(PermissionCodes.DashBranch) ||
                 user.HasPermission(PermissionCodes.CustKycVerify) ||
                 user.HasAnyRole("BRANCH_MGR", "TELLER", "CSE")))
            {
                phEmployeeNav.Visible = true;

                // CSE and BM own customer onboarding and KYC work.
                phStaffCustomersNav.Visible = (isCse || isBm) &&
                    user.HasPermission(PermissionCodes.CustViewBranch);
                phAccountOpeningNav.Visible = (isCse || isBm) &&
                    user.HasPermission(PermissionCodes.AcctOpen);
                phKycReviewNav.Visible = (isCse || isBm) &&
                    user.HasPermission(PermissionCodes.CustKycVerify);

                // Teller and BM perform cash operations. Page-level permission checks remain authoritative.
                phDepositsNav.Visible = (isTeller || isBm) &&
                    user.HasPermission(PermissionCodes.AcctDeposit);
                phWithdrawalsNav.Visible = (isTeller || isBm) &&
                    user.HasPermission(PermissionCodes.AcctWithdraw);
                phPrintPassbookNav.Visible = isTeller || isBm;
                phEmployeeTransactionsNav.Visible = isTeller || isBm;

                // Approvals, loan review, branch dashboard and account deactivation are BM functions.
                phBmBranchDashboardNav.Visible = isBm;
                phAccountDeactivationNav.Visible = isBm &&
                    user.HasPermission(PermissionCodes.AcctActivate);
                phApprovalsNav.Visible = isBm &&
                    (user.HasPermission(PermissionCodes.ApprView) || user.HasPermission(PermissionCodes.ApprDecide));
                phLoanReviewNav.Visible = isBm &&
                    (user.HasPermission(PermissionCodes.LoanReview) || user.HasPermission(PermissionCodes.LoanApprove));
                phEmiPaymentsNav.Visible = user.HasPermission(PermissionCodes.LoanEmiPay);

                // Complaints follow Customer -> CSE -> assigned BM. Teller does not get this queue.
                phEmployeeComplaintsNav.Visible = (isCse || isBm);
                phEmployeeReportsNav.Visible = isBm &&
                    user.HasPermission(PermissionCodes.ReportBranch);
            }

            bool isExecutive = user.HasPermission(PermissionCodes.DashCeo) ||
                user.HasPermission(PermissionCodes.DashCfo) ||
                user.HasPermission("DASH.COO") ||
                user.HasPermission(PermissionCodes.ReportBankWide) ||
                user.HasAnyRole("CEO", "CFO", "COO", "BOARD", "CHAIRMAN", "CRO");
            phExecutiveNav.Visible = isExecutive;
            bool canViewReports = user.HasPermission(PermissionCodes.ReportBranch) ||
                user.HasPermission(PermissionCodes.ReportBankWide) ||
                user.HasPermission(PermissionCodes.ReportAudit);
            phExecutiveReportsNav.Visible = isExecutive && canViewReports;

            bool adminOverride = user.HasAnyRole("APP_ADMIN", "SYS_ADMIN");
            lnkAdminUsers.Visible = adminOverride || user.HasPermission(PermissionCodes.AdminUsers);
            lnkAdminRoles.Visible = adminOverride || user.HasPermission(PermissionCodes.AdminRoles);
            lnkAdminCustomers.Visible = adminOverride || user.HasPermission("CUST.VIEW_ALL");
            lnkAdminDepartments.Visible = adminOverride || user.HasPermission(PermissionCodes.AdminDepartments);
            lnkAdminBranches.Visible = adminOverride || user.HasPermission(PermissionCodes.AdminBranches);
            lnkAdminSettings.Visible = adminOverride || user.HasPermission(PermissionCodes.AdminSettings);
            lnkAdminAudit.Visible = adminOverride || user.HasPermission(PermissionCodes.AdminAuditView);
            phAdminReportsNav.Visible = canViewReports;
            bool isAdmin = adminOverride || lnkAdminUsers.Visible || lnkAdminRoles.Visible ||
                lnkAdminCustomers.Visible || lnkAdminDepartments.Visible || lnkAdminBranches.Visible ||
                lnkAdminSettings.Visible || lnkAdminAudit.Visible;
            phAdminNav.Visible = isAdmin;
        }

        public void SetPageTitle(string title)
        {
            litPageTitle.Text = title;
            litTopTitle.Text = title;
        }
    }
}
