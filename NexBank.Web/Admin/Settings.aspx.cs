using System;
using System.Data;
using System.Data.SqlClient;
using NexBank.Common.Constants;
using NexBank.DAL.Helpers;
namespace NexBank.Web.Admin
{
 public partial class Settings : BasePage
 {
  protected override string RequiredPermission { get { return PermissionCodes.AdminSettings; } }
  protected void Page_Load(object sender,EventArgs e){if(!IsPostBack){var m=Master as MasterPages.Main;if(m!=null)m.SetPageTitle("Settings");BindRows();}}
  protected void btnSave_Click(object sender,EventArgs e){string key=txtKey.Text.Trim(),value=txtValue.Text;if(!(key.StartsWith("UI.",StringComparison.OrdinalIgnoreCase)||key.StartsWith("BUSINESS.",StringComparison.OrdinalIgnoreCase))||key.Length>100||value.Length>2000){Message("Only UI.* and BUSINESS.* non-secret settings can be edited here.",false);return;}
   using(var c=DbHelper.CreateConnection())using(var q=new SqlCommand(@"IF EXISTS(SELECT 1 FROM dbo.ApplicationSettings WHERE SettingKey=@K AND IsEncrypted=0) UPDATE dbo.ApplicationSettings SET SettingValue=@V,UpdatedAt=SYSUTCDATETIME(),UpdatedBy=@U WHERE SettingKey=@K AND IsEncrypted=0 ELSE INSERT dbo.ApplicationSettings(SettingKey,SettingValue,Description,IsEncrypted,UpdatedAt,UpdatedBy) VALUES(@K,@V,'Managed from Admin Settings',0,SYSUTCDATETIME(),@U)",c)){q.Parameters.Add("@K",SqlDbType.NVarChar,100).Value=key;q.Parameters.Add("@V",SqlDbType.NVarChar).Value=value;q.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;c.Open();q.ExecuteNonQuery();}
   Audit(key);txtValue.Text="";BindRows();Message("Setting saved.",true);}
  private void BindRows(){using(var c=DbHelper.CreateConnection())using(var q=new SqlCommand("SELECT SettingKey,SettingValue,Description,UpdatedAt FROM dbo.ApplicationSettings WHERE IsEncrypted=0 AND (SettingKey LIKE 'UI.%' OR SettingKey LIKE 'BUSINESS.%') ORDER BY SettingKey",c)){var d=new DataTable();using(var a=new SqlDataAdapter(q))a.Fill(d);gv.DataSource=d;gv.DataBind();}}
  private void Audit(string key){using(var c=DbHelper.CreateConnection())using(var q=new SqlCommand("INSERT dbo.AuditLogs(UserId,Action,EntityType,EntityId,IpAddress,UserAgent) VALUES(@U,'APPLICATION_SETTING_UPDATED','ApplicationSetting',@I,@IP,@UA)",c)){q.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;q.Parameters.Add("@I",SqlDbType.NVarChar,50).Value=key;q.Parameters.Add("@IP",SqlDbType.NVarChar,45).Value=(object)SessionHelper.GetClientIpAddress()??DBNull.Value;q.Parameters.Add("@UA",SqlDbType.NVarChar,500).Value=(object)SessionHelper.GetUserAgent()??DBNull.Value;c.Open();q.ExecuteNonQuery();}}
  private void Message(string t,bool ok){litMessage.Text=Encode(t);pnlMessage.CssClass=ok?"alert alert-success":"alert alert-danger";pnlMessage.Visible=true;}
 }
}