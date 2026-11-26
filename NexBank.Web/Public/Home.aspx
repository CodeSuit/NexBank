<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="NexBank.Web.Public.Home" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="description" content="NexBank provides thoughtful personal and business banking, backed by attentive service and secure digital access." />
    <title>NexBank | Banking with confidence</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/Content/css/nexbank.css") %>" rel="stylesheet" />
     <link data-rh="true" rel="icon" href="~/img/icon-bank.svg"/>
    <style>
        :root { --nb-navy: #102a43; --nb-blue: #1769aa; --nb-mist: #f3f7fa; }
        body { color: #263746; background: #fff; }
        .public-nav { background: #fff; }
        .public-nav .nav-link { color: #334e68; font-weight: 500; }
        .hero { background: linear-gradient(115deg, #102a43 0%, #164e78 58%, #1769aa 100%); color: #fff; }
        .hero h1 { max-width: 680px; font-size: clamp(2.5rem, 5vw, 4.25rem); line-height: 1.08; letter-spacing: -.035em; }
        .hero-copy { max-width: 600px; color: rgba(255,255,255,.82); font-size: 1.1rem; }
        .hero-panel { background: rgba(255,255,255,.10); border: 1px solid rgba(255,255,255,.2); backdrop-filter: blur(6px); }
        .section-kicker { color: var(--nb-blue); font-size: .76rem; font-weight: 700; letter-spacing: .12em; text-transform: uppercase; }
        .service-card { height: 100%; border: 1px solid #e4ebf1; border-radius: 1rem; padding: 1.6rem; transition: transform .18s ease, box-shadow .18s ease; }
        .service-card:hover { transform: translateY(-3px); box-shadow: 0 1rem 2.5rem rgba(16,42,67,.09); }
        .service-icon { display: grid; place-items: center; width: 3rem; height: 3rem; border-radius: .8rem; color: var(--nb-blue); background: #e8f2fa; font-size: 1.35rem; }
        .trust-band { background: var(--nb-mist); }
        .trust-item { border-left: 3px solid #69a7d3; padding-left: 1rem; }
        .public-footer { background: #0b1f33; color: rgba(255,255,255,.78); }
        .public-footer a { color: #fff; text-decoration: none; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar navbar-expand-lg public-nav border-bottom sticky-top" aria-label="Main navigation">
            <div class="container py-2">
                <a class="navbar-brand d-flex align-items-center gap-2" id="home-nav" href="<%= ResolveUrl("~/Public/Home.aspx") %>" aria-label="NexBank Home">
                    <img src="<%= ResolveUrl("~/Content/img/icon-bank.svg") %>" alt="NexBank-MainLogo" id="mainlogo" width="38" height="38" />
                    <span class="fw-bold fs-4" style="color:#102a43" id="nexbank-name">NexBank</span>
                </a>
                <button class="navbar-toggler" type="button" id="btn-mainNavigation" data-bs-toggle="collapse" data-bs-target="#mainNavigation" aria-controls="mainNavigation" aria-expanded="false" aria-label="Toggle navigation">
                    <span class="navbar-toggler-icon"></span>
                </button>
                <div class="collapse navbar-collapse" id="mainNavigation">
                    <ul class="navbar-nav ms-auto align-items-lg-center gap-lg-3">
                        <li class="nav-item"><a class="nav-link" href="#personal">Personal</a></li>
                        <li class="nav-item"><a class="nav-link" href="#personal">Services</a></li>
                        <li class="nav-item"><a class="nav-link" href="#branches">Branches</a></li>
                        <li class="nav-item"><a class="nav-link" href="<%= ResolveUrl("~/Public/About.aspx") %>">About</a></li>
                        <li class="nav-item"><a class="nav-link" href="<%= ResolveUrl("~/Public/Contact.aspx") %>">Contact</a></li>
                        <li class="nav-item"><a class="btn btn-primary px-4" href="<%= ResolveUrl("~/Public/Login.aspx") %>" id="sign-in">Sign in</a></li>
                    </ul>
                </div>
            </div>
        </nav>

        <main>
            <section class="hero py-5 py-lg-6">
                <div class="container py-5">
                    <div class="row align-items-center g-5">
                        <div class="col-lg-7">
                            <p class="text-uppercase small fw-semibold mb-3" style="letter-spacing:.14em;color:#b9ddf4">Banking for what comes next</p>
                            <h1 class="fw-bold mb-4">A clearer way to move forward.</h1>
                            <p class="hero-copy mb-4">Banking should make everyday decisions feel simpler. NexBank brings your accounts, payments and financial plans together with service that puts you first.</p>
                            <div class="d-flex flex-wrap gap-3">
                                <a href="<%= ResolveUrl("~/Public/Login.aspx") %>" class="btn btn-light btn-lg fw-semibold px-4" id="acess-your-acct">Access your account <i class="bi bi-arrow-right ms-2"></i></a>
                                <a href="<%= ResolveUrl("~/Public/Contact.aspx") %>" class="btn btn-outline-light btn-lg px-4" id="explore-bank">Explore banking</a>
                            </div>
                            <p class="small mt-4 mb-0 text-white-50"><i class="bi bi-shield-lock me-2"></i>Secure access and support when you need it.</p>
                        </div>
                        <div class="col-lg-5">
                            <div class="hero-panel rounded-4 p-4 p-lg-5">
                                <div class="d-flex align-items-center justify-content-between mb-4">
                                    <span class="small text-white-50">Your financial life</span>
                                    <i class="bi bi-stars fs-4" aria-hidden="true"></i>
                                </div>
                                <h2 class="h3 fw-semibold mb-3">Built around your priorities.</h2>
                                <p class="mb-4 text-white-50">From everyday money management to longer-term goals, get a banking relationship that can grow with you.</p>
                                <div class="d-flex align-items-center gap-3 border-top border-white border-opacity-25 pt-3">
                                    <i class="bi bi-chat-dots fs-4" aria-hidden="true"></i>
                                    <span class="small">Personal guidance, backed by convenient digital banking.</span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>

            <section id="personal" class="py-5 py-lg-6">
                <div class="container py-4">
                    <div class="row align-items-end mb-4 g-3">
                        <div class="col-lg-7">
                            <p class="section-kicker mb-2">Banking that fits</p>
                            <h2 class="display-6 fw-bold mb-0" style="color:#102a43">Services for every part of your journey.</h2>
                        </div>
                        <div class="col-lg-5"><p class="text-secondary mb-0">Manage the essentials with confidence and find support for the decisions that matter.</p></div>
                    </div>
                    <div class="row g-4">
                        <div class="col-md-6 col-lg-4">
                            <article class="service-card">
                                <div class="service-icon mb-4"><i class="bi bi-wallet2" aria-hidden="true"></i></div>
                                <h3 class="h5 fw-bold">Everyday banking</h3>
                                <p class="text-secondary mb-0">Keep track of your accounts, balances and activity in one convenient place.</p>
                            </article>
                        </div>
                        <div id="business" class="col-md-6 col-lg-4">
                            <article class="service-card">
                                <div class="service-icon mb-4"><i class="bi bi-arrow-left-right" aria-hidden="true"></i></div>
                                <h3 class="h5 fw-bold">Payments and transfers</h3>
                                <p class="text-secondary mb-0">Move money with clear details and a straightforward review before you confirm.</p>
                            </article>
                        </div>
                        <div class="col-md-6 col-lg-4">
                            <article class="service-card">
                                <div class="service-icon mb-4"><i class="bi bi-house-heart" aria-hidden="true"></i></div>
                                <h3 class="h5 fw-bold">Loans and plans</h3>
                                <p class="text-secondary mb-0">Explore borrowing options and keep important milestones in view.</p>
                            </article>
                        </div>
                    </div>
                </div>
            </section>


            <section id="branches" class="py-5 py-lg-6 bg-white">
                <div class="container py-4">
                    <div class="d-flex flex-wrap justify-content-between align-items-end gap-3 mb-4">
                        <div>
                            <p class="section-kicker mb-2">Our network</p>
                            <h2 class="display-6 fw-bold mb-2" style="color:#102a43">Find a NexBank branch</h2>
                            <p class="text-secondary mb-0">Explore our currently active branches and their contact details.</p>
                        </div>
                        <span class="badge rounded-pill text-bg-light border px-3 py-2">
                            <asp:Literal ID="litBranchCount" runat="server" Text="0" /> active branches
                        </span>
                    </div>
                    <asp:Panel ID="pnlBranchError" runat="server" Visible="false" CssClass="alert alert-warning" role="status">
                        <asp:Literal ID="litBranchMessage" runat="server" />
                    </asp:Panel>
                    <asp:Panel ID="pnlNoBranches" runat="server" Visible="false" CssClass="alert alert-info">
                        No active branches are currently available.
                    </asp:Panel>
                    <div class="row g-4">
                        <asp:Repeater ID="rptBranches" runat="server">
                            <ItemTemplate>
                                <div class="col-md-6 col-xl-4">
                                    <article class="service-card h-100">
                                        <div class="d-flex justify-content-between align-items-start gap-2 mb-3">
                                            <div class="service-icon"><i class="bi bi-geo-alt" aria-hidden="true"></i></div>
                                            <span class="badge text-bg-success">Active</span>
                                        </div>
                                        <h3 class="h5 fw-bold mb-1"><%#: Eval("BranchName") %></h3>
                                        <p class="small text-primary fw-semibold mb-3"><%#: Eval("BranchCode") %></p>
                                        <p class="text-secondary mb-2"><i class="bi bi-pin-map me-2"></i><%#: Eval("AddressLine1") %>, <%#: Eval("City") %>, <%#: Eval("State") %> - <%#: Eval("PostalCode") %></p>
                                        <p class="text-secondary mb-2"><i class="bi bi-telephone me-2"></i><%#: Eval("Phone") %></p>
                                        <p class="text-secondary mb-0"><i class="bi bi-envelope me-2"></i><%#: Eval("Email") %></p>
                                    </article>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </section>

            <section class="py-5 bg-light">
                <div class="container">
                    <div class="text-center mb-4">
                        <p class="section-kicker mb-2">Secure access</p>
                        <h2 class="h2 fw-bold" style="color:#102a43">Choose your portal</h2>
                        <p class="text-secondary mb-0">Use the login portal assigned to your account.</p>
                    </div>
                    <div class="row g-3 justify-content-center">
                        <div class="col-sm-6 col-lg-3"><a class="btn btn-outline-primary w-100 py-3" href="<%= ResolveUrl("~/Public/Login.aspx") %>"><i class="bi bi-person me-2" id="public-login"></i>Customer Login</a></div>
                        <div class="col-sm-6 col-lg-3"><a class="btn btn-outline-success w-100 py-3" href="<%= ResolveUrl("~/Public/StaffLogin.aspx") %>"><i class="bi bi-people me-2" id="staff-login"></i>CSE / Teller / BM</a></div>
                        <div class="col-sm-6 col-lg-3"><a class="btn btn-outline-danger w-100 py-3" href="<%= ResolveUrl("~/Public/AdminLogin.aspx") %>"><i class="bi bi-shield-lock me-2" id="admin-login"></i>Admin Login</a></div>
                        <div class="col-sm-6 col-lg-3"><a class="btn btn-outline-dark w-100 py-3" href="<%= ResolveUrl("~/Public/CEOLogin.aspx") %>"><i class="bi bi-briefcase me-2" id="ceo-login"></i>CEO / Executive</a></div>
                    </div>
                </div>
            </section>

            <section class="trust-band py-5 py-lg-6">
                <div class="container py-4">
                    <div class="row align-items-center g-5">
                        <div class="col-lg-5">
                            <p class="section-kicker mb-2">Here for you</p>
                            <h2 class="display-6 fw-bold mb-3" style="color:#102a43">Good banking starts with trust.</h2>
                            <p class="text-secondary mb-4">We bring care and clarity to every interaction, with practical tools and people ready to help.</p>
                            <a href="<%= ResolveUrl("~/Public/Contact.aspx") %>" class="btn btn-outline-primary px-4" id="talk-to-nexbank">Talk to our team</a>
                        </div>
                        <div class="col-lg-6 offset-lg-1">
                            <div class="d-grid gap-4">
                                <div class="trust-item"><h3 class="h6 fw-bold mb-1">Your information matters</h3><p class="text-secondary mb-0">Account access is designed with privacy and security in mind.</p></div>
                                <div class="trust-item"><h3 class="h6 fw-bold mb-1">Support with a human touch</h3><p class="text-secondary mb-0">Get help from a team focused on understanding your needs.</p></div>
                                <div class="trust-item"><h3 class="h6 fw-bold mb-1">A relationship that grows</h3><p class="text-secondary mb-0">Find services for your personal goals and changing priorities.</p></div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>

            <section class="py-5 py-lg-6">
                <div class="container py-4">
                    <div class="rounded-4 p-4 p-lg-5 text-white" style="background:#1769aa">
                        <div class="row align-items-center g-4">
                            <div class="col-lg-8"><h2 class="h2 fw-bold mb-2">Make your next move with confidence.</h2><p class="mb-0 text-white-50">Sign in to manage your banking or get in touch with our team.</p></div>
                            <div class="col-lg-4 text-lg-end"><a href="<%= ResolveUrl("~/Public/Login.aspx") %>" class="btn btn-light btn-lg px-4" id="public-login-two">Sign in securely</a></div>
                        </div>
                    </div>
                </div>
            </section>
        </main>

        <footer class="public-footer py-4">
            <div class="container">
                <div class="row align-items-center g-3">
                    <div class="col-md-6 d-flex align-items-center gap-2">
                        <img src="<%= ResolveUrl("~/Content/img/icon-bank.svg") %>" alt="NexBank" height="30"  id="nexbank-seconndarylogo"/>
                        <span class="small">Banking with confidence.</span>
                    </div>
                    <div class="col-md-6 text-md-end small">
                        <a href="<%= ResolveUrl("~/Public/About.aspx") %>" class="me-3" id="about">About</a><a href="<%= ResolveUrl("~/Public/Contact.aspx") %>" id="contact">Contact</a>
                        <div class="mt-2">&copy; 2026 NexBank. All rights reserved.</div>
                    </div>
                </div>
            </div>
        </footer>
    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
