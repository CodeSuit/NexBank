<%@ Page Title="Notifications" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" %>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid px-0">
        <div class="d-flex flex-wrap justify-content-between align-items-end gap-3 mb-4">
            <div>
                <p class="text-uppercase small fw-semibold text-primary mb-2">NexBank workspace</p>
                <h1 class="h3 fw-bold mb-1">Notifications</h1>
                <p class="text-secondary mb-0">Keep up with account updates and important service messages.</p>
            </div>
            <a href="Dashboard.aspx" class="btn btn-outline-primary"><i class="bi bi-arrow-left me-2"></i>Customer dashboard</a>
        </div>
        <div class="card border-0 shadow-sm">
            <div class="card-body p-4 p-lg-5">
                <div class="d-flex align-items-start gap-3">
                    <div class="d-flex align-items-center justify-content-center bg-primary bg-opacity-10 text-primary rounded flex-shrink-0"><i class="bi bi-info-circle p-3" aria-hidden="true"></i></div>
                    <div>
                        <h2 class="h5 fw-semibold">This service is currently unavailable</h2>
                        <p class="text-secondary mb-0">Please return to your dashboard or contact your administrator for assistance.</p>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>