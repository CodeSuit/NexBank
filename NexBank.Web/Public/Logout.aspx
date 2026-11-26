<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Logout.aspx.cs" Inherits="NexBank.Web.Public.Logout" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>NexBank | Signing out</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/Content/css/nexbank.css") %>" rel="stylesheet" />
</head>
<body class="login-page">
    <form id="form1" runat="server">
        <main class="container py-5">
            <div class="row justify-content-center">
                <div class="col-12 col-md-8 col-lg-5">
                    <section class="login-card text-center p-5" aria-labelledby="logout-title">
                        <img src="<%= ResolveUrl("~/Content/img/icon-bank.svg") %>" alt="" width="52" height="52" class="mb-3" />
                        <h1 id="logout-title" class="h3 text-nex fw-bold">You’re signed out</h1>
                        <p class="text-muted mb-4">Your NexBank session has ended securely.</p>
                        <a class="btn btn-nex" href="Login.aspx"><i class="bi bi-box-arrow-in-right me-2"></i>Sign in again</a>
                        <a class="btn btn-link text-decoration-none" href="Home.aspx">Return to home</a>
                    </section>
                </div>
            </div>
        </main>
    </form>
</body>
</html>
