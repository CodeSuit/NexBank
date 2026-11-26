using System;
using System.Data.SqlClient;
using NexBank.BLL.Services;
using NexBank.Common.Constants;
using NexBank.Common.Exceptions;
using NexBank.DAL.Helpers;

namespace NexBank.Web.Customer
{
    public partial class Profile : BasePage
    {
        private readonly AuthService _auth = new AuthService();

        protected override string RequiredPermission { get { return PermissionCodes.DashCustomer; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var m = Master as MasterPages.Main;
                if (m != null) m.SetPageTitle("Profile");
                LoadProfile();
            }
        }

        void LoadProfile()
        {
            try
            {
                using (var conn = DbHelper.CreateConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"
                        SELECT TOP 1 CustomerCode,
                          CASE WHEN CustomerType=1 THEN FirstName+' '+ISNULL(LastName,'') ELSE BusinessName END AS Name,
                          Email, Mobile, City, KYCStatus
                        FROM dbo.Customers WHERE UserId=@U", conn))
                    {
                        cmd.Parameters.AddWithValue("@U", CurrentUser.UserId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                litCode.Text = Encode(r["CustomerCode"].ToString());
                                litName.Text = Encode(r["Name"].ToString());
                                litEmail.Text = Encode(r["Email"] == DBNull.Value ? "-" : r["Email"].ToString());
                                litMobile.Text = Encode(r["Mobile"] == DBNull.Value ? "-" : r["Mobile"].ToString());
                                litCity.Text = Encode(r["City"] == DBNull.Value ? "-" : r["City"].ToString());
                                litKyc.Text = Convert.ToByte(r["KYCStatus"]) == 2 ? "Verified" : "Pending";
                            }
                        }
                    }
                }
            }
            catch { /* demo */ }
        }

        protected void btnChange_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                _auth.ChangePassword(CurrentUser.UserId, txtCurrent.Text, txtNew.Text, CurrentUser);
                CurrentUser.MustChangePassword = false;
                SessionHelper.SetAuthenticatedUser(CurrentUser);
                txtCurrent.Text = string.Empty;
                txtNew.Text = string.Empty;
                txtConfirm.Text = string.Empty;
                Show("Password updated successfully.", true);
            }
            catch (BusinessRuleException ex) { Show(ex.Message, false); }
            catch (AuthorizationException ex) { Show(ex.Message, false); }
            catch (Exception ex) { Show(ex.Message, false); }
        }

        void Show(string msg, bool ok)
        {
            litMsg.Text = Encode(msg);
            pnlMsg.CssClass = ok ? "alert alert-success" : "alert alert-danger";
            pnlMsg.Visible = true;
        }
    }
}
