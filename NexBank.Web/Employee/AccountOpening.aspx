<%@ Page Title="Account Opening" Language="C#" MasterPageFile="~/MasterPages/Main.Master" AutoEventWireup="true" CodeBehind="AccountOpening.aspx.cs" Inherits="NexBank.Web.Employee.AccountOpening" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<h4 class="mb-3 fw-bold text-nex">Branch manager : Account opening</h4>
<asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>
<div class="alert alert-warning">KYC documents contain highly sensitive personal data. This  stores uploads under the application's protected App_Data folder. Production use requires encrypted storage, malware scanning, retention controls and access auditing.</div>
<div class="card table-card"><div class="row g-3">
 <div class="col-md-4"><label class="form-label" for="txtFirst">First name *</label><asp:TextBox ID="txtFirst" runat="server" CssClass="form-control" MaxLength="80" /></div>
 <div class="col-md-4"><label class="form-label" for="txtMiddle">Middle name</label><asp:TextBox ID="txtMiddle" runat="server" CssClass="form-control" MaxLength="80" /></div>
 <div class="col-md-4"><label class="form-label" for="txtLast">Last name</label><asp:TextBox ID="txtLast" runat="server" CssClass="form-control" MaxLength="80" /></div>
 <div class="col-md-4"><label class="form-label">Date of birth</label><asp:TextBox ID="txtDob" runat="server" CssClass="form-control" TextMode="Date" /></div>
 <div class="col-md-4"><label class="form-label">Gender</label><asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select"><asp:ListItem Value="">Prefer not to say</asp:ListItem><asp:ListItem Value="F">Female</asp:ListItem><asp:ListItem Value="M">Male</asp:ListItem><asp:ListItem Value="O">Other</asp:ListItem></asp:DropDownList></div>
 <div class="col-md-4"><label class="form-label">Nationality</label><asp:TextBox ID="txtNationality" runat="server" CssClass="form-control" MaxLength="50" Text="Indian" /></div>
 <div class="col-md-6"><label class="form-label">Email *</label><asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="150" TextMode="Email" /></div>
 <div class="col-md-6"><label class="form-label">Mobile *</label><asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" MaxLength="20" /></div>
 <div class="col-md-6"><label class="form-label">Alternate mobile</label><asp:TextBox ID="txtAltMobile" runat="server" CssClass="form-control" MaxLength="20" /></div>
 <div class="col-md-6"><label class="form-label">Address line 1</label><asp:TextBox ID="txtAddress1" runat="server" CssClass="form-control" MaxLength="200" /></div>
 <div class="col-md-6"><label class="form-label">Address line 2</label><asp:TextBox ID="txtAddress2" runat="server" CssClass="form-control" MaxLength="200" /></div>
 <div class="col-md-4"><label class="form-label">City</label><asp:TextBox ID="txtCity" runat="server" CssClass="form-control" MaxLength="100" /></div>
 <div class="col-md-4"><label class="form-label">State</label><asp:TextBox ID="txtState" runat="server" CssClass="form-control" MaxLength="100" /></div>
 <div class="col-md-4"><label class="form-label">Postal code</label><asp:TextBox ID="txtPostal" runat="server" CssClass="form-control" MaxLength="20" /></div>
 <div class="col-md-6"><label class="form-label">Branch</label><asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-select" /></div>
 <div class="col-md-6"><label class="form-label">Opening deposit (INR) *</label><asp:TextBox ID="txtDeposit" runat="server" CssClass="form-control" Text="5000" TextMode="Number" step="0.01" min="1000" max="1000000" /></div>
 <div class="col-12"><hr/><h5>KYC document</h5><p class="small text-muted">Upload one clear PDF, JPEG or PNG (max 5 MB). The server checks file type and signature. Do not upload real customer data into a demo installation.</p></div>
 <div class="col-md-4"><label class="form-label">Document type *</label><asp:DropDownList ID="ddlDocumentType" runat="server" CssClass="form-select"><asp:ListItem Value="">Choose</asp:ListItem><asp:ListItem>PAN</asp:ListItem><asp:ListItem>Aadhaar</asp:ListItem><asp:ListItem>Passport</asp:ListItem><asp:ListItem>Voter ID</asp:ListItem><asp:ListItem>Driving Licence</asp:ListItem></asp:DropDownList></div>
 <div class="col-md-4"><label class="form-label">Document number *</label><asp:TextBox ID="txtDocumentNumber" runat="server" CssClass="form-control" MaxLength="50" autocomplete="off" /></div>
 <div class="col-md-4"><label class="form-label">Document file *</label><asp:FileUpload ID="fuDocument" runat="server" CssClass="form-control" /></div>
 <div class="col-12"><asp:CheckBox ID="chkConsent" runat="server" Text=" I confirm the customer has provided this information and consents to KYC processing." /></div>
 <div class="col-12"><asp:Button ID="btnOpen" runat="server" Text="Create pending KYC application" CssClass="btn btn-nex" OnClick="btnOpen_Click" OnClientClick="return confirm('Create a customer profile and pending KYC account application?');" /></div>
</div></div>
</asp:Content>
