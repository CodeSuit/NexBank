<%@ Page Title="Approval Queue" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="ApprovalQueue.aspx.cs" Inherits="NexBank.Web.Employee.ApprovalQueue" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="mb-4">Pending Approvals</h4>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert" role="alert">
        <asp:Literal ID="litMessage" runat="server" />
    </asp:Panel>

    <div class="card table-card">
        <asp:GridView ID="gvApprovals" runat="server" CssClass="table table-hover table-sm"
            AutoGenerateColumns="false" EmptyDataText="No pending approvals." GridLines="None"
            DataKeyNames="ApprovalRequestId" OnRowCommand="gvApprovals_RowCommand">
            <Columns>
                <asp:BoundField DataField="RequestReference" HeaderText="Reference" />
                <asp:BoundField DataField="RequestType" HeaderText="Type" />
                <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="RequestedByUsername" HeaderText="Requested By" />
                <asp:BoundField DataField="RequestedAt" HeaderText="Requested At" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
                <asp:BoundField DataField="BranchCode" HeaderText="Branch" />
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnApprove" runat="server" CommandName="Approve"
                            CommandArgument='<%# Eval("ApprovalRequestId") %>'
                            CssClass="btn btn-sm btn-success me-1"
                            OnClientClick="return confirm('Approve this request?');"
                            Text="Approve" />
                        <asp:LinkButton ID="btnReject" runat="server" CommandName="Reject"
                            CommandArgument='<%# Eval("ApprovalRequestId") %>'
                            CssClass="btn btn-sm btn-outline-danger"
                            OnClientClick="return confirm('Reject this request?');"
                            Text="Reject" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    <div class="alert alert-secondary small mt-3 mb-0">
        Maker-checker is enforced. You cannot approve your own requests.
    </div>
</asp:Content>
