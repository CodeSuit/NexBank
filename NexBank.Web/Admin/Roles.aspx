<%@ Page Title="Roles" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="Roles.aspx.cs" Inherits="NexBank.Web.Admin.Roles" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<h4 class="mb-3 fw-bold text-nex">Roles &amp; Permissions</h4>
<asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>
<div class="card p-3 mb-3">
 <div class="row g-2 align-items-end"><div class="col-md-6"><label class="form-label" for="ddlRoles">Select role</label><asp:DropDownList ID="ddlRoles" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlRoles_SelectedIndexChanged" /></div><div class="col-md-6"><asp:Button ID="btnSave" runat="server" Text="Save permission assignments" CssClass="btn btn-primary" OnClick="btnSave_Click" /></div></div>
 <p class="small text-muted mt-2 mb-2">System roles are read-only. Changes to custom roles are applied as one database transaction and recorded in the audit log.</p>
 <asp:CheckBoxList ID="cblPermissions" runat="server" RepeatLayout="Flow" RepeatDirection="Vertical" CssClass="d-block" />
</div>
<div class="card table-responsive"><h6>Current role permission assignments</h6>
    <asp:GridView ID="gv" runat="server" CssClass="table table-bordered border-primary table-responsive" AutoGenerateColumns="true" GridLines="None" EmptyDataText="No data." /></div>
</asp:Content>