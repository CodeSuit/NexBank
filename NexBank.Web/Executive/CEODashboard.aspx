<%@ Page Title="CEO Dashboard" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="CEODashboard.aspx.cs" Inherits="NexBank.Web.Executive.CEODashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4">
        <div>
            <h4 class="mb-0 fw-bold text-nex">CEO Dashboard</h4>
            <span class="text-muted small">Bank-wide overview</span>
        </div>
        <div class="d-flex gap-2 align-items-center">
            <a href="../Reports/Default.aspx" class="btn btn-sm btn-nex-outline"><i class="bi bi-file-earmark-bar-graph"></i> Reports</a>
            <span class="badge bg-dark px-3 py-2">Executive</span>
        </div>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon blue"><i class="bi bi-people-fill"></i></div>
                <div class="stat-label">Total Customers</div>
                <div class="stat-value"><asp:Literal ID="litCustomers" runat="server" Text="-" /></div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon green"><i class="bi bi-wallet2"></i></div>
                <div class="stat-label">Active Accounts</div>
                <div class="stat-value"><asp:Literal ID="litAccounts" runat="server" Text="-" /></div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon purple"><i class="bi bi-currency-rupee"></i></div>
                <div class="stat-label">Total Deposits</div>
                <div class="stat-value" style="font-size:1.35rem;">Rs:  <asp:Literal ID="litDeposits" runat="server" Text="0" /></div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon orange"><i class="bi bi-hourglass-split"></i></div>
                <div class="stat-label">Pending Approvals</div>
                <div class="stat-value"><asp:Literal ID="litApprovals" runat="server" Text="-" /></div>
            </div>
        </div>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon green"><i class="bi bi-cash-stack"></i></div>
                <div class="stat-label">Active Loans</div>
                <div class="stat-value"><asp:Literal ID="litLoans" runat="server" Text="-" /></div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon red"><i class="bi bi-graph-up"></i></div>
                <div class="stat-label">Loan Outstanding</div>
                <div class="stat-value" style="font-size:1.35rem;">Rs:  <asp:Literal ID="litLoanOS" runat="server" Text="0" /></div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon blue"><i class="bi bi-building"></i></div>
                <div class="stat-label">Branches</div>
                <div class="stat-value"><asp:Literal ID="litBranches" runat="server" Text="-" /></div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon purple"><i class="bi bi-person-badge"></i></div>
                <div class="stat-label">Employees</div>
                <div class="stat-value"><asp:Literal ID="litEmployees" runat="server" Text="-" /></div>
            </div>
        </div>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-lg-8">
            <div class="card table-card">
                <div class="d-flex justify-content-between align-items-center mb-3">
                    <h5 class="mb-0 fw-semibold">Branch Performance</h5>
                    <a href="../Reports/Default.aspx" class="btn btn-sm btn-outline-secondary">Export</a>
                </div>
                <div class="table-responsive">
                    <asp:GridView ID="gvBranches" runat="server" CssClass="table table-sm table-hover align-middle"
                        AutoGenerateColumns="false" EmptyDataText="No branch data." GridLines="None">
                        <Columns>
                            <asp:BoundField DataField="BranchCode" HeaderText="Code" />
                            <asp:BoundField DataField="BranchName" HeaderText="Branch" />
                            <asp:BoundField DataField="RegionName" HeaderText="Region" />
                            <asp:BoundField DataField="TotalCustomers" HeaderText="Customers" />
                            <asp:BoundField DataField="TotalAccounts" HeaderText="Accounts" />
                            <asp:BoundField DataField="TotalDeposits" HeaderText="Deposits (INR)" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" ItemStyle-CssClass="fw-semibold" />
                            <asp:BoundField DataField="TotalEmployees" HeaderText="Staff" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
        <div class="col-lg-4">
            <div class="card table-card mb-3">
                <h5 class="mb-3 fw-semibold">Quick Links</h5>
                <div class="d-grid gap-2">
                    <a href="../Reports/Default.aspx" class="btn btn-outline-primary btn-sm text-start"><i class="bi bi-file-earmark-bar-graph me-2"></i>All Reports</a>
                    <a href="../Employee/ApprovalQueue.aspx" class="btn btn-outline-warning btn-sm text-start"><i class="bi bi-check2-square me-2"></i>Approval Queue</a>
                    <a href="../Employee/LoanReview.aspx" class="btn btn-outline-secondary btn-sm text-start"><i class="bi bi-cash-stack me-2"></i>Loan Review</a>
                </div>
            </div>
            <div class="card table-card">
                <h5 class="mb-3 fw-semibold">Recent Audit</h5>
                <asp:GridView ID="gvAudit" runat="server" CssClass="table table-sm align-middle"
                    AutoGenerateColumns="false" EmptyDataText="No recent events." GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="CreatedAt" HeaderText="When" DataFormatString="{0:dd-MMM HH:mm}" />
                        <asp:BoundField DataField="Action" HeaderText="Action" />
                        <asp:BoundField DataField="Username" HeaderText="User" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <div class="alert alert-secondary small mb-0 border-0 shadow-sm">
        <i class="bi bi-info-circle me-1"></i>
        Read-only executive view. Operational transaction rights are assigned separately according to role.
    </div>
</asp:Content>
