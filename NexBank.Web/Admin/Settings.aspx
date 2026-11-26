<%@ Page Title="Settings" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="NexBank.Web.Admin.Settings" %>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
<h1 class="h3 mb-3">Application Settings</h1>
<asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert"><asp:Literal ID="litMessage" runat="server"/></asp:Panel>
<div class="alert alert-info">For safety, this screen only edits non-secret UI.* and BUSINESS.* settings. Encrypted values, credentials, connection strings and authentication keys are never displayed or editable here.</div>
<div class="card p-3 mb-3"><div class="row g-2"><div class="col-md-3"><asp:TextBox ID="txtKey" runat="server" CssClass="form-control" MaxLength="100" placeholder="UI.* or BUSINESS.* key"/></div><div class="col-md-7"><asp:TextBox ID="txtValue" runat="server" CssClass="form-control" MaxLength="2000" placeholder="Setting value"/></div><div class="col-md-2"><asp:Button ID="btnSave" runat="server" Text="Save setting" CssClass="btn btn-primary w-100" OnClick="btnSave_Click"/></div></div></div>
<div class="card p-3 table-responsive"><asp:GridView ID="gv" runat="server" CssClass="table table-hover" AutoGenerateColumns="true" EmptyDataText="No safe settings configured."/></div>
</asp:Content>