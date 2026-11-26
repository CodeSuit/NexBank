<%@ Page Title="Loans" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="Loans.aspx.cs" Inherits="NexBank.Web.Customer.Loans" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="mb-4">Loans</h4>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert" role="alert">
        <asp:Literal ID="litMessage" runat="server" />
    </asp:Panel>

    <ul class="nav nav-tabs mb-3" role="tablist">
        <li class="nav-item"><a class="nav-link active" data-bs-toggle="tab" href="#tabApply">Apply</a></li>
        <li class="nav-item"><a class="nav-link" data-bs-toggle="tab" href="#tabApps">My Applications</a></li>
        <li class="nav-item"><a class="nav-link" data-bs-toggle="tab" href="#tabLoans">My Loans</a></li>
    </ul>

    <div class="tab-content">
        <!-- Apply -->
        <div class="tab-pane fade show active" id="tabApply">
            <div class="row">
                <div class="col-md-6">
                    <div class="card table-card">
                        <div class="mb-3">
                            <label class="form-label">Product</label>
                            <asp:DropDownList ID="ddlProduct" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlProduct_SelectedIndexChanged" />
                        </div>
                        <div class="mb-2 small text-muted">
                            <asp:Literal ID="litProductInfo" runat="server" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Amount (INR)</label>
                            <asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" TextMode="Number" step="1000" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Tenure (months)</label>
                            <asp:TextBox ID="txtTenure" runat="server" CssClass="form-control" TextMode="Number" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Purpose</label>
                            <asp:TextBox ID="txtPurpose" runat="server" CssClass="form-control" MaxLength="300" />
                        </div>
                        <div class="mb-3">
                            <asp:Button ID="btnCalculate" runat="server" Text="Estimate EMI" CssClass="btn btn-outline-secondary me-2" OnClick="btnCalculate_Click" CausesValidation="false" />
                            <asp:Button ID="btnApply" runat="server" Text="Submit Application" CssClass="btn btn-primary" OnClick="btnApply_Click"
                                OnClientClick="return confirm('Submit this loan application?');" />
                        </div>
                        <asp:Panel ID="pnlEmi" runat="server" Visible="false" CssClass="alert alert-info">
                            Estimated EMI: <strong>Rs:  <asp:Literal ID="litEmi" runat="server" /></strong>
                            at <asp:Literal ID="litRate" runat="server" />% p.a.
                        </asp:Panel>
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="alert alert-warning small">
                        <strong>Important</strong><br />
                        Estimates are indicative and subject to application review and final approval.
                    </div>
                </div>
            </div>
        </div>

        <!-- Applications -->
        <div class="tab-pane fade" id="tabApps">
            <div class="card table-card">
                <asp:GridView ID="gvApplications" runat="server" CssClass="table table-sm table-hover"
                    AutoGenerateColumns="false" EmptyDataText="No applications." GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="ApplicationNumber" HeaderText="Application No." />
                        <asp:BoundField DataField="ProductName" HeaderText="Product" />
                        <asp:BoundField DataField="RequestedAmount" HeaderText="Amount" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="RequestedTenureMonths" HeaderText="Tenure" />
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <%# GetAppStatusText(Convert.ToByte(Eval("ApplicationStatus"))) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="AppliedAt" HeaderText="Applied" DataFormatString="{0:dd-MMM-yyyy}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <!-- Loans -->
        <div class="tab-pane fade" id="tabLoans">
            <div class="card table-card">
                <asp:GridView ID="gvLoans" runat="server" CssClass="table table-sm table-hover"
                    AutoGenerateColumns="false" EmptyDataText="No active loans." GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="LoanNumber" HeaderText="Loan No." />
                        <asp:BoundField DataField="ProductName" HeaderText="Product" />
                        <asp:BoundField DataField="PrincipalAmount" HeaderText="Principal" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="InterestRate" HeaderText="Rate %" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="EMIAmount" HeaderText="EMI" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="OutstandingPrincipal" HeaderText="Outstanding" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="MaturityDate" HeaderText="Maturity" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <a class="btn btn-sm btn-outline-primary" href='<%# "LoanSchedule.aspx?id=" + Eval("LoanId") %>'>Schedule</a>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
