<%@ Page Title="Loan Review" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="LoanReview.aspx.cs" Inherits="NexBank.Web.Employee.LoanReview" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="mb-4">Loan Applications : Review &amp; Disburse</h4>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert" role="alert">
        <asp:Literal ID="litMessage" runat="server" />
    </asp:Panel>

    <div class="card table-card">
        <asp:GridView ID="gvApps" runat="server" CssClass="table table-sm table-hover"
            AutoGenerateColumns="false" EmptyDataText="No pending applications for this branch. In a demo database, run Database/10_DemoLoanApplications.sql to add synthetic review records." GridLines="None"
            DataKeyNames="LoanApplicationId" OnRowCommand="gvApps_RowCommand">
            <Columns>
                <asp:BoundField DataField="ApplicationNumber" HeaderText="App No." />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                <asp:BoundField DataField="ProductName" HeaderText="Product" />
                <asp:BoundField DataField="RequestedAmount" HeaderText="Amount" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="RequestedTenureMonths" HeaderText="Tenure" />
                <asp:BoundField DataField="AppliedAt" HeaderText="Applied" DataFormatString="{0:dd-MMM-yyyy}" />
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnApprove" runat="server" CommandName="Approve"
                            CommandArgument='<%# Eval("LoanApplicationId") %>'
                            CssClass="btn btn-sm btn-success me-1"
                            OnClientClick="return confirm('Approve this application and disburse the approved amount?');"
                            Text="Approve &amp; Disburse" />
                        <asp:LinkButton ID="btnReject" runat="server" CommandName="Reject"
                            CommandArgument='<%# Eval("LoanApplicationId") %>'
                            CssClass="btn btn-sm btn-outline-danger"
                            OnClientClick="return confirm('Reject this application?');"
                            Text="Reject" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    <div class="alert alert-info  mt-3">
        Approved funds are credited to the customer's primary active account. The repayment schedule is calculated using the product terms.
    </div>
</asp:Content>
