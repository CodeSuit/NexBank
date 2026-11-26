<%@ Page Title="Complaints" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="Complaints.aspx.cs" Inherits="NexBank.Web.Employee.Complaints" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="container-fluid px-0">
 <div class="mb-4"><p class="text-uppercase small fw-semibold text-primary mb-2">Branch service workflow</p><h1 class="h3 fw-bold">Customer complaints</h1><p class="text-secondary">CSE reviews and forwards each complaint to the Branch Manager. The Branch Manager records the resolution.</p></div>
 <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert"><asp:Literal ID="litMessage" runat="server" /></asp:Panel>
 <div class="card border-0 shadow-sm"><div class="card-body p-3 p-lg-4">
 <div class="d-flex flex-wrap gap-2 mb-3"><asp:Button ID="btnRefresh" runat="server" Text="Refresh queue" CssClass="btn btn-outline-primary btn-sm" OnClick="btnRefresh_Click" /><asp:Label ID="lblWorkflow" runat="server" CssClass="small text-secondary align-self-center" /></div>
 <div class="table-responsive"><asp:GridView ID="gvComplaints" runat="server" AutoGenerateColumns="False" DataKeyNames="ComplaintId" CssClass="table table-hover align-middle" GridLines="None" OnRowCommand="gvComplaints_RowCommand" OnRowDataBound="gvComplaints_RowDataBound" EmptyDataText="No complaints are waiting in your queue.">
 <Columns>
 <asp:BoundField DataField="ComplaintNumber" HeaderText="Reference" /><asp:BoundField DataField="CustomerName" HeaderText="Customer" /><asp:BoundField DataField="Subject" HeaderText="Subject" /><asp:BoundField DataField="Description" HeaderText="Details" /><asp:BoundField DataField="PriorityText" HeaderText="Priority" /><asp:BoundField DataField="StatusText" HeaderText="Status" /><asp:BoundField DataField="CreatedAt" HeaderText="Raised" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
 <asp:TemplateField HeaderText="Action"><ItemTemplate>
  <asp:TextBox ID="txtResolution" runat="server" CssClass="form-control form-control-sm mb-2" TextMode="MultiLine" Rows="2" MaxLength="1000" placeholder="Resolution remarks (BM)" />
  <asp:LinkButton ID="btnForward" runat="server" CommandName="ForwardToBM" CommandArgument='<%# Eval("ComplaintId") %>' CssClass="btn btn-sm btn-outline-primary me-1" Text="Forward to BM" />
  <asp:LinkButton ID="btnResolve" runat="server" CommandName="Resolve" CommandArgument='<%# Eval("ComplaintId") %>' CssClass="btn btn-sm btn-success" Text="Resolve" OnClientClick="return confirm('Mark this complaint as resolved?');" />
 </ItemTemplate></asp:TemplateField>
 </Columns></asp:GridView></div></div></div>
</div>
</asp:Content>