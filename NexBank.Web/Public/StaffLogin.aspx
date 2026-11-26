<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StaffLogin.aspx.cs" Inherits="NexBank.Web.Public.StaffLogin" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" /><meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>NexBank – Staff Login</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/Content/css/nexbank.css") %>" rel="stylesheet" />
    <style>
        .login-header-staff{background:linear-gradient(135deg,#0a3d2a 0%,#1b6b45 55%,#28a745 100%);color:#fff;padding:1.75rem;text-align:center}
        .portal-badge{background:#198754;font-size:.7rem;letter-spacing:1px}
    </style>
</head>
<body class="login-page">
<form id="form1" runat="server">
<div class="container"><div class="row justify-content-center"><div class="col-12 col-sm-10 col-md-7 col-lg-5 col-xl-4 d-flex justify-content-center">
<div class="login-card">
  <div class="login-header-staff">
    <img src="<%= ResolveUrl("~/Content/img/icon-bank.svg") %>" alt="NexBank" height="36" class="mb-2" />
    <div><span class="badge portal-badge px-3 py-1 text-white">STAFF / BRANCH PORTAL</span></div>
    <p class="mb-0 mt-2 opacity-75 small">Teller · CSE · Branch Manager · Operations</p>
  </div>
  <div class="p-4">
    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger py-2"><asp:Literal ID="litError" runat="server" /></asp:Panel>
    <div class="mb-3">
      <label class="form-label">Staff Username</label>
      <div class="input-group">
        <span class="input-group-text bg-light border-end-0"><i class="bi bi-person-badge text-success"></i></span>
      <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control border-start-0" placeholder="Enter your staff username" MaxLength="50" />
      </div>
      <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername" ErrorMessage="Required" CssClass="text-danger small" Display="Dynamic" />
    </div>
    <div class="mb-3">
      <label class="form-label">Password</label>
      <div class="input-group">
        <span class="input-group-text bg-light border-end-0"><i class="bi bi-key text-muted"></i></span>
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control border-start-0" MaxLength="100" />
      </div>
      <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="Required" CssClass="text-danger small" Display="Dynamic" />
    </div>
    <div class="d-grid mb-3">
      <asp:Button ID="btnLogin" runat="server" Text="Sign in to Staff Portal" CssClass="btn btn-success btn-lg fw-semibold" OnClick="btnLogin_Click" />
    </div>
    <div class="text-center small mb-3">
      <a href="Home.aspx" class="text-decoration-none me-2">Home</a>
      <a href="Login.aspx" class="text-decoration-none me-2">Customer</a>
      <a href="AdminLogin.aspx" class="text-decoration-none me-2">Admin</a>
      <a href="CEOLogin.aspx" class="text-decoration-none">CEO</a>
    </div>
  </div>
</div>
</div></div></div>
</form>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
