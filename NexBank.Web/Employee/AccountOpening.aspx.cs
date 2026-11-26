using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using NexBank.Common.Constants;
using NexBank.Common.Helpers;
using NexBank.DAL.Helpers;

namespace NexBank.Web.Employee
{
    public partial class AccountOpening : global::NexBank.Web.BasePage
    {
        protected override string[] RequiredAnyPermissions
        {
            get { return new[] { PermissionCodes.AcctOpen, PermissionCodes.CustCreate }; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var m = Master as MasterPages.Main;
                if (m != null) m.SetPageTitle("Account Opening");
                BindBranch();
            }
        }

        private void BindBranch()
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(@"SELECT b.BranchId, b.BranchName FROM dbo.Employees e
                INNER JOIN dbo.Branches b ON b.BranchId=e.BranchId
                WHERE e.UserId=@UserId AND e.EmploymentStatus=1 AND b.IsActive=1", conn))
            {
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = CurrentUser.UserId;
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    ddlBranch.DataSource = r;
                    ddlBranch.DataTextField = "BranchName";
                    ddlBranch.DataValueField = "BranchId";
                    ddlBranch.DataBind();
                }
            }
            if (ddlBranch.Items.Count == 0)
            {
                btnOpen.Enabled = false;
                Show("No active branch is assigned to your staff profile. Ask an administrator to assign your branch before opening accounts.", false);
            }
        }

