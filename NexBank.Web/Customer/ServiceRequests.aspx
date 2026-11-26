<%@ Page Title="Service Requests" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="ServiceRequests.aspx.cs" Inherits="NexBank.Web.Customer.ServiceRequests" %>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
<div class="container-fluid px-0">
 <div class="d-flex flex-wrap justify-content-between align-items-end gap-3 mb-4">
  <div><p class="text-uppercase small fw-semibold text-primary mb-2">Customer support</p><h1 class="h3 fw-bold mb-1">Service requests</h1><p class="text-secondary mb-0">Request account and banking services and track their progress.</p></div>
  <a href="Dashboard.aspx" class="btn btn-outline-primary">Customer dashboard</a>
 </div>
 <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert" role="alert"><asp:Literal ID="litMessage" runat="server" /></asp:Panel>
 <div class="card border-0 shadow-sm mb-4"><div class="card-body p-4">
  <h2 class="h5 fw-semibold mb-3">Create a service request</h2>
  <div class="row g-3">
   <div class="col-md-4"><label class="form-label" for="ddlRequestType">Service type</label><asp:DropDownList ID="ddlRequestType" runat="server" CssClass="form-select"><asp:ListItem Value="ACCOUNT_STATEMENT">Account statement</asp:ListItem><asp:ListItem Value="CHEQUE_BOOK">Cheque book</asp:ListItem><asp:ListItem Value="DEBIT_CARD">Debit card</asp:ListItem><asp:ListItem Value="CONTACT_UPDATE">Update contact details</asp:ListItem><asp:ListItem Value="KYC_UPDATE">KYC update</asp:ListItem><asp:ListItem Value="ACCOUNT_CLOSURE">Account closure enquiry</asp:ListItem><asp:ListItem Value="OTHER">Other</asp:ListItem></asp:DropDownList></div>
   <div class="col-md-8"><label class="form-label" for="txtSubject">Subject</label><asp:TextBox ID="txtSubject" runat="server" CssClass="form-control" MaxLength="200" /></div>
   <div class="col-12"><label class="form-label" for="txtDescription">Details</label><asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" MaxLength="2000" /></div>
   <div class="col-12"><asp:Button ID="btnSubmit" runat="server" Text="Submit request" CssClass="btn btn-primary" OnClick="btnSubmit_Click" /></div>
  </div>
 </div></div>
 <div class="card border-0 shadow-sm"><div class="card-body p-4"><div class="d-flex justify-content-between align-items-center mb-3"><h2 class="h5 mb-0">My service requests</h2><span class="text-secondary small">Newest first</span></div>
  <div class="table-responsive"><asp:GridView ID="gvRequests" runat="server" AutoGenerateColumns="False" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="You have not submitted any service requests." OnRowCommand="gvRequests_RowCommand">
   <Columns>
    <asp:BoundField DataField="RequestNumber" HeaderText="Reference" />
    <asp:BoundField DataField="RequestType" HeaderText="Service" />
    <asp:BoundField DataField="Subject" HeaderText="Subject" />
    <asp:BoundField DataField="StatusText" HeaderText="Status" />
    <asp:BoundField DataField="CreatedAt" HeaderText="Submitted" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
    <asp:TemplateField HeaderText="Action"><ItemTemplate><asp:LinkButton ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-outline-danger" CommandName="CancelRequest" CommandArgument='<%# Eval("ServiceRequestId") %>' CausesValidation="false" Visible='<%# Convert.ToInt32(Eval("Status")) == 0 %>' OnClientClick="return confirm('Cancel this service request?');" /></ItemTemplate></asp:TemplateField>
   </Columns>
  </asp:GridView></div>
 </div></div>
</div>
</asp:Content>
