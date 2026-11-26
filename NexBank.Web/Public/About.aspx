<%@ Page Title="About NexBank" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" %>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid px-0">
        <div class="mb-4">
            <p class="text-uppercase small fw-semibold text-primary mb-2">About us</p>
            <h1 class="h2 fw-bold">Banking built around people</h1>
            <p class="lead text-secondary">NexBank is committed to making everyday banking clear, dependable and personal.</p>
        </div>
        <div class="row g-4">
            <div class="col-lg-7">
                <div class="card border-0 shadow-sm h-100"><div class="card-body p-4 p-lg-5">
                    <h2 class="h4 fw-semibold mb-3">A partner for your plans</h2>
                    <p class="text-secondary">From managing day-to-day finances to planning for what comes next, we focus on practical services, thoughtful guidance and a relationship that grows with you.</p>
                    <a href="Contact.aspx" class="btn btn-primary mt-2">Speak with our team</a>
                </div></div>
            </div>
            <div class="col-lg-5">
                <div class="card border-0 shadow-sm h-100"><div class="card-body p-4 p-lg-5">
                    <h2 class="h5 fw-semibold mb-3">Our approach</h2>
                    <ul class="list-unstyled d-grid gap-3 mb-0">
                        <li><i class="bi bi-check-circle text-primary me-2"></i>Clear, responsible financial services</li>
                        <li><i class="bi bi-check-circle text-primary me-2"></i>Respect for your privacy and time</li>
                        <li><i class="bi bi-check-circle text-primary me-2"></i>Helpful support at every stage</li>
                    </ul>
                </div></div>
            </div>
        </div>
    </div>
</asp:Content>
