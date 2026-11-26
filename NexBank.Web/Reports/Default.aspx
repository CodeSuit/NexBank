<%@ Page Title="Reports" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NexBank.Web.Reports.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="mb-4">Reports &amp; Exports</h4>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert" role="alert">
        <asp:Literal ID="litMessage" runat="server" />
    </asp:Panel>

    <div class="row g-3 mb-4">
        <div class="col-md-4">
            <div class="card table-card h-100">
                <h5>Branch Performance</h5>
                <p class="small text-muted">Customers, accounts, deposits by branch.</p>
                <asp:Button ID="btnBranchView" runat="server" Text="View" CssClass="btn btn-sm btn-outline-primary me-1" OnClick="btnBranchView_Click" />
                <asp:Button ID="btnBranchExcel" runat="server" Text="Excel" CssClass="btn btn-sm btn-success me-1" OnClick="btnBranchExcel_Click" />
                <asp:Button ID="btnBranchPdf" runat="server" Text="PDF / Print" CssClass="btn btn-sm btn-secondary" OnClick="btnBranchPdf_Click" />
            </div>
        </div>
        <div class="col-md-4">
            <div class="card table-card h-100">
                <h5>Account Summary</h5>
                <p class="small text-muted">Account list with balances.</p>
                <asp:Button ID="btnAcctView" runat="server" Text="View" CssClass="btn btn-sm btn-outline-primary me-1" OnClick="btnAcctView_Click" />
                <asp:Button ID="btnAcctExcel" runat="server" Text="Excel" CssClass="btn btn-sm btn-success me-1" OnClick="btnAcctExcel_Click" />
                <asp:Button ID="btnAcctPdf" runat="server" Text="PDF / Print" CssClass="btn btn-sm btn-secondary" OnClick="btnAcctPdf_Click" />
            </div>
        </div>
        <div class="col-md-4">
            <div class="card table-card h-100">
                <h5>Transactions</h5>
                <p class="small text-muted">Ledger movements (date filter below).</p>
                <asp:Button ID="btnTxnView" runat="server" Text="View" CssClass="btn btn-sm btn-outline-primary me-1" OnClick="btnTxnView_Click" />
                <asp:Button ID="btnTxnExcel" runat="server" Text="Excel" CssClass="btn btn-sm btn-success me-1" OnClick="btnTxnExcel_Click" />
                <asp:Button ID="btnTxnPdf" runat="server" Text="PDF / Print" CssClass="btn btn-sm btn-secondary" OnClick="btnTxnPdf_Click" />
            </div>
        </div>
        <div class="col-md-4">
            <div class="card table-card h-100">
                <h5>Loan Portfolio</h5>
                <p class="small text-muted">Disbursed loans and outstanding.</p>
                <asp:Button ID="btnLoanView" runat="server" Text="View" CssClass="btn btn-sm btn-outline-primary me-1" OnClick="btnLoanView_Click" />
                <asp:Button ID="btnLoanExcel" runat="server" Text="Excel" CssClass="btn btn-sm btn-success me-1" OnClick="btnLoanExcel_Click" />
                <asp:Button ID="btnLoanPdf" runat="server" Text="PDF / Print" CssClass="btn btn-sm btn-secondary" OnClick="btnLoanPdf_Click" />
            </div>
        </div>
        <div class="col-md-4">
            <div class="card table-card h-100">
                <h5>Pending Approvals</h5>
                <p class="small text-muted">Open maker-checker requests.</p>
                <asp:Button ID="btnApprView" runat="server" Text="View" CssClass="btn btn-sm btn-outline-primary me-1" OnClick="btnApprView_Click" />
                <asp:Button ID="btnApprExcel" runat="server" Text="Excel" CssClass="btn btn-sm btn-success me-1" OnClick="btnApprExcel_Click" />
                <asp:Button ID="btnApprPdf" runat="server" Text="PDF / Print" CssClass="btn btn-sm btn-secondary" OnClick="btnApprPdf_Click" />
            </div>
        </div>
        <div class="col-md-4">
            <div class="card table-card h-100">
                <h5>Audit / Login History</h5>
                <p class="small text-muted">Security audit trail.</p>
                <asp:Button ID="btnAuditView" runat="server" Text="View Audit" CssClass="btn btn-sm btn-outline-primary me-1" OnClick="btnAuditView_Click" />
                <asp:Button ID="btnLoginView" runat="server" Text="View Logins" CssClass="btn btn-sm btn-outline-primary me-1" OnClick="btnLoginView_Click" />
                <asp:Button ID="btnAuditExcel" runat="server" Text="Excel" CssClass="btn btn-sm btn-success" OnClick="btnAuditExcel_Click" />
            </div>
        </div>
    </div>

    <div class="card table-card mb-3">
        <div class="row g-2 align-items-end">
            <div class="col-md-3">
                <label class="form-label">From Date</label>
                <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="col-md-3">
                <label class="form-label">To Date</label>
                <asp:TextBox ID="txtTo" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
        </div>
    </div>

    <div class="card table-card">
        <h5 class="mb-3"><asp:Literal ID="litReportTitle" runat="server" Text="Select a report" /></h5>
        <div class="table-responsive">
            <asp:GridView ID="gvReport" runat="server" CssClass="table table-sm table-hover table-striped"
                AutoGenerateColumns="true" EmptyDataText="No data." GridLines="None" />
        </div>
    </div>

    <div class="alert alert-secondary small mt-3 mb-0">
        <strong>Export notes:</strong> Excel uses SpreadsheetML (opens in Microsoft Excel, no extra library).
        PDF uses print-ready HTML — use browser <em>Print → Save as PDF</em>.
        Optional NuGet packages (ClosedXML, PdfSharp) are documented in README_REPORTS.md for advanced use.
    </div>
</asp:Content>
