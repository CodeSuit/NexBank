<%@ Page Title="My Profile" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="NexBank.Web.Customer.Profile" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<h4 class="mb-3 fw-bold text-nex">My Profile</h4>
<asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>
<div class="row g-3">
  <div class="col-md-6">
    <div class="card table-card">
      <h5 class="mb-3">Details</h5>
      <dl class="row mb-0 small">
        <dt class="col-4">Customer</dt><dd class="col-8"><asp:Literal ID="litName" runat="server" /></dd>
        <dt class="col-4">Code</dt><dd class="col-8"><asp:Literal ID="litCode" runat="server" /></dd>
        <dt class="col-4">Email</dt><dd class="col-8"><asp:Literal ID="litEmail" runat="server" /></dd>
        <dt class="col-4">Mobile</dt><dd class="col-8"><asp:Literal ID="litMobile" runat="server" /></dd>
        <dt class="col-4">City</dt><dd class="col-8"><asp:Literal ID="litCity" runat="server" /></dd>
        <dt class="col-4">KYC</dt><dd class="col-8"><asp:Literal ID="litKyc" runat="server" /></dd>
      </dl>
    </div>
  </div>
  <div class="col-md-6">
    <div class="card table-card">
      <h5 class="mb-3">Change Password</h5>
      <div class="mb-2">
        <label for="txtCurrent" class="form-label">Current password</label>
        <asp:TextBox ID="txtCurrent" runat="server" TextMode="Password" CssClass="form-control" autocomplete="current-password" MaxLength="100" />
        <asp:RequiredFieldValidator ID="rfvCurrent" runat="server" ControlToValidate="txtCurrent" ErrorMessage="Enter your current password." CssClass="text-danger small" Display="Dynamic" />
      </div>
      <div class="mb-2">
        <label for="txtNew" class="form-label">New password</label>
        <asp:TextBox ID="txtNew" runat="server" TextMode="Password" CssClass="form-control" autocomplete="new-password" MaxLength="100" />
        <asp:RequiredFieldValidator ID="rfvNew" runat="server" ControlToValidate="txtNew" ErrorMessage="Enter a new password." CssClass="text-danger small" Display="Dynamic" />
        <asp:RegularExpressionValidator ID="revNew" runat="server" ControlToValidate="txtNew" ValidationExpression="^.{8,100}$" ErrorMessage="Use 8 to 100 characters." CssClass="text-danger small" Display="Dynamic" />
      </div>
      <div class="mb-3">
        <label for="txtConfirm" class="form-label">Confirm new password</label>
        <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" CssClass="form-control" autocomplete="new-password" MaxLength="100" />
        <asp:RequiredFieldValidator ID="rfvConfirm" runat="server" ControlToValidate="txtConfirm" ErrorMessage="Confirm your new password." CssClass="text-danger small" Display="Dynamic" />
        <asp:CompareValidator ID="cvConfirm" runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtNew" ErrorMessage="The new passwords do not match." CssClass="text-danger small" Display="Dynamic" />
      </div>
      <asp:Button ID="btnChange" runat="server" Text="Update Password" CssClass="btn btn-nex" OnClick="btnChange_Click" />
    </div>
  </div>
</div>
</asp:Content>
