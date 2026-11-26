<%@ Page Title="Audit Logs" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="AuditLogs.aspx.cs" Inherits="NexBank.Web.Admin.AuditLogs" %>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
        <div>
            <h1 class="h3 mb-1">Audit Logs</h1>
            <p class="text-muted mb-0">Review user activity and important system changes.</p>
        </div>
        <span class="badge text-bg-primary">Latest 500 events</span>
    </div>

    <div class="card p-3 mb-3">
        <div class="row g-2 align-items-end">
            <div class="col-12 col-md-4">
                <label class="form-label" for="<%= txtSearch.ClientID %>">Search</label>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="User, action, entity or IP" MaxLength="100" />
            </div>
            <div class="col-6 col-md-3">
                <label class="form-label" for="<%= txtFrom.ClientID %>">From date</label>
                <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="col-6 col-md-3">
                <label class="form-label" for="<%= txtTo.ClientID %>">To date</label>
                <asp:TextBox ID="txtTo" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="col-12 col-md-2 d-grid">
                <asp:Button ID="btnSearch" runat="server" Text="Apply Filter" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            </div>
        </div>
        <asp:Label ID="lblFilterError" runat="server" CssClass="text-danger small mt-2" EnableViewState="false" />
    </div>

    <div class="card">
        <div class="card-header d-flex justify-content-between align-items-center">
            <span>Activity history</span>
            <span class="text-muted small">Newest first</span>
        </div>
        <div>
            <div class="table-responsive">
            <asp:GridView ID="gv" runat="server" CssClass="table table-bordered border-primary"
                AutoGenerateColumns="False" GridLines="None" UseAccessibleHeader="true"
                EmptyDataText="No audit events found." EmptyDataRowStyle-CssClass="text-center text-muted py-4">
                <Columns>
        <asp:TemplateField HeaderText="Sr. No.">
            <ItemTemplate>
                <%# Container.DataItemIndex + 1 %>
            </ItemTemplate>
            <ItemStyle CssClass="text-center" />
        </asp:TemplateField>
                    <asp:BoundField DataField="CreatedAt" HeaderText="Date / Time" DataFormatString="{0:dd-MMM-yyyy HH:mm:ss}" HtmlEncode="false" />
                    <asp:BoundField DataField="Username" HeaderText="User" />
                    <asp:BoundField DataField="Action" HeaderText="Action" />
                    <asp:BoundField DataField="EntityType" HeaderText="Entity" />
                    <asp:BoundField DataField="EntityId" HeaderText="Reference" />
                    <asp:BoundField DataField="IpAddress" HeaderText="IP Address" />
                    <asp:BoundField DataField="UserAgent" HeaderText="Client" />
                </Columns>
                <HeaderStyle CssClass="table-light text-nowrap" />
                <RowStyle CssClass="small" />
            </asp:GridView>
        </div>
    </div>
    </div>
</asp:Content>
