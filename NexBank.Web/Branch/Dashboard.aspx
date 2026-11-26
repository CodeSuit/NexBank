<%@ Page Title="Branch Dashboard" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="NexBank.Web.Branch.Dashboard" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="container-fluid px-0"><div class="mb-4"><p class="text-uppercase small fw-semibold text-primary mb-2">Branch workspace</p><h1 class="h3 fw-bold">Branch overview</h1><asp:Literal ID="litBranchName" runat="server" /></div>
<asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-warning"><asp:Literal ID="litMessage" runat="server" /></asp:Panel>
<div class="row g-3 mb-4">
<div class="col-md-3"><div class="card p-3"><div class="text-secondary small">Customers</div><div class="h3"><asp:Literal ID="litCustomers" runat="server" /></div></div></div>
<div class="col-md-3"><div class="card p-3"><div class="text-secondary small">Active accounts</div><div class="h3"><asp:Literal ID="litAccounts" runat="server" /></div></div></div>
<div class="col-md-3"><div class="card p-3"><div class="text-secondary small">Pending approvals</div><div class="h3"><asp:Literal ID="litPending" runat="server" /></div></div></div>
<div class="col-md-3"><div class="card p-3"><div class="text-secondary small">Deposit balance (INR)</div><div class="h3"><asp:Literal ID="litDeposits" runat="server" /></div></div></div>
</div>
<div class="d-flex flex-wrap gap-2"><a class="btn btn-outline-primary" href="../Employee/Customers.aspx">Customers</a><a class="btn btn-outline-primary" href="../Employee/Complaints.aspx">Complaints</a><a class="btn btn-outline-primary" href="../Employee/Transactions.aspx">Transactions</a><a class="btn btn-outline-primary" href="../Employee/ApprovalQueue.aspx">Approvals</a></div>
</div>
</asp:Content>