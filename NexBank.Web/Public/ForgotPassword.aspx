<%@ Page Title="Password assistance" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" %>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid px-0">
        <div class="row justify-content-center">
            <div class="col-xl-8">
                <div class="card border-0 shadow-sm"><div class="card-body p-4 p-lg-5">
                    <p class="text-uppercase small fw-semibold text-primary mb-2">Account access</p>
                    <h1 class="h2 fw-bold">Password assistance</h1>
                    <p class="text-secondary">For your protection, password recovery is handled through verified support.</p>
                    <div class="alert alert-light border d-flex gap-3 mt-4" role="note">
                        <i class="bi bi-shield-lock text-primary fs-4" aria-hidden="true"></i>
                        <div><strong>Need to reset your password?</strong><br />Please contact your relationship manager or visit a branch with valid identification.</div>
                    </div>
                    <div class="d-flex flex-wrap gap-2 mt-4">
                        <a href="Login.aspx" class="btn btn-primary">Return to sign in</a>
                        <a href="Contact.aspx" class="btn btn-outline-secondary">Contact NexBank</a>
                    </div>
                </div></div>
            </div>
        </div>
    </div>
</asp:Content>
