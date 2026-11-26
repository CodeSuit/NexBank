<%@ Page Language="C#" AutoEventWireup="true" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>NexBank - Access Denied</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/Content/css/nexbank.css") %>" rel="stylesheet" />
</head>
<body class="bg-light">
    <div class="container py-5 text-center">
        <h1 class="display-6 text-danger">Access Denied</h1>
        <p class="lead text-muted">You do not have permission to view this page.</p>
        <a href="<%= ResolveUrl("~/Public/Home.aspx") %>" class="btn btn-outline-secondary me-2">Return to home</a>
        <a href="<%= ResolveUrl("~/Public/Login.aspx") %>" class="btn btn-primary">Login</a>
    </div>
</body>
</html>
