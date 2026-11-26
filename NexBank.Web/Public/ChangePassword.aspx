<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="NexBank.Web.Public.ChangePassword" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>NexBank - Change Password</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/Content/css/nexbank.css") %>" rel="stylesheet" />
</head>
<body class="login-page">
    <form id="form1" runat="server">
        <main class="container py-5">
            <div class="row justify-content-center">
                <div class="col-12 col-md-8 col-lg-5">
                    <section class="card login-card shadow-lg border-0 overflow-hidden" aria-labelledby="change-password-title">
                        <div class="login-header">
                            <img src="<%= ResolveUrl("~/Content/img/icon-bank.svg") %>" alt="NexBank" height="38" />
                            <p class="mb-0 mt-2 opacity-75 small">Secure Banking Portal</p>
                        </div>
                        <div class="card-body p-4 p-lg-5">
                            <p class="text-uppercase small fw-semibold text-primary mb-2">Account security</p>
                            <h1 id="change-password-title" class="h4 fw-bold mb-2">Change your password</h1>
                            <p class="text-muted mb-4">Confirm your current password, then choose a new one to continue.</p>

                            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert" role="alert">
                                <asp:Literal ID="litMessage" runat="server" />
                            </asp:Panel>

                            <div class="mb-3">
                                <label for="txtCurrentPassword" class="form-label">Current password</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-light"><i class="bi bi-lock" aria-hidden="true"></i></span>
                                    <asp:TextBox ID="txtCurrentPassword" runat="server" TextMode="Password"
                                        CssClass="form-control" autocomplete="current-password" MaxLength="100" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvCurrentPassword" runat="server"
                                    ControlToValidate="txtCurrentPassword" ErrorMessage="Enter your current password."
                                    CssClass="text-danger small" Display="Dynamic" />
                            </div>

                            <div class="mb-3">
                                <label for="txtNewPassword" class="form-label">New password</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-light"><i class="bi bi-shield-lock" aria-hidden="true"></i></span>
                                    <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password"
                                        CssClass="form-control" autocomplete="new-password" MaxLength="100" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server"
                                    ControlToValidate="txtNewPassword" ErrorMessage="Enter a new password."
                                    CssClass="text-danger small" Display="Dynamic" />
                                <asp:RegularExpressionValidator ID="revNewPassword" runat="server"
                                    ControlToValidate="txtNewPassword" ValidationExpression="^.{8,100}$"
                                    ErrorMessage="Use 8 to 100 characters." CssClass="text-danger small" Display="Dynamic" />
                                <div class="form-text">Use 8 to 100 characters. Choose a password you do not use elsewhere.</div>
                            </div>

                            <div class="mb-4">
                                <label for="txtConfirmPassword" class="form-label">Confirm new password</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-light"><i class="bi bi-shield-lock" aria-hidden="true"></i></span>
                                    <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password"
                                        CssClass="form-control" autocomplete="new-password" MaxLength="100" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server"
                                    ControlToValidate="txtConfirmPassword" ErrorMessage="Confirm your new password."
                                    CssClass="text-danger small" Display="Dynamic" />
                                <asp:CompareValidator ID="cvConfirmPassword" runat="server"
                                    ControlToValidate="txtConfirmPassword" ControlToCompare="txtNewPassword"
                                    ErrorMessage="The new passwords do not match." CssClass="text-danger small" Display="Dynamic" />
                            </div>

                            <div class="d-grid">
                                <asp:Button ID="btnChangePassword" runat="server" Text="Update password"
                                    CssClass="btn btn-nex btn-lg" OnClick="btnChangePassword_Click" />
                            </div>
                            <div class="text-center mt-3">
                                <asp:HyperLink ID="lnkContinue" runat="server" NavigateUrl="~/Public/Login.aspx"
                                    CssClass="small" Visible="false">Continue to NexBank</asp:HyperLink>
                            </div>
                        </div>
                    </section>
                </div>
            </div>
        </main>
    </form>
</body>
</html>
