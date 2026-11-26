using System;
using System.Data;
using System.Data.SqlClient;
using NexBank.Common.Constants;
using NexBank.DAL.Helpers;
namespace NexBank.Web.Admin
{
 public partial class Branches : BasePage
 {
  protected override string RequiredPermission { get { return PermissionCodes.AdminBranches; } }
  protected void Page_Load(object sender,EventArgs e){if(!IsPostBack){var m=Master as MasterPages.Main;if(m!=null)m.SetPageTitle("Branches");BindRows();}}
  protected void btnSearch_Click(object sender,EventArgs e){BindRows();}
  private void BindRows(){using(var c=DbHelper.CreateConnection())using(var q=new SqlCommand(@"SELECT b.BranchId,b.BranchCode,b.BranchName,r.RegionName,b.City,b.Phone,b.Email,b.IFSCCode,b.IsActive FROM dbo.Branches b INNER JOIN dbo.Regions r ON r.RegionId=b.RegionId WHERE (@S='' OR b.BranchCode LIKE @Like OR b.BranchName LIKE @Like OR b.City LIKE @Like OR b.IFSCCode LIKE @Like OR b.Email LIKE @Like) ORDER BY b.BranchName",c)){string s=txtSearch.Text.Trim();q.Parameters.Add("@S",SqlDbType.NVarChar,100).Value=s;q.Parameters.Add("@Like",SqlDbType.NVarChar,102).Value="%"+s+"%";var d=new DataTable();using(var a=new SqlDataAdapter(q))a.Fill(d);gv.DataSource=d;gv.DataBind();}}
  protected void gv_RowCommand(object s,System.Web.UI.WebControls.GridViewCommandEventArgs e){
   if(e.CommandName!="Toggle")return;int id;if(!int.TryParse(Convert.ToString(e.CommandArgument),out id))return;
   using(var c=DbHelper.CreateConnection()){
    c.Open();
    using(var check=new SqlCommand(@"SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.Employees WHERE BranchId=@Id AND EmploymentStatus=1)
      OR EXISTS(SELECT 1 FROM dbo.Accounts WHERE BranchId=@Id AND AccountStatus=1) THEN 1 ELSE 0 END",c)){
      check.Parameters.Add("@Id",SqlDbType.Int).Value=id;
      bool hasLive=Convert.ToInt32(check.ExecuteScalar())==1;
      if(hasLive){litMessage.Text="This branch has active employees or active accounts. Reassign/close them before deactivating the branch.";pnlMessage.CssClass="alert alert-warning";pnlMessage.Visible=true;return;}
    }
    using(var q=new SqlCommand("UPDATE dbo.Branches SET IsActive=CASE WHEN IsActive=1 THEN 0 ELSE 1 END,UpdatedAt=SYSUTCDATETIME(),UpdatedBy=@U WHERE BranchId=@Id",c)){
      q.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;q.Parameters.Add("@Id",SqlDbType.Int).Value=id;q.ExecuteNonQuery();
    }
   }
   Audit(id);BindRows();
  }
  private void Audit(int id){using(var c=DbHelper.CreateConnection())using(var q=new SqlCommand("INSERT dbo.AuditLogs(UserId,Action,EntityType,EntityId,IpAddress,UserAgent) VALUES(@U,'BRANCH_STATUS_CHANGED','Branch',@I,@IP,@UA)",c)){q.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;q.Parameters.Add("@I",SqlDbType.NVarChar,50).Value=id.ToString();q.Parameters.Add("@IP",SqlDbType.NVarChar,45).Value=(object)SessionHelper.GetClientIpAddress()??DBNull.Value;q.Parameters.Add("@UA",SqlDbType.NVarChar,500).Value=(object)SessionHelper.GetUserAgent()??DBNull.Value;c.Open();q.ExecuteNonQuery();}}
 }
}