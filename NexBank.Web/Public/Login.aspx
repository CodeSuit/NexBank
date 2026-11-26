<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="NexBank.Web.Public.Login" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>NexBank - Secure Login</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/Content/css/nexbank.css") %>" rel="stylesheet" />
</head>
<body class="login-page">
    <form id="form1" runat="server">
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-12 col-sm-10 col-md-7 col-lg-5 col-xl-4 d-flex justify-content-center">
                    <div class="login-card">
                        <div class="login-header">
                            <img src="<%= ResolveUrl("~/Content/img/icon-bank.svg") %>" alt="NexBank" height="40" />
                            <p class="mb-0 mt-2 opacity-75 small">Secure Banking Portal</p>
                        </div>
                        <div class="p-4">
                            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger" role="alert">
                                <asp:Literal ID="litError" runat="server" />
                            </asp:Panel>

                            <div class="mb-3">
                                <label for="txtUsername" class="form-label">Username</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-light border-end-0"><i class="bi bi-person text-muted"></i></span>
                                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control border-start-0"
                                        placeholder="Enter username" autocomplete="username" MaxLength="50" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvUsername" runat="server"
                                    ControlToValidate="txtUsername" ErrorMessage="Username is required."
                                    CssClass="text-danger small" Display="Dynamic" />
                            </div>

                            <div class="mb-3">
                                <label for="txtPassword" class="form-label">Password</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-light border-end-0"><i class="bi bi-lock text-muted"></i></span>
                                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"
                                        CssClass="form-control border-start-0" placeholder="Enter password"
                                        autocomplete="current-password" MaxLength="100" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvPassword" runat="server"
                                    ControlToValidate="txtPassword" ErrorMessage="Password is required."
                                    CssClass="text-danger small" Display="Dynamic" />
                            </div>

                            <div class="d-grid mb-3">
                                <asp:Button ID="btnLogin" runat="server" Text="Sign In"
                                    CssClass="btn btn-nex btn-lg" OnClick="btnLogin_Click" />
                            </div>

                            <div class="text-center mb-3">
                                <a href="Home.aspx" class="text-decoration-none small me-3"><i class="bi bi-house"></i> Home</a>
                                <asp:HyperLink ID="lnkForgot" runat="server" NavigateUrl="~/Public/ForgotPassword.aspx"
                                    CssClass="text-decoration-none small">Forgot password?</asp:HyperLink>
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
