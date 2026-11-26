using System;
using System.Security.Cryptography;
using System.Web.UI.WebControls;
using NexBank.BLL.Services;
using NexBank.Common.Constants;
using NexBank.Common.Helpers;
using NexBank.DAL.Repositories;

namespace NexBank.Web.Admin
{
    public partial class Users : BasePage
    {
        private readonly UserRepository _repo = new UserRepository();
        private readonly AuthService _auth = new AuthService();

        protected override string RequiredPermission { get { return PermissionCodes.AdminUsers; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var m = Master as MasterPages.Main;
                if (m != null) m.SetPageTitle("Users");
                Bind();
            }
        }

        void Bind()
        {
            gvUsers.DataSource = _repo.ListUsers();
            gvUsers.DataBind();
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(e.CommandArgument.ToString(), out id)) return;
            try
            {
                if (e.CommandName == "Lock")
                {
                    _repo.SetUserStatus(id, 3);
                    _repo.InsertAudit(CurrentUser.UserId, "USER_LOCK", "User", id.ToString(), null, null);
                    Show("User locked.", true);
                }
                else if (e.CommandName == "Unlock")
                {
                    var user = _repo.GetById(id);

                    if (user == null)
                        throw new InvalidOperationException("User not found.");

                    if (user.UserType == NexBank.Common.Enums.UserType.Customer)
                    {
                        _repo.ActivateCustomer(id);

                        _repo.InsertAudit(
                            CurrentUser.UserId,
                            "CUSTOMER_ACTIVATED",
                            "User",
                            id.ToString(),
                            null,
                            "Customer and login account activated");

                        Show("Customer and login account activated successfully.", true);
                    }
                    else
                    {
                        _repo.SetUserStatus(id, 1);

                        _repo.InsertAudit(
                            CurrentUser.UserId,
                            "USER_UNLOCK",
                            "User",
                            id.ToString(),
                            null,
                            null);

                        Show("User unlocked successfully.", true);
                    }
                }
                else if (e.CommandName == "ResetPwd")
                {
                    string temporaryPassword = GenerateTemporaryPassword();
                    string salt = PasswordHasher.GenerateSalt();
                    string hash = PasswordHasher.HashPassword(temporaryPassword, salt);
                    _repo.UpdatePasswordHash(id, hash, salt, true);
                    _repo.InsertAudit(CurrentUser.UserId, "PASSWORD_RESET", "User", id.ToString(), null, "Admin reset");
                    Show("Temporary password: " + temporaryPassword + ". Share it with the user through an approved secure channel; it must be changed at sign-in.", true);
                }
                Bind();
            }
            catch (Exception ex)
            {
                Show(ex.Message, false);
            }
        }

        void Show(string msg, bool ok)
        {
            litMsg.Text = Encode(msg);
            pnlMsg.CssClass = ok ? "alert alert-success" : "alert alert-danger";
            pnlMsg.Visible = true;
        }

        private static string GenerateTemporaryPassword()
        {
            var bytes = new byte[18];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', 'X').Replace('/', 'Y');
        }
        protected string GetUserTypeText(object value)
        {
            string type = Convert.ToString(value);

            switch (type.ToUpperInvariant())
            {
                case "A":
                case "ADMIN":
                    return "Administrator";

                case "C":
                case "CUSTOMER":
                    return "Customer";

                case "E":
                case "EMPLOYEE":
                    return "Employee";

                case "BM":
                case "BRANCHMANAGER":
                    return "Branch Manager";

                default:
                    return type;
            }
        }

        protected string GetStatusText(object value)
        {
            string status = Convert.ToString(value);

            switch (status.ToUpperInvariant())
            {
                case "1":
                case "ACTIVE":
                    return "Active";

                case "0":
                case "INACTIVE":
                    return "Inactive";

                case "LOCKED":
                    return "Locked";

                case "PENDING":
                    return "Pending";

                default:
                    return status;
            }
        }

        protected string GetStatusCss(object value)
        {
            string status = Convert.ToString(value).ToUpperInvariant();

            switch (status)
            {
                case "1":
                case "ACTIVE":
                    return "badge bg-success";

                case "0":
                case "INACTIVE":
                    return "badge bg-secondary";

                case "LOCKED":
                    return "badge bg-danger";

                case "PENDING":
                    return "badge bg-warning text-dark";

                default:
                    return "badge bg-secondary";
            }
        }
    }
}
