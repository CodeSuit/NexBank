<%@ Page Title="Statements" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="Statements.aspx.cs" Inherits="NexBank.Web.Customer.Statements" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<h4 class="mb-3 fw-bold text-nex">Account Statement</h4>
<div class="card table-card mb-3">
  <div class="row g-2 align-items-end">
    <div class="col-md-3"><label class="form-label">From</label><asp:TextBox ID="txtFrom" runat="server" CssClass="form-control" TextMode="Date" /></div>
    <div class="col-md-3"><label class="form-label">To</label><asp:TextBox ID="txtTo" runat="server" CssClass="form-control" TextMode="Date" /></div>
    <div class="col-md-3"><asp:Button ID="btnGo" runat="server" Text="Generate" CssClass="btn btn-nex" OnClick="btnGo_Click" />
      <asp:Button ID="btnExcel" runat="server" Text="Excel" CssClass="btn btn-success" OnClick="btnExcel_Click" /></div>
  </div>
</div>
<div class="card table-card">
  <asp:GridView ID="gv" runat="server" CssClass="table table-sm table-hover" AutoGenerateColumns="true" EmptyDataText="No rows." GridLines="None" />
</div>
</asp:Content>