        protected void btnOpen_Click(object sender, EventArgs e)
        {
            string savedFile = null;
            try
            {
                decimal deposit;
                DateTime dob;
                if (ddlBranch.Items.Count == 0) throw new InvalidOperationException("No active branch is assigned to your staff profile.");
                if (string.IsNullOrWhiteSpace(txtFirst.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtMobile.Text))
                    throw new InvalidOperationException("First name, email and mobile are required.");
                if (!decimal.TryParse(txtDeposit.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out deposit) || deposit < 1000 || deposit > 1000000)
                    throw new InvalidOperationException("Opening deposit must be between INR 1,000 and INR 1,000,000.");
                if (!string.IsNullOrWhiteSpace(txtDob.Text) && (!DateTime.TryParse(txtDob.Text, out dob) || dob.Date >= DateTime.Today || dob.Date < DateTime.Today.AddYears(-120)))
                    throw new InvalidOperationException("Enter a valid date of birth.");
                if (string.IsNullOrWhiteSpace(ddlDocumentType.SelectedValue) || string.IsNullOrWhiteSpace(txtDocumentNumber.Text) || !chkConsent.Checked)
                    throw new InvalidOperationException("Select a document type, enter its number and confirm customer consent.");
                if (!fuDocument.HasFile) throw new InvalidOperationException("Choose a KYC document to upload.");

                byte[] content;
                string extension;
                ValidateUpload(fuDocument.PostedFile, out content, out extension);
                string folder = Path.Combine(HttpRuntime.AppDomainAppPath, "App_Data", "KycDocuments");
                Directory.CreateDirectory(folder);
                string token = Guid.NewGuid().ToString("N");
                savedFile = Path.Combine(folder, token + extension);
                File.WriteAllBytes(savedFile, content);

                string username = "cust." + Guid.NewGuid().ToString("N").Substring(0, 12);
                string salt = PasswordHasher.GenerateSalt();
                string initialPassword = Convert.ToBase64String(RandomBytes(32));
                string hash = PasswordHasher.HashPassword(initialPassword, salt);
                string customerCode = "C" + Guid.NewGuid().ToString("N").Substring(0, 20).ToUpperInvariant();
                string accountNumber = "9" + Guid.NewGuid().ToString("N").Substring(0, 11);
                int branchId = Convert.ToInt32(ddlBranch.SelectedValue, CultureInfo.InvariantCulture);
                int customerId, accountId;

                using (var conn = DbHelper.CreateConnection())
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    {
                        try
                        {
                            int userId;
                            using (var cmd = new SqlCommand(@"INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, UserType, Status, MustChangePassword)
                                VALUES (@U,@E,@H,@S,2,2,1); SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tx))
                            {
                                cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = username;
                                cmd.Parameters.Add("@E", SqlDbType.NVarChar, 150).Value = txtEmail.Text.Trim();
                                cmd.Parameters.Add("@H", SqlDbType.NVarChar, 256).Value = hash;
                                cmd.Parameters.Add("@S", SqlDbType.NVarChar, 128).Value = salt;
                                userId = (int)cmd.ExecuteScalar();
                            }
                            int roleId;
                            using (var cmd = new SqlCommand("SELECT RoleId FROM dbo.Roles WHERE RoleCode='CUST_INDIVIDUAL' AND IsActive=1", conn, tx))
                            {
                                object role = cmd.ExecuteScalar();
                                if (role == null) throw new InvalidOperationException("Customer role is not configured in the database.");
                                roleId = Convert.ToInt32(role, CultureInfo.InvariantCulture);
                            }
                            using (var cmd = new SqlCommand("INSERT INTO dbo.UserRoles (UserId,RoleId,AssignedBy) VALUES (@U,@R,@By)", conn, tx))
                            {
                                cmd.Parameters.Add("@U", SqlDbType.Int).Value = userId;
                                cmd.Parameters.Add("@R", SqlDbType.Int).Value = roleId;
                                cmd.Parameters.Add("@By", SqlDbType.Int).Value = CurrentUser.UserId;
                                cmd.ExecuteNonQuery();
                            }
                            using (var cmd = new SqlCommand(@"INSERT INTO dbo.Customers (UserId,CustomerCode,CustomerType,FirstName,MiddleName,LastName,DateOfBirth,Gender,Nationality,Email,Mobile,AlternateMobile,AddressLine1,AddressLine2,City,State,PostalCode,BranchId,KYCStatus,CustomerStatus,CreatedBy)
                                VALUES (@U,@Code,1,@F,@M,@L,@Dob,@Gender,@Nation,@Email,@Mobile,@Alt,@A1,@A2,@City,@State,@Postal,@Branch,1,1,@By); SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tx))
                            {
                                cmd.Parameters.Add("@U", SqlDbType.Int).Value = userId;
                                cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 30).Value = customerCode;
                                AddText(cmd,"@F",80,txtFirst.Text); AddText(cmd,"@M",80,txtMiddle.Text); AddText(cmd,"@L",80,txtLast.Text);
                                var dobParam = cmd.Parameters.Add("@Dob", SqlDbType.Date); dobParam.Value = string.IsNullOrWhiteSpace(txtDob.Text) ? (object)DBNull.Value : DateTime.Parse(txtDob.Text, CultureInfo.InvariantCulture).Date;
                                AddText(cmd,"@Gender",1,ddlGender.SelectedValue); AddText(cmd,"@Nation",50,txtNationality.Text);
                                AddText(cmd,"@Email",150,txtEmail.Text); AddText(cmd,"@Mobile",20,txtMobile.Text); AddText(cmd,"@Alt",20,txtAltMobile.Text);
                                AddText(cmd,"@A1",200,txtAddress1.Text); AddText(cmd,"@A2",200,txtAddress2.Text); AddText(cmd,"@City",100,txtCity.Text); AddText(cmd,"@State",100,txtState.Text); AddText(cmd,"@Postal",20,txtPostal.Text);
                                cmd.Parameters.Add("@Branch", SqlDbType.Int).Value = branchId; cmd.Parameters.Add("@By", SqlDbType.Int).Value = CurrentUser.UserId;
                                customerId = (int)cmd.ExecuteScalar();
                            }
                            using (var cmd = new SqlCommand(@"INSERT INTO dbo.CustomerDocuments (CustomerId,DocumentType,DocumentNumber,FileReference,VerificationStatus)
                                VALUES (@C,@Type,@Number,@File,0)", conn, tx))
                            {
                                cmd.Parameters.Add("@C", SqlDbType.Int).Value = customerId;
                                cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 50).Value = ddlDocumentType.SelectedValue;
                                cmd.Parameters.Add("@Number", SqlDbType.NVarChar, 50).Value = txtDocumentNumber.Text.Trim();
                                cmd.Parameters.Add("@File", SqlDbType.NVarChar, 500).Value = "KycDocuments/" + Path.GetFileName(savedFile);
                                cmd.ExecuteNonQuery();
                            }
                            using (var cmd = new SqlCommand(@"INSERT INTO dbo.Accounts (AccountNumber,CustomerId,BranchId,AccountType,AccountStatus,OpenedDate,MinimumBalance,CurrentBalance,AvailableBalance,InitialDepositAmount,CreatedBy)
                                VALUES (@No,@C,@B,1,0,NULL,1000,0,0,@Deposit,@By); SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tx))
                            {
                                cmd.Parameters.Add("@No", SqlDbType.NVarChar, 20).Value = accountNumber;
                                cmd.Parameters.Add("@C", SqlDbType.Int).Value = customerId;
                                cmd.Parameters.Add("@B", SqlDbType.Int).Value = branchId;
                                cmd.Parameters.Add("@Deposit", SqlDbType.Decimal).Value = deposit;
                                cmd.Parameters.Add("@By", SqlDbType.Int).Value = CurrentUser.UserId;
                                accountId = (int)cmd.ExecuteScalar();
                            }
                            using (var cmd = new SqlCommand("INSERT INTO dbo.AccountHolders (AccountId,CustomerId,HolderType) VALUES (@A,@C,1)", conn, tx))
                            {
                                cmd.Parameters.Add("@A", SqlDbType.Int).Value = accountId; cmd.Parameters.Add("@C", SqlDbType.Int).Value = customerId; cmd.ExecuteNonQuery();
                            }
                            using (var cmd = new SqlCommand(@"INSERT INTO dbo.AuditLogs (UserId,Action,EntityType,EntityId,NewValues,IpAddress,UserAgent)
                                VALUES (@UserId,'ACCOUNT_OPEN_REQUEST','Account',@EntityId,'KYC and account activation pending',@Ip,@Agent)", conn, tx))
                            {
                                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = CurrentUser.UserId;
                                cmd.Parameters.Add("@EntityId", SqlDbType.NVarChar, 50).Value = accountId.ToString(CultureInfo.InvariantCulture);
                                cmd.Parameters.Add("@Ip", SqlDbType.NVarChar, 45).Value = (object)SessionHelper.GetClientIpAddress() ?? DBNull.Value;
                                cmd.Parameters.Add("@Agent", SqlDbType.NVarChar, 500).Value = (object)SessionHelper.GetUserAgent() ?? DBNull.Value;
                                cmd.ExecuteNonQuery();
                            }
                            tx.Commit();
                        }
                        catch { tx.Rollback(); throw; }
                    }
                }
                Show("Application recorded for branch review. Customer reference: " + customerCode + ". Pending account: " + accountNumber + ". Initial deposit: INR " + deposit.ToString("N2", CultureInfo.GetCultureInfo("en-IN")) + ". Username reserved: " + username + ". The login is inactive until KYC review and secure credential provisioning are completed.", true);
                ClearForm();
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(savedFile)) try { File.Delete(savedFile); } catch { }
                Show(ex is InvalidOperationException ? ex.Message : "The application could not be saved. Check required database setup and duplicate customer information, then contact support if it continues.", false);
            }
        }

