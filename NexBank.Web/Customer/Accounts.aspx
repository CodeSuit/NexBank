<%@ Page Title="My Accounts" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="Accounts.aspx.cs" Inherits="NexBank.Web.Customer.Accounts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="mb-4">My Accounts</h4>
    <div class="card table-card">
        <asp:GridView ID="gvAccounts" runat="server" CssClass="table table-hover table-sm"
            AutoGenerateColumns="false" EmptyDataText="No accounts found." GridLines="None">
            <Columns>
                <asp:BoundField DataField="AccountNumber" HeaderText="Account Number" />
                <asp:TemplateField HeaderText="Type">
                    <ItemTemplate><%# ((NexBank.Common.Enums.AccountType)Eval("AccountType")).ToString() %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate><span class='<%# Convert.ToString(Eval("AccountStatus")) == "Active" ? "badge bg-success" : (Convert.ToString(Eval("AccountStatus")) == "Pending" ? "badge bg-warning text-dark" : "badge bg-secondary") %>'><%# Eval("AccountStatus") %></span></ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="CurrentBalance" HeaderText="Balance (INR)" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                <asp:BoundField DataField="AvailableBalance" HeaderText="Available" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                <asp:BoundField DataField="BranchName" HeaderText="Branch" />
                <asp:BoundField DataField="IFSCCode" HeaderText="IFSC" />
                <asp:TemplateField>
                    <ItemTemplate>
                        <a class="btn btn-sm btn-outline-primary" href='<%# "AccountDetails.aspx?id=" + Eval("AccountId") %>'>Details</a>
                        <a class="btn btn-sm btn-outline-secondary" href='<%# "Passbook.aspx?id=" + Eval("AccountId") %>'>Passbook</a>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
