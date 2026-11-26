<%@ Page Title="Customers" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="Customers.aspx.cs" Inherits="NexBank.Web.Employee.Customers" %>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
<div class="d-flex flex-wrap justify-content-between align-items-end gap-3 mb-4"><div><p class="text-uppercase small fw-semibold text-primary mb-2">Branch operations</p><h1 class="h3 fw-bold mb-1">Customer directory</h1><p class="text-secondary mb-0">Search customer records available to your role.</p></div><a href="<%= ResolveUrl("~/Employee/AccountOpening.aspx") %>" class="btn btn-nex">Open an account</a></div>
<asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger"><asp:Literal ID="litError" runat="server" /></asp:Panel>
<div class="card table-card"><div class="row g-2 mb-3"><div class="col-md-6"><asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" MaxLength="100" placeholder="Search name, customer code, email or mobile" /></div><div class="col-md-3"><asp:DropDownList ID="ddlKyc" runat="server" CssClass="form-select"><asp:ListItem Value="">All KYC statuses</asp:ListItem><asp:ListItem Value="0">Pending</asp:ListItem><asp:ListItem Value="1">In progress</asp:ListItem><asp:ListItem Value="2">Verified</asp:ListItem><asp:ListItem Value="3">Rejected</asp:ListItem><asp:ListItem Value="4">Expired</asp:ListItem></asp:DropDownList></div><div class="col-md-3"><asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary w-100" OnClick="btnSearch_Click" /></div></div>
<div class="table-responsive">
    <asp:GridView ID="gvCustomers" runat="server" CssClass="table table-bordered border-primary align-middle" AutoGenerateColumns="false" DataKeyNames="CustomerId" EmptyDataText="No customers found." GridLines="None" AllowPaging="true" PageSize="25" OnPageIndexChanging="gvCustomers_PageIndexChanging" OnRowCommand="gvCustomers_RowCommand"><Columns>
<asp:BoundField DataField="CustomerCode" HeaderText="Reference" />
<asp:BoundField DataField="CustomerName" HeaderText="Customer" />
<asp:BoundField DataField="Email" HeaderText="Email" />
<asp:BoundField DataField="Mobile" HeaderText="Mobile" />
<asp:BoundField DataField="BranchName" HeaderText="Branch" />
<asp:BoundField DataField="KYCStatusName" HeaderText="KYC" />
<asp:BoundField DataField="CreatedAt" HeaderText="Created" DataFormatString="{0:dd-MMM-yyyy}" />
<asp:TemplateField HeaderText="Action"><ItemTemplate><asp:LinkButton ID="btnDeactivateCustomer" runat="server" CommandName="DeactivateCustomer" CausesValidation="false" CssClass="btn btn-sm btn-outline-danger" Text="Deactivate customer" OnClientClick="return confirm('Deactivate this customer login and record? All linked accounts must be closed with zero balance.');" /></ItemTemplate></asp:TemplateField>
</Columns></asp:GridView></div></div>
</asp:Content>
