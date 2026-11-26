<%@ Page Title="Users" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="NexBank.Web.Admin.Users" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<h4 class="mb-3 fw-bold text-nex">User Administration</h4>
<asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>
    <div class="table-responsive">
<div class="card table-card">
  <asp:GridView ID="gvUsers" runat="server" CssClass="table table-bordered border-primary align-middle" AutoGenerateColumns="false"
      DataKeyNames="UserId" OnRowCommand="gvUsers_RowCommand" GridLines="None" EmptyDataText="No users.">
            <Columns>
<asp:TemplateField HeaderText="Sr. No.">
    <ItemTemplate>
        <%# Container.DataItemIndex + 1 %>
    </ItemTemplate>
    <ItemStyle CssClass="text-center" />
</asp:TemplateField>
      <asp:BoundField DataField="Username" HeaderText="Username" />
      <asp:BoundField DataField="Email" HeaderText="Email" />
      <asp:BoundField DataField="UserType" HeaderText="Type" />
      <asp:BoundField DataField="Status" HeaderText="Status" />
      <asp:BoundField DataField="FailedLoginAttempts" HeaderText="Fails" />
      <asp:BoundField DataField="LastLoginAt" HeaderText="Last Login" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
      <asp:TemplateField HeaderText="Actions">
        <ItemTemplate>
          <asp:LinkButton runat="server" CommandName="Lock" CommandArgument='<%# Eval("UserId") %>' CssClass="btn btn-sm btn-outline-danger me-1" Text="Lock" OnClientClick="return confirm('Lock user?');" />
          <asp:LinkButton runat="server" CommandName="Unlock" CommandArgument='<%# Eval("UserId") %>' CssClass="btn btn-sm btn-outline-success me-1" Text="Unlock" />
          <asp:LinkButton runat="server" CommandName="ResetPwd" CommandArgument='<%# Eval("UserId") %>' CssClass="btn btn-sm btn-outline-secondary" Text="Reset password" OnClientClick="return confirm('Issue a temporary password for this user?');" />
        </ItemTemplate>
      </asp:TemplateField>
    </Columns>
  </asp:GridView>
</div>
        </div>
</asp:Content>
