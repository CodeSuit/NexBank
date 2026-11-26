
<%@ Page Title="Employee Dashboard" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs"
    Inherits="NexBank.Web.Employee.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .dashboard-section {
            background: #fff;
            border: 1px solid #e2e8f0;
            border-radius: 15px;
            padding: 24px;
            margin-bottom: 22px;
            box-shadow: 0 3px 12px rgba(0,0,0,.035);
        }

        .stat-card {
            border: 1px solid #e5eaf1;
            border-radius: 13px;
            min-height: 115px;
            background: #fff;
        }

        .stat-label {
            color: #64748b;
            font-size: .85rem;
            font-weight: 600;
        }

        .stat-value {
            font-size: 1.35rem;
            font-weight: 700;
            color: #172554;
            margin-top: 8px;
        }

        .dashboard-title {
            font-weight: 700;
            color: #172554;
        }

        .table-responsive {
            width: 100%;
            overflow-x: auto;
            -webkit-overflow-scrolling: touch;
        }

        .account-table {
            min-width: 850px;
            margin-bottom: 0;
            vertical-align: middle;
        }

        .account-table th {
            background: #d7e6fb;
            color: #172554;
            white-space: nowrap;
            padding: 13px 12px;
        }

        .account-table td {
            padding: 12px;
        }

        .account-number {
            font-weight: 600;
            white-space: nowrap;
        }

        .badge-status-active {
            background: #198754;
            color: #fff;
        }

        .badge-status-pending {
            background: #ffc107;
            color: #212529;
        }

        .action-card {
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            padding: 18px;
            height: 100%;
        }

        .action-card h5 {
            color: #172554;
            font-weight: 700;
        }

        @media(max-width:767px) {
            .dashboard-section {
                padding: 15px;
            }

            .dashboard-title {
                font-size: 1.1rem;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
            <h4 class="dashboard-title mb-1">Employee Dashboard</h4>
            <small class="text-secondary">Branch operations and account overview</small>
        </div>
    </div>

    <!-- Dashboard statistics -->
    <div class="row g-3 mb-4">

        <div class="col-12 col-md-6 col-xl-3">
            <div class="card stat-card p-3">
                <div class="stat-label">Assigned Branch</div>
                <div class="stat-value">
                    <asp:Literal ID="litBranch" runat="server" Text="Unassigned" />
                </div>
            </div>
        </div>

        <div class="col-12 col-md-6 col-xl-3">
            <div class="card stat-card p-3">
                <div class="stat-label">Your Role</div>
                <div class="stat-value">
                    <asp:Literal ID="litRole" runat="server" />
                </div>
            </div>
        </div>

        <div class="col-12 col-md-6 col-xl-3">
            <div class="card stat-card p-3">
                <div class="stat-label">Quick Actions</div>
                <div class="mt-3">
                    <a href="Deposits.aspx" class="btn btn-sm btn-outline-primary">Deposit</a>
                    <a href="Withdrawals.aspx" class="btn btn-sm btn-outline-primary">Withdraw</a>
                </div>
            </div>
        </div>

        <div class="col-12 col-md-6 col-xl-3">
            <div class="card stat-card p-3">
                <div class="stat-label">Approvals</div>
                <div class="mt-3">
                    <a href="ApprovalQueue.aspx" class="btn btn-sm btn-warning">
                        View Queue
                    </a>
                </div>

                <div class="mt-2">
                    <asp:Panel ID="pnlAccountActivation" runat="server" CssClass="d-inline-block">
                        <a href="AccountActivation.aspx"
                           class="btn btn-sm btn-outline-success">Activate</a>
                    </asp:Panel>

                    <asp:Panel ID="pnlAccountDeactivation" runat="server" CssClass="d-inline-block">
                        <a href="AccountDeactivation.aspx"
                           class="btn btn-sm btn-outline-danger">Deactivate</a>
                    </asp:Panel>
                </div>
            </div>
        </div>

    </div>

    <!-- Role-specific operations -->
    <div class="row g-3 mb-4">

        <asp:Panel ID="pnlCseActions" runat="server"
            Visible="false" CssClass="col-12 col-lg-4">

            <div class="action-card">
                <h5>Customer Service Executive</h5>
                <p class="text-secondary small">
                    Customer onboarding, KYC follow-up and complaint management.
                </p>

                <a href="AccountOpening.aspx" class="btn btn-outline-primary btn-sm mb-2">
                    Open Customer Account
                </a>

                <a href="KycReview.aspx" class="btn btn-outline-primary btn-sm mb-2">
                    KYC Review Queue
                </a>

                <a href="Complaints.aspx" class="btn btn-outline-primary btn-sm">
                    Review Complaints
                </a>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlTellerActions" runat="server"
            Visible="false" CssClass="col-12 col-lg-4">

            <div class="action-card">
                <h5>Teller Operations</h5>
                <p class="text-secondary small">
                    Cash counter operations and transaction management.
                </p>

                <a href="Deposits.aspx" class="btn btn-outline-primary btn-sm mb-2">
                    Cash Deposit
                </a>

                <a href="Withdrawals.aspx" class="btn btn-outline-primary btn-sm mb-2">
                    Cash Withdrawal
                </a>

                <a href="Transactions.aspx" class="btn btn-outline-primary btn-sm">
                    Transaction History
                </a>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlBmActions" runat="server"
            Visible="false" CssClass="col-12 col-lg-4">

            <div class="action-card">
                <h5>Branch Manager</h5>
                <p class="text-secondary small">
                    Branch approvals, account lifecycle and customer escalations.
                </p>

                <a href="ApprovalQueue.aspx" class="btn btn-outline-primary btn-sm mb-2">
                    Approval Queue
                </a>

                <a href="AccountActivation.aspx" class="btn btn-outline-success btn-sm mb-2">
                    Activate Accounts
                </a>

                <a href="AccountDeactivation.aspx" class="btn btn-outline-danger btn-sm mb-2">
                    Deactivate Accounts
                </a>

                <a href="Complaints.aspx" class="btn btn-outline-primary btn-sm">
                    Resolve Complaints
                </a>
            </div>
        </asp:Panel>

    </div>

    <!-- Messages -->
    <asp:Panel ID="pnlDataMessage" runat="server"
        Visible="false" CssClass="alert alert-warning" role="status">

        <asp:Literal ID="litDataMessage" runat="server" />

    </asp:Panel>

    <!-- Recent accounts -->
    <div class="dashboard-section">

        <h5 class="dashboard-title mb-3">Recent Branch Accounts</h5>

        <div class="table-responsive">

            <asp:GridView ID="gvAccounts" runat="server"
                CssClass="table border-primary table-bordered account-table"
                AutoGenerateColumns="false"
                EmptyDataText="No accounts found."
                GridLines="None"
                AllowPaging="false">

                <Columns>

                    <asp:BoundField
                        DataField="AccountNumber"
                        HeaderText="Account No." />

                    <asp:BoundField
                        DataField="CustomerCode"
                        HeaderText="Customer Code"
                        HtmlEncode="true" />

                    <asp:BoundField
                        DataField="CustomerName"
                        HeaderText="Customer"
                        HtmlEncode="true" />

                    <asp:TemplateField HeaderText="Type">
                        <ItemTemplate>
                            <%# ((NexBank.Common.Enums.AccountType)
                                Convert.ToInt32(Eval("AccountType"))).ToString() %>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>

                            <span class='<%# Convert.ToString(Eval("AccountStatus")) == "Active"
                                ? "badge badge-status-active"
                                : (Convert.ToString(Eval("AccountStatus")) == "Pending"
                                ? "badge badge-status-pending"
                                : "badge bg-secondary") %>'>

                                <%# Eval("AccountStatus") %>

                            </span>

                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField
                        DataField="CurrentBalance"
                        HeaderText="Balance (INR)"
                        DataFormatString="{0:N2}"
                        HtmlEncode="false"
                        ItemStyle-HorizontalAlign="Right" />

                </Columns>

            </asp:GridView>

        </div>

    </div>

</asp:Content>
