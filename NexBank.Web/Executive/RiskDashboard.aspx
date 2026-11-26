<%@ Page Title="Risk" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="RiskDashboard.aspx.cs" Inherits="NexBank.Web.Executive.RiskDashboard" %>
<asp:Content ID="Head" ContentPlaceHolderID="HeadContent" runat="server">
<style>.exec-report{background:#fff;border:1px solid #e7ebf0;border-radius:14px;padding:1.25rem}.exec-report table{font-size:.9rem}.exec-report .table-responsive{max-height:68vh;overflow:auto}</style>
</asp:Content>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="container-fluid px-0">
 <div class="d-flex flex-wrap justify-content-between align-items-end gap-3 mb-4">
  <div><p class="text-uppercase small fw-semibold text-primary mb-2">NexBank executive workspace</p><h1 class="h3 fw-bold mb-1">Risk indicators</h1><p class="text-secondary mb-0">Review high-risk customers, overdue loan instalments, non-performing loans and restricted accounts.</p></div>
  <a href="<%= ResolveUrl("~/Executive/CEODashboard.aspx") %>" class="btn btn-outline-primary"><i class="bi bi-arrow-left me-2"></i>CEO dashboard</a>
 </div>
 <asp:Literal ID="litReport" runat="server" />
</div>
</asp:Content>