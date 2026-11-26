<%@ Page Title="Branch transactions" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="Transactions.aspx.cs" Inherits="NexBank.Web.Employee.Transactions" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid px-0">
        <div class="mb-4">
            <h1 class="h3 fw-bold">Branch transactions</h1>
            <p class="text-secondary">Recent ledger entries for accounts in your assigned branch.</p>
        </div>
        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-warning">
            <asp:Literal ID="litMessage" runat="server" /></asp:Panel>
        <div class="card border-0 shadow-sm">
            <div class="card-body p-3 p-lg-4">
                <div class="table-responsive">
                    <asp:GridView ID="gvTransactions" runat="server" AutoGenerateColumns="False" CssClass="align-middle table table-bordered border-primary" GridLines="None" EmptyDataText="No ledger entries found.">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr. No.">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                                <ItemStyle CssClass="text-center" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="PostedAt" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
                            <asp:BoundField DataField="AccountNumber" HeaderText="Account" />
                            <asp:BoundField DataField="TransactionReference" HeaderText="Reference" />
                            <asp:BoundField DataField="TransactionType" HeaderText="Type" />
                            <asp:BoundField DataField="EntryType" HeaderText="Dr/Cr" />
                            <asp:BoundField DataField="Amount" HeaderText="Amount (INR)" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="BalanceAfter" HeaderText="Balance after" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Narration" HeaderText="Narration" />

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>

    </div>
</asp:Content>
