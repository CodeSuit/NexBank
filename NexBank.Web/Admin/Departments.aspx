<%@ Page Title="Departments" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="Departments.aspx.cs" Inherits="NexBank.Web.Admin.Departments" %>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
<h1 class="h3 mb-3">Departments</h1>
<asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert"><asp:Literal ID="litMessage" runat="server" /></asp:Panel>
<div class="card p-3 mb-3"><div class="row g-2">
<div class="col-md-3"><asp:TextBox ID="txtCode" runat="server" CssClass="form-control" MaxLength="20" placeholder="Department code" /></div>
<div class="col-md-4"><asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100" placeholder="Department name" /></div>
<div class="col-md-3"><asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" MaxLength="300" placeholder="Description" /></div>
<div class="col-md-2"><asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn btn-primary w-100" OnClick="btnAdd_Click" /></div>
</div></div>
<div class="card p-3 table-responsive"><asp:GridView ID="gv" runat="server" CssClass="table table-bordered border-primary table-responsive" AutoGenerateColumns="false" DataKeyNames="DepartmentId" OnRowCommand="gv_RowCommand" EmptyDataText="No departments found.">
        <Columns>
<asp:TemplateField HeaderText="Sr. No.">
    <ItemTemplate>
        <%# Container.DataItemIndex + 1 %>
    </ItemTemplate>
    <ItemStyle CssClass="text-center" />
</asp:TemplateField>
    <asp:BoundField DataField="DepartmentCode" HeaderText="Code"/><asp:BoundField DataField="DepartmentName" HeaderText="Department"/><asp:BoundField DataField="Description" HeaderText="Description"/><asp:CheckBoxField DataField="IsActive" HeaderText="Active"/><asp:TemplateField><ItemTemplate><asp:LinkButton runat="server" CommandName="Toggle" CommandArgument='<%# Eval("DepartmentId") %>' Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>' CssClass="btn btn-sm btn-outline-secondary" /></ItemTemplate></asp:TemplateField></Columns></asp:GridView></div>
</asp:Content>