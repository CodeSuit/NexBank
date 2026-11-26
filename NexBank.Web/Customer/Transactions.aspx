<%@ Page Title="Transactions" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="Transactions.aspx.cs" Inherits="NexBank.Web.Customer.Transactions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="mb-4">Transaction History</h4>

    <div class="card table-card mb-3">
        <div class="row g-2 align-items-end">
            <div class="col-md-4">
                <label class="form-label">Account</label>
                <asp:DropDownList ID="ddlAccount" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlAccount_SelectedIndexChanged" />
            </div>
        </div>
    </div>
    <div class="table-responsive">
    <div class="card table-card">
        <asp:GridView ID="gvTxn" runat="server" CssClass="table  border-primary table-bordered  table-hover"
            AutoGenerateColumns="false" EmptyDataText="No transactions found." GridLines="None">
            <Columns>
                <asp:BoundField DataField="PostedAt" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
                <asp:BoundField DataField="TransactionReference" HeaderText="Reference" />
                <asp:BoundField DataField="TransactionType" HeaderText="Type" />
                <asp:BoundField DataField="EntryType" HeaderText="Dr/Cr" />
                <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                <asp:BoundField DataField="BalanceAfter" HeaderText="Balance" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                <asp:BoundField DataField="Narration" HeaderText="Narration" />
            </Columns>
        </asp:GridView>
    </div>
        </div>
</asp:Content>
