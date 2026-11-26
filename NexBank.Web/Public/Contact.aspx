
<%@ Page Title="Contact Us | NexBank"
    Language="C#"
    MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" %>

<asp:Content ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

<div class="container-fluid px-0">

    <!-- Page Header -->
    <div class="mb-4">
        <p class="text-uppercase small fw-semibold text-primary mb-2">
            CUSTOMER SUPPORT
        </p>
        <h1 class="h2 fw-bold">How can we help you?</h1>
        <p class="lead text-secondary">
            Connect with NexBank through our dedicated customer support
            channels for banking assistance, account enquiries and technical support.
        </p>
    </div>

    <!-- Head Office -->
    <div class="card border-0 shadow-sm mb-4">
        <div class="card-body p-4">
            <div class="row align-items-center g-4">

                <div class="col-md-8">
                    <div class="d-flex align-items-center gap-2 mb-3">
                        <i class="bi bi-building text-primary fs-3"></i>
                        <h2 class="h4 fw-bold mb-0">
                            Corporate Head Office
                        </h2>
                    </div>

                    <h3 class="h5 fw-semibold">NexBank Limited</h3>

                    <p class="text-secondary mb-2">
                        Corporate Office, Business District,<br />
                        Pune, Maharashtra - 411001, India.
                    </p>

                    <p class="mb-1">
                        <i class="bi bi-telephone text-primary me-2"></i>
                        <strong>Head Office:</strong> +91-20-00000000
                    </p>

                    <p class="mb-1">
                        <i class="bi bi-envelope text-primary me-2"></i>
                        <strong>Email:</strong>
                        <a href="mailto:info@nexbank.bank.in">
                            info@nexbank.bank.in
                        </a>
                    </p>

                    <p class="mb-0">
                        <i class="bi bi-clock text-primary me-2"></i>
                        <strong>Office Hours:</strong>
                        Monday to Friday, 10:00 AM to 6:00 PM
                    </p>
                </div>

                <div class="col-md-4 text-md-end">
                    <span class="badge bg-primary bg-opacity-10 text-primary p-3">
                        Corporate Headquarters
                    </span>
                </div>

            </div>
        </div>
    </div>

    <!-- Support Channels -->
    <h2 class="h4 fw-bold mb-3">Customer Support Channels</h2>

    <div class="row g-4 mb-4">

        <!-- Online -->
        <div class="col-md-6 col-xl-4">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-body p-4">

                    <div class="bg-primary bg-opacity-10 text-primary rounded
                        d-flex align-items-center justify-content-center mb-3"
                        style="width:48px;height:48px">
                        <i class="bi bi-globe fs-4"></i>
                    </div>

                    <h3 class="h5 fw-bold">Online Banking Support</h3>

                    <p class="text-secondary">
                        Assistance with internet banking, login issues,
                        OTP, fund transfers, digital payments and online services.
                    </p>

                    <p class="mb-2">
                        <strong>Email:</strong><br />
                        <a href="mailto:online@nexbank.bank.in">
                            online@nexbank.bank.in
                        </a>
                    </p>

                    <p class="mb-2">
                        <strong>Helpline:</strong><br />
                        +91-20-00000001
                    </p>

                    <span class="badge bg-success bg-opacity-10 text-success">
                        Digital Banking
                    </span>

                </div>
            </div>
        </div>

        <!-- Offline -->
        <div class="col-md-6 col-xl-4">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-body p-4">

                    <div class="bg-primary bg-opacity-10 text-primary rounded
                        d-flex align-items-center justify-content-center mb-3"
                        style="width:48px;height:48px">
                        <i class="bi bi-bank fs-4"></i>
                    </div>

                    <h3 class="h5 fw-bold">Offline Banking Support</h3>

                    <p class="text-secondary">
                        Assistance with branch visits, account opening,
                        KYC documentation, passbooks, cheque books and
                        physical banking services.
                    </p>

                    <p class="mb-2">
                        <strong>Email:</strong><br />
                        <a href="mailto:branchsupport@nexbank.bank.in">
                            branchsupport@nexbank.bank.in
                        </a>
                    </p>

                    <p class="mb-2">
                        <strong>Helpline:</strong><br />
                        +91-20-00000002
                    </p>

                    <span class="badge bg-info bg-opacity-10 text-info">
                        Branch Banking
                    </span>

                </div>
            </div>
        </div>

        <!-- Customer Care -->
        <div class="col-md-6 col-xl-4">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-body p-4">

                    <div class="bg-primary bg-opacity-10 text-primary rounded
                        d-flex align-items-center justify-content-center mb-3"
                        style="width:48px;height:48px">
                        <i class="bi bi-headset fs-4"></i>
                    </div>

                    <h3 class="h5 fw-bold">Customer Care</h3>

                    <p class="text-secondary">
                        General banking enquiries, account information,
                        service requests and customer assistance.
                    </p>

                    <p class="mb-2">
                        <strong>Email:</strong><br />
                        <a href="mailto:support@nexbank.bank.in">
                            support@nexbank.bank.in
                        </a>
                    </p>

                    <p class="mb-2">
                        <strong>Helpline:</strong><br />
                        +91-20-00000003
                    </p>

                    <span class="badge bg-primary bg-opacity-10 text-primary">
                        General Support
                    </span>

                </div>
            </div>
        </div>

        <!-- Complaints -->
        <div class="col-md-6 col-xl-4">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-body p-4">

                    <div class="bg-danger bg-opacity-10 text-danger rounded
                        d-flex align-items-center justify-content-center mb-3"
                        style="width:48px;height:48px">
                        <i class="bi bi-exclamation-circle fs-4"></i>
                    </div>

                    <h3 class="h5 fw-bold">Grievance Redressal</h3>

                    <p class="text-secondary">
                        Report unresolved complaints, transaction disputes,
                        service deficiencies and customer grievances.
                    </p>

                    <p class="mb-2">
                        <strong>Email:</strong><br />
                        <a href="mailto:grievance@nexbank.bank.in">
                            grievance@nexbank.bank.in
                        </a>
                    </p>

                    <p class="mb-2">
                        <strong>Helpline:</strong><br />
                        +91-20-00000004
                    </p>

                    <span class="badge bg-danger bg-opacity-10 text-danger">
                        Complaints
                    </span>

                </div>
            </div>
        </div>

        <!-- Technical -->
        <div class="col-md-6 col-xl-4">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-body p-4">

                    <div class="bg-primary bg-opacity-10 text-primary rounded
                        d-flex align-items-center justify-content-center mb-3"
                        style="width:48px;height:48px">
                        <i class="bi bi-gear fs-4"></i>
                    </div>

                    <h3 class="h5 fw-bold">Technical Support</h3>

                    <p class="text-secondary">
                        Report website errors, application issues,
                        failed login attempts and technical problems.
                    </p>

                    <p class="mb-2">
                        <strong>Email:</strong><br />
                        <a href="mailto:techsupport@nexbank.bank.in">
                            techsupport@nexbank.bank.in
                        </a>
                    </p>

                    <p class="mb-2">
                        <strong>Helpline:</strong><br />
                        +91-20-00000005
                    </p>

                    <span class="badge bg-secondary bg-opacity-10 text-secondary">
                        IT Support
                    </span>

                </div>
            </div>
        </div>

        <!-- Business -->
        <div class="col-md-6 col-xl-4">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-body p-4">

                    <div class="bg-primary bg-opacity-10 text-primary rounded
                        d-flex align-items-center justify-content-center mb-3"
                        style="width:48px;height:48px">
                        <i class="bi bi-briefcase fs-4"></i>
                    </div>

                    <h3 class="h5 fw-bold">Business Enquiries</h3>

                    <p class="text-secondary">
                        Corporate accounts, business banking,
                        institutional services and partnership enquiries.
                    </p>

                    <p class="mb-2">
                        <strong>Email:</strong><br />
                        <a href="mailto:business@nexbank.bank.in">
                            business@nexbank.bank.in
                        </a>
                    </p>

                    <p class="mb-2">
                        <strong>Helpline:</strong><br />
                        +91-20-00000006
                    </p>

                    <span class="badge bg-primary bg-opacity-10 text-primary">
                        Corporate Banking
                    </span>

                </div>
            </div>
        </div>

    </div>

    <!-- Working Hours -->
    <div class="card border-0 shadow-sm mb-4">
        <div class="card-body p-4">

            <h2 class="h5 fw-bold mb-3">
                <i class="bi bi-clock-history text-primary me-2"></i>
                Banking and Support Hours
            </h2>

            <div class="table-responsive">
                <table class="table table-hover align-middle mb-0">
                    <thead>
                        <tr>
                            <th>Department</th>
                            <th>Working Days</th>
                            <th>Working Hours</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>Corporate Office</td>
                            <td>Monday to Friday</td>
                            <td>10:00 AM to 6:00 PM</td>
                        </tr>
                        <tr>
                            <td>Branch Banking</td>
                            <td>Monday to Saturday</td>
                            <td>10:00 AM to 4:00 PM</td>
                        </tr>
                        <tr>
                            <td>Customer Care</td>
                            <td>Monday to Saturday</td>
                            <td>9:00 AM to 6:00 PM</td>
                        </tr>
                        <tr>
                            <td>Online Technical Support</td>
                            <td>Monday to Saturday</td>
                            <td>9:00 AM to 8:00 PM</td>
                        </tr>
                    </tbody>
                </table>
            </div>

            <p class="small text-secondary mt-3 mb-0">
                These are illustrative support hours for the NexBank demo.
                Actual service availability may differ.
            </p>

        </div>
    </div>

    <!-- Security Notice -->
    <div class="alert alert-warning border-0 shadow-sm mb-4">
        <div class="d-flex gap-3">
            <i class="bi bi-shield-lock fs-3"></i>
            <div>
                <h3 class="h6 fw-bold">Important Security Information</h3>
                <p class="mb-0">
                    NexBank will never ask you to share your ATM PIN,
                    internet banking password, CVV, OTP or complete card
                    credentials through email, phone calls or messages.
                    Never share confidential banking information with anyone.
                </p>
            </div>
        </div>
    </div>

    <!-- Back Navigation -->
    <div class="d-flex flex-wrap gap-2 mb-4">
        <a href="Home.aspx" class="btn btn-outline-primary">
            <i class="bi bi-house me-1"></i> Back to Home
        </a>

        <a href="Login.aspx" class="btn btn-primary">
            <i class="bi bi-box-arrow-in-right me-1"></i> Internet Banking Login
        </a>
    </div>

    <p class="text-secondary small text-center">
        © <%: DateTime.Now.Year %> NexBank Limited. All Rights Reserved.
    </p>

</div>

</asp:Content>
