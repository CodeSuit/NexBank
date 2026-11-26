using System;
using System.Data;
using NexBank.BLL.Services;
using NexBank.Common.Constants;
using NexBank.Common.Exceptions;
using NexBank.Common.Helpers;

namespace NexBank.Web.Reports
{
    public partial class Default : BasePage
    {
        private readonly ReportService _reportService = new ReportService();

        // Soft permission – individual reports check inside service
        protected override string[] RequiredAnyPermissions
        {
            get
            {
                return new[]
                {
                    PermissionCodes.ReportBranch,
                    PermissionCodes.ReportBankWide,
                    PermissionCodes.ReportAudit,
                    PermissionCodes.DashCeo,
                    PermissionCodes.DashBranch,
                    PermissionCodes.ApprView,
                    PermissionCodes.LoanViewPortfolio,
                    PermissionCodes.AdminAuditView
                };
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Reports");

                txtFrom.Text = DateTime.Today.AddMonths(-1).ToString("yyyy-MM-dd");
                txtTo.Text = DateTime.Today.ToString("yyyy-MM-dd");
            }
        }

        private DateTime? FromDate()
        {
            DateTime d;
            if (DateTime.TryParse(txtFrom.Text, out d)) return d;
            return null;
        }

        private DateTime? ToDate()
        {
            DateTime d;
            if (DateTime.TryParse(txtTo.Text, out d)) return d;
            return null;
        }

        private void ShowGrid(DataTable dt, string title)
        {
            litReportTitle.Text = Encode(title);
            gvReport.DataSource = dt;
            gvReport.DataBind();
            ViewState["LastReport"] = title;
            Session["NexBank_LastReportData"] = dt;
            Session["NexBank_LastReportTitle"] = title;
        }

        private DataTable GetCachedOrNull()
        {
            return Session["NexBank_LastReportData"] as DataTable;
        }

        private void ExportExcel(DataTable dt, string name)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                ShowMsg("No data to export.", false);
                return;
            }
            var bytes = ReportExportHelper.ToExcelXml(dt, name);
            string fileName = "NexBank_" + name.Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xls";
            ReportExportHelper.WriteDownload(Response, bytes, fileName, "application/vnd.ms-excel");
        }

        private void ExportPdfHtml(DataTable dt, string title)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                ShowMsg("No data to export.", false);
                return;
            }
            string html = ReportExportHelper.ToHtmlReport(dt, title, "NexBank Report");
            // Open print-friendly page in same response
            Response.Clear();
            Response.ContentType = "text/html; charset=utf-8";
            Response.Write(html);
            Response.End();
        }

        private void SafeRun(Action action)
        {
            try { action(); }
            catch (AuthorizationException ex) { ShowMsg(ex.Message, false); }
            catch (Exception ex) { ShowMsg("Report error: " + ex.Message, false); }
        }

        // ---- Branch ----
        protected void btnBranchView_Click(object sender, EventArgs e)
        {
            SafeRun(() => ShowGrid(_reportService.BranchPerformance(CurrentUser), "Branch Performance"));
        }
        protected void btnBranchExcel_Click(object sender, EventArgs e)
        {
            SafeRun(() =>
            {
                var dt = _reportService.BranchPerformance(CurrentUser);
                ShowGrid(dt, "Branch Performance");
                ExportExcel(dt, "BranchPerformance");
            });
        }
        protected void btnBranchPdf_Click(object sender, EventArgs e)
        {
            SafeRun(() => ExportPdfHtml(_reportService.BranchPerformance(CurrentUser), "Branch Performance"));
        }

        // ---- Accounts ----
        protected void btnAcctView_Click(object sender, EventArgs e)
        {
            SafeRun(() => ShowGrid(_reportService.AccountSummary(CurrentUser, 1, null), "Account Summary"));
        }
        protected void btnAcctExcel_Click(object sender, EventArgs e)
        {
            SafeRun(() =>
            {
                var dt = _reportService.AccountSummary(CurrentUser, 1, null);
                ShowGrid(dt, "Account Summary");
                ExportExcel(dt, "AccountSummary");
            });
        }
        protected void btnAcctPdf_Click(object sender, EventArgs e)
        {
            SafeRun(() => ExportPdfHtml(_reportService.AccountSummary(CurrentUser, 1, null), "Account Summary"));
        }

        // ---- Transactions ----
        protected void btnTxnView_Click(object sender, EventArgs e)
        {
            SafeRun(() => ShowGrid(_reportService.Transactions(CurrentUser, null, FromDate(), ToDate(), 1), "Transactions"));
        }
        protected void btnTxnExcel_Click(object sender, EventArgs e)
        {
            SafeRun(() =>
            {
                var dt = _reportService.Transactions(CurrentUser, null, FromDate(), ToDate(), 1);
                ShowGrid(dt, "Transactions");
                ExportExcel(dt, "Transactions");
            });
        }
        protected void btnTxnPdf_Click(object sender, EventArgs e)
        {
            SafeRun(() => ExportPdfHtml(_reportService.Transactions(CurrentUser, null, FromDate(), ToDate(), 1), "Transactions"));
        }

        // ---- Loans ----
        protected void btnLoanView_Click(object sender, EventArgs e)
        {
            SafeRun(() => ShowGrid(_reportService.LoanPortfolio(CurrentUser), "Loan Portfolio"));
        }
        protected void btnLoanExcel_Click(object sender, EventArgs e)
        {
            SafeRun(() =>
            {
                var dt = _reportService.LoanPortfolio(CurrentUser);
                ShowGrid(dt, "Loan Portfolio");
                ExportExcel(dt, "LoanPortfolio");
            });
        }
        protected void btnLoanPdf_Click(object sender, EventArgs e)
        {
            SafeRun(() => ExportPdfHtml(_reportService.LoanPortfolio(CurrentUser), "Loan Portfolio"));
        }

        // ---- Approvals ----
        protected void btnApprView_Click(object sender, EventArgs e)
        {
            SafeRun(() => ShowGrid(_reportService.PendingApprovals(CurrentUser, 1), "Pending Approvals"));
        }
        protected void btnApprExcel_Click(object sender, EventArgs e)
        {
            SafeRun(() =>
            {
                var dt = _reportService.PendingApprovals(CurrentUser, 1);
                ShowGrid(dt, "Pending Approvals");
                ExportExcel(dt, "PendingApprovals");
            });
        }
        protected void btnApprPdf_Click(object sender, EventArgs e)
        {
            SafeRun(() => ExportPdfHtml(_reportService.PendingApprovals(CurrentUser, 1), "Pending Approvals"));
        }

        // ---- Audit ----
        protected void btnAuditView_Click(object sender, EventArgs e)
        {
            SafeRun(() => ShowGrid(_reportService.AuditEvents(CurrentUser, FromDate(), ToDate()), "Audit Events"));
        }
        protected void btnLoginView_Click(object sender, EventArgs e)
        {
            SafeRun(() => ShowGrid(_reportService.LoginHistory(CurrentUser, FromDate(), ToDate()), "Login History"));
        }
        protected void btnAuditExcel_Click(object sender, EventArgs e)
        {
            SafeRun(() =>
            {
                var dt = _reportService.AuditEvents(CurrentUser, FromDate(), ToDate());
                ShowGrid(dt, "Audit Events");
                ExportExcel(dt, "AuditEvents");
            });
        }

        private void ShowMsg(string message, bool success)
        {
            litMessage.Text = Encode(message);
            pnlMessage.CssClass = success ? "alert alert-success" : "alert alert-danger";
            pnlMessage.Visible = true;
        }
    }
}
