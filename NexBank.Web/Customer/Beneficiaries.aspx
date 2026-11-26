<%@ Page Title="Beneficiaries" Language="C#" MasterPageFile="~/MasterPages/Main.Master"
    AutoEventWireup="true" CodeBehind="Beneficiaries.aspx.cs" Inherits="NexBank.Web.Customer.Beneficiaries" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="mb-4">My Beneficiaries</h4>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert" role="alert">
        <asp:Literal ID="litMessage" runat="server" />
    </asp:Panel>

    <div class="row">
        <div class="col-md-7">
            <div class="card table-card mb-4">
                <asp:GridView ID="gvBeneficiaries" runat="server" CssClass="table table-sm table-hover"
                    AutoGenerateColumns="false" EmptyDataText="No beneficiaries yet." GridLines="None"
                    DataKeyNames="BeneficiaryId" OnRowCommand="gvBeneficiaries_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="Nickname" HeaderText="Nickname" />
                        <asp:BoundField DataField="BeneficiaryName" HeaderText="Name" />
                        <asp:BoundField DataField="AccountNumber" HeaderText="Account No." />
                        <asp:BoundField DataField="BankName" HeaderText="Bank" />
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <%# Convert.ToByte(Eval("VerificationStatus")) == 1 ? "<span class='badge bg-success'>Verified</span>" : "<span class='badge bg-warning text-dark'>Pending</span>" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnRemove" runat="server" CommandName="Remove"
                                    CommandArgument='<%# Eval("BeneficiaryId") %>'
                                    CssClass="btn btn-sm btn-outline-danger"
                                    OnClientClick="return confirm('Remove this beneficiary?');"
                                    Text="Remove" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <div class="col-md-5">
            <div class="card table-card">
                <h5 class="mb-3">Add Beneficiary</h5>
                <div class="mb-2">
                    <label class="form-label">Name</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="150" />
                </div>
                <div class="mb-2">
                    <label class="form-label">Account Number</label>
                    <asp:TextBox ID="txtAccountNumber" runat="server" CssClass="form-control" MaxLength="20" />
                </div>
                <div class="mb-2">
                    <label class="form-label">Nickname</label>
                    <asp:TextBox ID="txtNickname" runat="server" CssClass="form-control" MaxLength="80" />
                </div>
                <div class="mb-2">
                    <label class="form-label">Bank Name</label>
                    <asp:TextBox ID="txtBankName" runat="server" CssClass="form-control" MaxLength="150" Text="NexBank" />
                </div>
                <div class="mb-3">
                    <label class="form-label">IFSC code</label>
                    <asp:TextBox ID="txtIFSC" runat="server" CssClass="form-control" MaxLength="15" Text="NEXB0000001" />
                </div>
                <asp:Button ID="btnAdd" runat="server" Text="Add Beneficiary" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
            </div>
        </div>
    </div>
</asp:Content>