        private static void AddText(SqlCommand cmd, string name, int size, string value)
        {
            cmd.Parameters.Add(name, SqlDbType.NVarChar, size).Value = string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static byte[] RandomBytes(int size)
        {
            var b = new byte[size]; using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(b); return b;
        }

        private static void ValidateUpload(HttpPostedFile upload, out byte[] data, out string extension)
        {
            if (upload.ContentLength <= 0 || upload.ContentLength > 5 * 1024 * 1024) throw new InvalidOperationException("The document must be between 1 byte and 5 MB.");
            string ext = Path.GetExtension(upload.FileName).ToLowerInvariant();
            using (var ms = new MemoryStream()) { upload.InputStream.CopyTo(ms); data = ms.ToArray(); }
            bool pdf = ext == ".pdf" && data.Length >= 5 && Encoding.ASCII.GetString(data, 0, 5) == "%PDF-";
            bool jpg = ext == ".jpg" || ext == ".jpeg";
            jpg = jpg && data.Length >= 3 && data[0] == 0xFF && data[1] == 0xD8 && data[2] == 0xFF;
            bool png = ext == ".png" && data.Length >= 8 && data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47 && data[4] == 0x0D && data[5] == 0x0A && data[6] == 0x1A && data[7] == 0x0A;
            if (!pdf && !jpg && !png) throw new InvalidOperationException("Only valid PDF, JPEG or PNG files are accepted.");
            extension = ext == ".jpeg" ? ".jpg" : ext;
        }

        private void ClearForm() { txtFirst.Text = txtMiddle.Text = txtLast.Text = txtDob.Text = txtEmail.Text = txtMobile.Text = txtAltMobile.Text = txtAddress1.Text = txtAddress2.Text = txtCity.Text = txtState.Text = txtPostal.Text = txtDocumentNumber.Text = string.Empty; }
        private void Show(string message, bool ok) { litMsg.Text = Encode(message); pnlMsg.CssClass = ok ? "alert alert-success" : "alert alert-danger"; pnlMsg.Visible = true; }
    }
}
