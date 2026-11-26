using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using NexBank.Common.Constants;
using NexBank.DAL.Helpers;

namespace NexBank.Web.Admin
{
    public partial class Roles : BasePage
    {
        protected override string RequiredPermission { get { return PermissionCodes.AdminRoles; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var master = Master as MasterPages.Main;
                if (master != null) master.SetPageTitle("Roles & Permissions");
                BindRoles();
                BindPermissions();
                BindAssignments();
                BindSelectedRole();
            }
        }

        private void BindRoles()
        {
            using (var c = DbHelper.CreateConnection())
            using (var a = new SqlDataAdapter("SELECT RoleId, RoleCode, RoleName, IsSystemRole FROM dbo.Roles WHERE IsActive=1 ORDER BY HierarchyLevel, RoleName", c))
            {
                var dt = new DataTable(); a.Fill(dt);
                ddlRoles.DataSource = dt; ddlRoles.DataTextField = "RoleName"; ddlRoles.DataValueField = "RoleId"; ddlRoles.DataBind();
                ddlRoles.Items.Insert(0, new ListItem("-- Select role --", ""));
                foreach (DataRow r in dt.Rows)
                    ddlRoles.Items.FindByValue(Convert.ToString(r["RoleId"])).Attributes["data-system"] = Convert.ToBoolean(r["IsSystemRole"]) ? "1" : "0";
            }
        }

        private void BindPermissions()
        {
            using (var c = DbHelper.CreateConnection())
            using (var a = new SqlDataAdapter("SELECT PermissionId, PermissionCode, PermissionName, Module FROM dbo.Permissions WHERE IsActive=1 ORDER BY Module, PermissionCode", c))
            {
                var dt = new DataTable(); a.Fill(dt);
                cblPermissions.DataSource = dt; cblPermissions.DataTextField = "PermissionCode"; cblPermissions.DataValueField = "PermissionId"; cblPermissions.DataBind();
                for (int i=0;i<cblPermissions.Items.Count;i++) cblPermissions.Items[i].Text += " — " + Convert.ToString(dt.Rows[i]["PermissionName"]) + " (" + Convert.ToString(dt.Rows[i]["Module"]) + ")";
            }
        }

        private void BindSelectedRole()
        {
            cblPermissions.ClearSelection();
            int roleId; if (!int.TryParse(ddlRoles.SelectedValue, out roleId)) { btnSave.Enabled=false; return; }
            bool systemRole = ddlRoles.SelectedItem.Attributes["data-system"] == "1";
            btnSave.Enabled = !systemRole;
            using (var c=DbHelper.CreateConnection()) using (var q=new SqlCommand("SELECT PermissionId FROM dbo.RolePermissions WHERE RoleId=@R",c))
            {
                q.Parameters.Add("@R",SqlDbType.Int).Value=roleId; c.Open(); using(var rd=q.ExecuteReader()) while(rd.Read()) { var item=cblPermissions.Items.FindByValue(Convert.ToString(rd.GetInt32(0))); if(item!=null)item.Selected=true; }
            }
            if(systemRole) Show("This is a system role. Permission assignments are locked to prevent accidental privilege changes.",false);
        }

        protected void ddlRoles_SelectedIndexChanged(object sender, EventArgs e) { BindSelectedRole(); }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int roleId; if(!int.TryParse(ddlRoles.SelectedValue,out roleId)){Show("Select a role first.",false);return;}
            if(ddlRoles.SelectedItem.Attributes["data-system"]=="1"){Show("System roles cannot be edited here.",false);return;}
            using(var c=DbHelper.CreateConnection())
            {
                c.Open(); using(var tx=c.BeginTransaction())
                try
                {
                    using(var check=new SqlCommand("SELECT IsSystemRole FROM dbo.Roles WITH (UPDLOCK,HOLDLOCK) WHERE RoleId=@R AND IsActive=1",c,tx))
                    { check.Parameters.Add("@R",SqlDbType.Int).Value=roleId; object v=check.ExecuteScalar(); if(v==null || Convert.ToBoolean(v)) throw new InvalidOperationException("Role is unavailable or is a system role."); }
                    using(var del=new SqlCommand("DELETE dbo.RolePermissions WHERE RoleId=@R",c,tx)){del.Parameters.Add("@R",SqlDbType.Int).Value=roleId;del.ExecuteNonQuery();}
                    foreach(ListItem item in cblPermissions.Items) if(item.Selected)
                    { int permissionId; if(!int.TryParse(item.Value,out permissionId)) continue; using(var ins=new SqlCommand("INSERT dbo.RolePermissions(RoleId,PermissionId,GrantedBy) VALUES(@R,@P,@U)",c,tx)){ins.Parameters.Add("@R",SqlDbType.Int).Value=roleId;ins.Parameters.Add("@P",SqlDbType.Int).Value=permissionId;ins.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;ins.ExecuteNonQuery();} }
                    using(var audit=new SqlCommand("INSERT dbo.AuditLogs(UserId,Action,EntityType,EntityId,IpAddress,UserAgent) VALUES(@U,'ROLE_PERMISSIONS_UPDATED','Role',@I,@IP,@UA)",c,tx))
                    { audit.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;audit.Parameters.Add("@I",SqlDbType.NVarChar,50).Value=roleId.ToString();audit.Parameters.Add("@IP",SqlDbType.NVarChar,45).Value=(object)SessionHelper.GetClientIpAddress()??DBNull.Value;audit.Parameters.Add("@UA",SqlDbType.NVarChar,500).Value=(object)SessionHelper.GetUserAgent()??DBNull.Value;audit.ExecuteNonQuery(); }
                    tx.Commit(); Show("Role permissions saved.",true);
                }
                catch { tx.Rollback(); throw; }
            }
            BindAssignments(); BindSelectedRole();
        }

        private void BindAssignments()
        {
            using(var c=DbHelper.CreateConnection()) using(var a=new SqlDataAdapter(@"SELECT r.RoleCode,r.RoleName,p.PermissionCode,p.PermissionName FROM dbo.RolePermissions rp INNER JOIN dbo.Roles r ON rp.RoleId=r.RoleId INNER JOIN dbo.Permissions p ON rp.PermissionId=p.PermissionId ORDER BY r.RoleCode,p.PermissionCode",c))
            { var dt=new DataTable();a.Fill(dt);gv.DataSource=dt;gv.DataBind(); }
        }
        private void Show(string message,bool ok){litMsg.Text=Encode(message);pnlMsg.CssClass=ok?"alert alert-success":"alert alert-warning";pnlMsg.Visible=true;}
    }
}
