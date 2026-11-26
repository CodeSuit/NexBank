using System;
using System.Data;
using System.Data.SqlClient;
using NexBank.Common.Constants;
using NexBank.DAL.Helpers;
namespace NexBank.Web.Admin
{
 public partial class Departments : BasePage
 {
  protected override string RequiredPermission { get { return PermissionCodes.AdminDepartments; } }
  protected void Page_Load(object sender, EventArgs e) { if(!IsPostBack){ var m=Master as MasterPages.Main; if(m!=null)m.SetPageTitle("Departments"); BindRows(); } }
  private void BindRows(){ using(var c=DbHelper.CreateConnection()) using(var a=new SqlDataAdapter("SELECT DepartmentId,DepartmentCode,DepartmentName,Description,IsActive FROM dbo.Departments ORDER BY DepartmentName",c)){var d=new DataTable();a.Fill(d);gv.DataSource=d;gv.DataBind();}}
  protected void btnAdd_Click(object sender,EventArgs e){ string code=txtCode.Text.Trim(), name=txtName.Text.Trim(); if(code.Length==0||name.Length==0){Message("Department code and name are required.",false);return;}
   try{using(var c=DbHelper.CreateConnection())using(var q=new SqlCommand("INSERT dbo.Departments(DepartmentCode,DepartmentName,Description) VALUES(@Code,@Name,@Description)",c)){q.Parameters.Add("@Code",SqlDbType.NVarChar,20).Value=code;q.Parameters.Add("@Name",SqlDbType.NVarChar,100).Value=name;q.Parameters.Add("@Description",SqlDbType.NVarChar,300).Value=(object)txtDescription.Text.Trim()??DBNull.Value;c.Open();q.ExecuteNonQuery();} Audit("DEPARTMENT_CREATED","Department",code);txtCode.Text=txtName.Text=txtDescription.Text="";BindRows();Message("Department created.",true);}catch(SqlException){Message("Could not create department. Check that the code is unique and database constraints are satisfied.",false);}}
  protected void gv_RowCommand(object s,System.Web.UI.WebControls.GridViewCommandEventArgs e){if(e.CommandName!="Toggle")return;int id;if(!int.TryParse(Convert.ToString(e.CommandArgument),out id))return;using(var c=DbHelper.CreateConnection())using(var q=new SqlCommand("UPDATE dbo.Departments SET IsActive=CASE WHEN IsActive=1 THEN 0 ELSE 1 END WHERE DepartmentId=@Id",c)){q.Parameters.Add("@Id",SqlDbType.Int).Value=id;c.Open();q.ExecuteNonQuery();}Audit("DEPARTMENT_STATUS_CHANGED","Department",id.ToString());BindRows();}
  private void Audit(string action,string type,string id){using(var c=DbHelper.CreateConnection())using(var q=new SqlCommand("INSERT dbo.AuditLogs(UserId,Action,EntityType,EntityId,IpAddress,UserAgent) VALUES(@U,@A,@T,@I,@IP,@UA)",c)){q.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;q.Parameters.Add("@A",SqlDbType.NVarChar,100).Value=action;q.Parameters.Add("@T",SqlDbType.NVarChar,50).Value=type;q.Parameters.Add("@I",SqlDbType.NVarChar,50).Value=id;q.Parameters.Add("@IP",SqlDbType.NVarChar,45).Value=(object)SessionHelper.GetClientIpAddress()??DBNull.Value;q.Parameters.Add("@UA",SqlDbType.NVarChar,500).Value=(object)SessionHelper.GetUserAgent()??DBNull.Value;c.Open();q.ExecuteNonQuery();}}
  private void Message(string t,bool ok){litMessage.Text=Encode(t);pnlMessage.CssClass=ok?"alert alert-success":"alert alert-danger";pnlMessage.Visible=true;}
 }
}