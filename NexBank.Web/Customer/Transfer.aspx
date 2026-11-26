<%@ Page Title="Fund Transfer" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="Transfer.aspx.cs" Inherits="NexBank.Web.Customer.Transfer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="mb-4">Internal Fund Transfer</h4>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert" role="alert">
        <asp:Literal ID="litMessage" runat="server" />
    </asp:Panel>

    <div class="row">
        <div class="col-md-6">
            <div class="card table-card">
                <div class="mb-3">
                    <label class="form-label">From Account</label>
                    <asp:DropDownList ID="ddlFromAccount" runat="server" CssClass="form-select" />
                </div>
                <div class="mb-3">
                    <label class="form-label">To Account Number</label>
                    <asp:TextBox ID="txtToAccount" runat="server" CssClass="form-control" MaxLength="20" placeholder="Enter destination account number" />
                    <asp:RequiredFieldValidator ID="rfvTo" runat="server" ControlToValidate="txtToAccount"
                        ErrorMessage="Destination account is required." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="mb-3">
                    <label class="form-label">Amount (INR)</label>
                    <asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" TextMode="Number" step="0.01" min="0.01" />
                    <asp:RequiredFieldValidator ID="rfvAmt" runat="server" ControlToValidate="txtAmount"
                        ErrorMessage="Amount is required." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="mb-3">
                    <label class="form-label">Narration</label>
                    <asp:TextBox ID="txtNarration" runat="server" CssClass="form-control" MaxLength="300" Text="Fund transfer" />
                </div>
                <asp:HiddenField ID="hfIdempotencyKey" runat="server" />
                <asp:Button ID="btnTransfer" runat="server" Text="Submit Transfer" CssClass="btn btn-primary"
                    OnClick="btnTransfer_Click"
                    OnClientClick="return confirm('Review and confirm this transfer?');" />
            </div>
        </div>
        <div class="col-md-6">
            <div class="alert alert-info small">
                <strong>Before you submit</strong><br />
                • Review the destination and amount carefully.<br />
                • Transfers above the approval threshold require additional authorisation.<br />
                • You will receive a reference after the request is recorded.
            </div>
        </div>
    </div>
</asp:Content>
