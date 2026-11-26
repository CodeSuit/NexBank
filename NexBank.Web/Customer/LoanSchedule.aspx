<%@ Page Title="Repayment Schedule" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="LoanSchedule.aspx.cs" Inherits="NexBank.Web.Customer.LoanSchedule" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between mb-4">
        <h4 class="mb-0">Repayment Schedule</h4>
        <a href="Loans.aspx" class="btn btn-sm btn-outline-secondary">Back to Loans</a>
    </div>

    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger">
        <asp:Literal ID="litError" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlDetails" runat="server" Visible="false">
        <div class="row g-3 mb-4">
            <div class="col-md-3"><div class="card stat-card p-3"><div class="stat-label">Loan No.</div><div class="stat-value" style="font-size:1.1rem;"><asp:Literal ID="litLoanNo" runat="server" /></div></div></div>
            <div class="col-md-3"><div class="card stat-card p-3"><div class="stat-label">Principal</div><div class="stat-value" style="font-size:1.1rem;">Rs:  <asp:Literal ID="litPrincipal" runat="server" /></div></div></div>
            <div class="col-md-3"><div class="card stat-card p-3"><div class="stat-label">EMI</div><div class="stat-value" style="font-size:1.1rem;">Rs:  <asp:Literal ID="litEmi" runat="server" /></div></div></div>
            <div class="col-md-3"><div class="card stat-card p-3"><div class="stat-label">Rate</div><div class="stat-value" style="font-size:1.1rem;"><asp:Literal ID="litRate" runat="server" />%</div></div></div>
        </div>

        <div class="card table-card">
            <asp:GridView ID="gvSchedule" runat="server" CssClass="table table-sm table-hover"
                AutoGenerateColumns="false" EmptyDataText="No schedule." GridLines="None" Width="100%">
                <Columns>
                    <asp:BoundField DataField="InstallmentNumber" HeaderText="#" />
                    <asp:BoundField DataField="DueDate" HeaderText="Due Date" DataFormatString="{0:dd-MMM-yyyy}" />
                    <asp:BoundField DataField="PrincipalComponent" HeaderText="Principal" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                    <asp:BoundField DataField="InterestComponent" HeaderText="Interest" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                    <asp:BoundField DataField="TotalDue" HeaderText="EMI" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                    <asp:BoundField DataField="TransactionReference" HeaderText="Payment reference" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <%# Convert.ToByte(Eval("Status")) == 1 ? "Paid" : Convert.ToByte(Eval("Status")) == 2 ? "Overdue" : Convert.ToByte(Eval("Status")) == 3 ? "Partial" : "Pending" %>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
        <asp:Panel ID="pnlPay" runat="server" CssClass="card p-3 mt-3">
            <h6 class="mb-3">Pay next pending instalment</h6>
            <asp:Label ID="lblPaymentAccount" runat="server" AssociatedControlID="ddlPaymentAccount"
                CssClass="form-label" Text="Debit from your active account" />
            <asp:DropDownList ID="ddlPaymentAccount" runat="server" CssClass="form-select mb-3" />
            <asp:RequiredFieldValidator ID="rfvPaymentAccount" runat="server" ControlToValidate="ddlPaymentAccount"
                InitialValue="" ValidationGroup="PayEmi" CssClass="text-danger small d-block mb-2"
                ErrorMessage="Select an account to pay from." />
            <asp:Button ID="btnPayEmi" runat="server" Text="Pay Next EMI" CssClass="btn btn-primary"
                ValidationGroup="PayEmi" OnClick="btnPayEmi_Click"
                OnClientClick="return confirm('Confirm payment of this instalment?');" />
            <asp:Literal ID="litPayMsg" runat="server" />
        </asp:Panel>
        <div class="alert alert-secondary small mt-3">Your repayment schedule and payment status are shown below.</div>
    </asp:Panel>
</asp:Content>
