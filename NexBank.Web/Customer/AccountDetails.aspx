<%@ Page Title="Account Details" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="AccountDetails.aspx.cs" Inherits="NexBank.Web.Customer.AccountDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between mb-4">
        <h4 class="mb-0">Account Details</h4>
        <a href="Accounts.aspx" class="btn btn-sm btn-outline-secondary">Back to Accounts</a>
    </div>

    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger">
        <asp:Literal ID="litError" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlDetails" runat="server" Visible="false">
        <div class="row g-3 mb-4">
            <div class="col-md-3">
                <div class="card stat-card p-3">
                    <div class="stat-label">Account Number</div>
                    <div class="stat-value" style="font-size:1.1rem;"><asp:Literal ID="litAccountNo" runat="server" /></div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card stat-card p-3">
                    <div class="stat-label">Current Balance</div>
                    <div class="stat-value">Rs: <asp:Literal ID="litBalance" runat="server" /></div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card stat-card p-3">
                    <div class="stat-label">Type / Status</div>
                    <div class="stat-value" style="font-size:1.1rem;">
                        <asp:Literal ID="litTypeStatus" runat="server" />
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card stat-card p-3">
                    <div class="stat-label">Branch</div>
                    <div class="stat-value" style="font-size:1.1rem;"><asp:Literal ID="litBranch" runat="server" /></div>
                </div>
            </div>
        </div>

        <div class="row g-3 mb-4">
            <div class="col-md-3">
                <div class="card stat-card p-3">
                    <div class="stat-label">IFSC Code</div>
                    <div class="stat-value" style="font-size:1.1rem;"><asp:Literal ID="litIFSC" runat="server" /></div>
                </div>
            </div>
            <div class="col-md-6">
                <div class="card stat-card p-3">
                    <div class="stat-label">Branch Address</div>
                    <div class="stat-value" style="font-size:1rem;"><asp:Literal ID="litBranchAddress" runat="server" /></div>
                </div>
            </div>
            <div class="col-md-3 d-flex align-items-center">
                <asp:HyperLink ID="lnkPassbook" runat="server" CssClass="btn btn-outline-primary" Text="Print Passbook" />
            </div>
        </div>

        <div class="card table-card">
            <h5 class="mb-3">Recent Transactions</h5>
            <asp:GridView ID="gvLedger" runat="server" CssClass="table table-sm table-hover"
                AutoGenerateColumns="false" EmptyDataText="No transactions." GridLines="None">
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
    </asp:Panel>
</asp:Content>
