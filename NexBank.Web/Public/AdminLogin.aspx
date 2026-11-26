<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminLogin.aspx.cs" Inherits="NexBank.Web.Public.AdminLogin" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>NexBank – Admin Login</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/Content/css/nexbank.css") %>" rel="stylesheet" />
    <style>
        .portal-badge { background: #dc3545; color: #fff; font-size: 0.7rem; letter-spacing: 1px; }
        .login-header-admin {
            background: linear-gradient(135deg, #3b0a0a 0%, #8b1a1a 50%, #c0392b 100%);
            color: #fff; padding: 1.75rem; text-align: center;
        }
    </style>
</head>
<body class="login-page">
    <form id="form1" runat="server">
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-12 col-sm-10 col-md-7 col-lg-5 col-xl-4 d-flex justify-content-center">
                    <div class="login-card">
                        <div class="login-header-admin">
                            <img src="<%= ResolveUrl("~/Content/img/icon-bank.svg") %>" alt="NexBank" height="36" class="mb-2" />
                            <div><span class="badge portal-badge px-3 py-1">ADMINISTRATION PORTAL</span></div>
                            <p class="mb-0 mt-2 opacity-75 small">System &amp; security access</p>
                        </div>
                        <div class="p-4">
                            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger py-2" role="alert">
                                <asp:Literal ID="litError" runat="server" />
                            </asp:Panel>

                            <div class="mb-3">
                                <label class="form-label">Admin Username</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-light border-end-0"><i class="bi bi-shield-lock text-danger"></i></span>
                                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control border-start-0"
                                        placeholder="Enter your username" autocomplete="username" MaxLength="50" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                                    ErrorMessage="Username is required." CssClass="text-danger small" Display="Dynamic" />
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Password</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-light border-end-0"><i class="bi bi-key text-muted"></i></span>
                                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control border-start-0"
                                        placeholder="Password" autocomplete="current-password" MaxLength="100" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                                    ErrorMessage="Password is required." CssClass="text-danger small" Display="Dynamic" />
                            </div>

                            <div class="d-grid mb-3">
                                <asp:Button ID="btnLogin" runat="server" Text="Sign in to Admin Portal"
                                    CssClass="btn btn-danger btn-lg fw-semibold" OnClick="btnLogin_Click" />
                            </div>

                            <div class="text-center small mb-3">
                                <a href="Home.aspx" class="text-decoration-none me-2"><i class="bi bi-house"></i> Home</a>
                                <a href="Login.aspx" class="text-decoration-none me-2">General Login</a>
                                <a href="CEOLogin.aspx" class="text-decoration-none">CEO Login</a>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
