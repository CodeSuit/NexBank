<%@ Page Title="Deposits" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="Deposits.aspx.cs" Inherits="NexBank.Web.Employee.Deposits" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="mb-4">Cash Deposit</h4>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert" role="alert">
        <asp:Literal ID="litMessage" runat="server" />
    </asp:Panel>

    <div class="row">
        <div class="col-md-6">
            <div class="card table-card">
                <div class="mb-3">
                    <label class="form-label">Account Number</label>
                    <div class="input-group">
                        <asp:TextBox ID="txtAccountNumber" runat="server" CssClass="form-control" MaxLength="20" placeholder="Enter account number" />
                        <asp:Button ID="btnLookup" runat="server" Text="Lookup" CssClass="btn btn-outline-secondary"
                            OnClick="btnLookup_Click" CausesValidation="false" />
                    </div>
                    <asp:RequiredFieldValidator ID="rfvAcc" runat="server" ControlToValidate="txtAccountNumber"
                        ErrorMessage="Account number is required." CssClass="text-danger small" Display="Dynamic" />
                </div>

                <asp:Panel ID="pnlAccountInfo" runat="server" Visible="false" CssClass="alert alert-light border mb-3">
                    <div class="small text-muted mb-1">Account details</div>
                    <div><strong>Holder:</strong> <asp:Literal ID="litHolder" runat="server" /></div>
                    <div><strong>Branch:</strong> <asp:Literal ID="litBranch" runat="server" /></div>
                    <div><strong>IFSC:</strong> <asp:Literal ID="litIFSC" runat="server" /></div>
                    <div><strong>Balance:</strong> Rs:  <asp:Literal ID="litBalance" runat="server" /></div>
                    <div><strong>Status:</strong> <asp:Literal ID="litStatus" runat="server" /></div>
                </asp:Panel>

                <div class="mb-3">
                    <label class="form-label">Amount (INR)</label>
                    <asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" TextMode="Number" step="0.01" min="0.01" />
                    <asp:RequiredFieldValidator ID="rfvAmt" runat="server" ControlToValidate="txtAmount"
                        ErrorMessage="Amount is required." CssClass="text-danger small" Display="Dynamic" />
                    <asp:RangeValidator ID="rvAmt" runat="server" ControlToValidate="txtAmount"
                        Type="Double" MinimumValue="0.01" MaximumValue="999999999"
                        ErrorMessage="Enter a valid amount." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="mb-3">
                    <label class="form-label">Narration</label>
                    <asp:TextBox ID="txtNarration" runat="server" CssClass="form-control" MaxLength="300" Text="Cash deposit" />
                </div>
                <asp:Button ID="btnDeposit" runat="server" Text="Post Deposit" CssClass="btn btn-primary"
                    OnClick="btnDeposit_Click" OnClientClick="return confirm('Confirm this deposit?');" />
            </div>
        </div>
        <div class="col-md-6">
            <div class="alert alert-info small">
                Deposit entries are recorded through the account ledger.
                Use <strong>Lookup</strong> to verify account holder, branch and IFSC before posting.
            </div>
            <div class="mt-3">
                <a href="PrintPassbook.aspx" class="btn btn-outline-primary btn-sm">
                    <i class="bi bi-printer"></i> Print Passbook
                </a>
            </div>
        </div>
    </div>
</asp:Content>
