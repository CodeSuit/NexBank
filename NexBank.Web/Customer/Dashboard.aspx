<%@ Page Title="Customer Dashboard" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="NexBank.Web.Customer.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h4 class="mb-0">Welcome, <asp:Literal ID="litCustomerName" runat="server" /></h4>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-md-4">
            <div class="card stat-card p-3">
                <div class="stat-label">Total Balance</div>
                <div class="stat-value">
                    Rs:  <asp:Literal ID="litTotalBalance" runat="server" Text="0.00" />
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card stat-card p-3">
                <div class="stat-label">Active Accounts</div>
                <div class="stat-value">
                    <asp:Literal ID="litAccountCount" runat="server" Text="0" />
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card stat-card p-3">
                <div class="stat-label">Quick Actions</div>
                <div class="mt-2">
                    <a href="Transfer.aspx" class="btn btn-sm btn-primary me-1">Transfer</a>
                    <a href="Accounts.aspx" class="btn btn-sm btn-outline-primary">Accounts</a>
                </div>
            </div>
        </div>
    </div>
    <div class="table-responsive">
    <div class="card table-card mb-4">
        <h5 class="mb-3">My Accounts</h5>
        <asp:GridView ID="gvAccounts" runat="server" CssClass="table table-bordered border-primary"
            AutoGenerateColumns="false" EmptyDataText="No accounts found." GridLines="None"
            OnRowCommand="gvAccounts_RowCommand">
            <Columns>
                <asp:BoundField DataField="AccountNumber" HeaderText="Account Number" />
                <asp:TemplateField HeaderText="Type">
                    <ItemTemplate>
                        <%# ((NexBank.Common.Enums.AccountType)Eval("AccountType")).ToString() %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <span class="badge bg-success"><%# Eval("AccountStatus") %></span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="CurrentBalance" HeaderText="Balance (INR)" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                <asp:BoundField DataField="BranchName" HeaderText="Branch" />
                <asp:BoundField DataField="IFSCCode" HeaderText="IFSC" />
                <asp:TemplateField HeaderText="">
                    <ItemTemplate>
                        <a class="btn btn-sm btn-outline-secondary"
                           href='<%# "AccountDetails.aspx?id=" + Eval("AccountId") %>'>View</a>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
        </div>
</asp:Content>
