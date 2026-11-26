<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="NexBank.Web.Admin.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4">
        <div>
            <h4 class="mb-0 fw-bold text-nex">Administration Dashboard</h4>
            <span class="text-muted small">Users, security and configuration</span>
        </div>
        <span class="badge bg-danger px-3 py-2">Admin</span>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon blue"><i class="bi bi-person-gear"></i></div>
                <div class="stat-label">Users</div>
                <div class="stat-value"><asp:Literal ID="litUsers" runat="server" Text="-" /></div>
                <div class="small text-muted">Active: <asp:Literal ID="litUsersActive" runat="server" Text="-" /></div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon purple"><i class="bi bi-shield-lock"></i></div>
                <div class="stat-label">Roles</div>
                <div class="stat-value"><asp:Literal ID="litRoles" runat="server" Text="-" /></div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon green"><i class="bi bi-key"></i></div>
                <div class="stat-label">Permissions</div>
                <div class="stat-value"><asp:Literal ID="litPermissions" runat="server" Text="-" /></div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon red"><i class="bi bi-lock-fill"></i></div>
                <div class="stat-label">Locked Accounts</div>
                <div class="stat-value text-danger"><asp:Literal ID="litLocked" runat="server" Text="0" /></div>
            </div>
        </div>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon blue"><i class="bi bi-building"></i></div>
                <div class="stat-label">Branches</div>
                <div class="stat-value"><asp:Literal ID="litBranches" runat="server" Text="-" /></div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon orange"><i class="bi bi-diagram-3"></i></div>
                <div class="stat-label">Regions</div>
                <div class="stat-value"><asp:Literal ID="litRegions" runat="server" Text="-" /></div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon purple"><i class="bi bi-person-badge"></i></div>
                <div class="stat-label">Employees</div>
                <div class="stat-value"><asp:Literal ID="litEmployees" runat="server" Text="-" /></div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon green"><i class="bi bi-box-arrow-in-right"></i></div>
                <div class="stat-label">Logins (24h)</div>
                <div class="stat-value"><asp:Literal ID="litLogins24h" runat="server" Text="-" /></div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card stat-card p-3">
                <div class="stat-icon blue"><i class="bi bi-person-vcard"></i></div>
                <div class="stat-label">Customers</div>
                <div class="stat-value"><asp:Literal ID="litCustomers" runat="server" Text="-" /></div>
            </div>
        </div>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-lg-4">
            <div class="card table-card h-100">
                <h5 class="mb-3 fw-semibold">Administration</h5>
                <div class="d-grid gap-2">
                    <a href="Users.aspx" class="btn btn-outline-primary btn-sm text-start"><i class="bi bi-people me-2"></i>Manage Users</a>
                    <asp:HyperLink ID="lnkCustomerDirectory" runat="server" NavigateUrl="~/Admin/Customers.aspx" CssClass="btn btn-outline-primary btn-sm text-start" Text="Customer Directory" />
                    <a href="Roles.aspx" class="btn btn-outline-primary btn-sm text-start"><i class="bi bi-shield-lock me-2"></i>Roles &amp; Permissions</a>
                    <a href="Branches.aspx" class="btn btn-outline-primary btn-sm text-start"><i class="bi bi-building me-2"></i>Branches</a>                   <a href="Departments.aspx" class="btn btn-outline-primary btn-sm text-start"><i class="bi bi-diagram-3 me-2"></i>Departments</a>
                    <a href="Settings.aspx" class="btn btn-outline-primary btn-sm text-start"><i class="bi bi-gear me-2"></i>Application Settings</a>
                    <a href="AuditLogs.aspx" class="btn btn-outline-secondary btn-sm text-start"><i class="bi bi-journal-text me-2"></i>Audit Logs</a>
                    <a href="../Reports/Default.aspx" class="btn btn-outline-success btn-sm text-start"><i class="bi bi-file-earmark-bar-graph me-2"></i>Reports</a>
                </div>
            </div>
        </div>
        <div class="col-lg-8">
            <div class="card table-card mb-3">
                <h5 class="mb-3 fw-semibold">User Status Breakdown</h5>
                <asp:GridView ID="gvUserStatus" runat="server" CssClass="table table-sm table-hover align-middle"
                    AutoGenerateColumns="false" EmptyDataText="No data." GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="StatusName" HeaderText="Status" />
                        <asp:BoundField DataField="UserTypeName" HeaderText="Type" />
                        <asp:BoundField DataField="Cnt" HeaderText="Count" />
                    </Columns>
                </asp:GridView>
            </div>
            <div class="card table-card">
                <h5 class="mb-3 fw-semibold">Recent Security Events</h5>
                <asp:GridView ID="gvSecurity" runat="server" CssClass="table table-sm table-hover align-middle"
                    AutoGenerateColumns="false" EmptyDataText="No recent events." GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="CreatedAt" HeaderText="When" DataFormatString="{0:dd-MMM HH:mm}" />
                        <asp:BoundField DataField="Username" HeaderText="User" />
                        <asp:BoundField DataField="Action" HeaderText="Action" />
                        <asp:BoundField DataField="IpAddress" HeaderText="IP" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-md-6">
            <div class="card table-card">
                <h5 class="mb-3 fw-semibold">Failed Logins (last 7 days)</h5>
                <asp:GridView ID="gvFailedLogins" runat="server" CssClass="table table-sm align-middle"
                    AutoGenerateColumns="false" EmptyDataText="None." GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="CreatedAt" HeaderText="When" DataFormatString="{0:dd-MMM HH:mm}" />
                        <asp:BoundField DataField="UsernameAttempt" HeaderText="Username" />
                        <asp:BoundField DataField="IpAddress" HeaderText="IP" />
                        <asp:BoundField DataField="FailureReason" HeaderText="Reason" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <div class="col-md-6">
            <div class="card table-card">
                <h5 class="mb-3 fw-semibold">System Notes</h5>
                <ul class="small mb-0">
                    <li class="mb-2">Review access and role assignments regularly</li>
                    <li class="mb-2">Require independent review for sensitive operations</li>
                    <li class="mb-2">Monitor account activity and security events</li>
                    <li class="mb-0">Grant permissions according to each user's responsibilities</li>
                </ul>
            </div>
        </div>
    </div>
</asp:Content>
