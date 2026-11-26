using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using NexBank.DAL.Helpers;

namespace NexBank.Web.Employee
{
 public partial class Complaints : global::NexBank.Web.BasePage
    {
  private int BranchId
  {
   get { using(var c=DbHelper.CreateConnection()) using(var q=new SqlCommand("SELECT BranchId FROM dbo.Employees WHERE UserId=@U AND EmploymentStatus=1",c)){q.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;c.Open();object v=q.ExecuteScalar();return v==null||v==DBNull.Value?0:Convert.ToInt32(v);} }
  }
  protected void Page_Load(object sender,EventArgs e)
  {
   if(!CurrentUser.HasAnyRole("CSE","BRANCH_MGR")){Response.Redirect("~/Error/AccessDenied.aspx",true);return;}
   if(!IsPostBack){var m=Master as MasterPages.Main;if(m!=null)m.SetPageTitle("Customer complaints");lblWorkflow.Text=CurrentUser.HasAnyRole("BRANCH_MGR")?"Branch Manager queue: complaints forwarded by CSE":"CSE queue: new complaints awaiting review";BindQueue();}
  }
  protected void btnRefresh_Click(object sender,EventArgs e){BindQueue();}
  protected void gvComplaints_RowDataBound(object sender,GridViewRowEventArgs e)
  {
   if(e.Row.RowType!=DataControlRowType.DataRow)return;
   var forward=e.Row.FindControl("btnForward") as LinkButton;
   var resolve=e.Row.FindControl("btnResolve") as LinkButton;
   if(forward!=null)forward.Visible=CurrentUser.HasAnyRole("CSE");
   if(resolve!=null)resolve.Visible=CurrentUser.HasAnyRole("BRANCH_MGR");
   var remarks=e.Row.FindControl("txtResolution") as TextBox;
   if(remarks!=null)remarks.Visible=CurrentUser.HasAnyRole("BRANCH_MGR");
  }
  protected void gvComplaints_RowCommand(object sender,GridViewCommandEventArgs e)
  {
   int id;if(!int.TryParse(Convert.ToString(e.CommandArgument),out id))return;
   try
   {
    if(e.CommandName=="ForwardToBM")
    {
     if(!CurrentUser.HasAnyRole("CSE"))throw new InvalidOperationException("Only CSE can forward new complaints.");
     ForwardToBranchManager(id);
     Message("Complaint forwarded to your Branch Manager.",true);
    }
    else if(e.CommandName=="Resolve")
    {
     if(!CurrentUser.HasAnyRole("BRANCH_MGR"))throw new InvalidOperationException("Only the Branch Manager can resolve forwarded complaints.");
     var row=((Control)e.CommandSource).NamingContainer as GridViewRow;
     var box=row==null?null:row.FindControl("txtResolution") as TextBox;
     string remarks=box==null?"":box.Text.Trim();
     if(remarks.Length<5)throw new InvalidOperationException("Enter resolution remarks (at least 5 characters).");
     ResolveComplaint(id,remarks);
     Message("Complaint marked as resolved.",true);
    }
    BindQueue();
   }
   catch(InvalidOperationException ex){Message(ex.Message,false);}
   catch(Exception ex){System.Diagnostics.Trace.TraceError("Complaint workflow failed. User={0}, Complaint={1}, Error={2}",CurrentUser.UserId,id,ex);Message("The complaint action failed. No changes were committed.",false);}
  }
  private void ForwardToBranchManager(int id)
  {
   int branch=BranchId;if(branch==0)throw new InvalidOperationException("Your employee profile has no active branch.");
   using(var c=DbHelper.CreateConnection()){c.Open();using(var tx=c.BeginTransaction(IsolationLevel.Serializable))
   {
    int bm;using(var q=new SqlCommand(@"SELECT TOP 1 e.UserId FROM dbo.Employees e JOIN dbo.UserRoles ur ON ur.UserId=e.UserId AND ur.IsActive=1 JOIN dbo.Roles r ON r.RoleId=ur.RoleId AND r.RoleCode='BRANCH_MGR' WHERE e.BranchId=@B AND e.EmploymentStatus=1 ORDER BY e.EmployeeId",c,tx)){q.Parameters.Add("@B",SqlDbType.Int).Value=branch;object v=q.ExecuteScalar();if(v==null)throw new InvalidOperationException("No active Branch Manager is assigned to your branch.");bm=Convert.ToInt32(v);}
    int changed;using(var q=new SqlCommand("UPDATE dbo.Complaints SET Status=1,AssignedTo=@BM WHERE ComplaintId=@I AND BranchId=@B AND Status=0",c,tx)){q.Parameters.Add("@BM",SqlDbType.Int).Value=bm;q.Parameters.Add("@I",SqlDbType.Int).Value=id;q.Parameters.Add("@B",SqlDbType.Int).Value=branch;changed=q.ExecuteNonQuery();}
    if(changed!=1)throw new InvalidOperationException("Complaint is not in your branch's new-complaint queue.");
    History(c,tx,id,"CSE_FORWARDED_TO_BM","Forwarded by CSE to Branch Manager",0,1);
    Audit(c,tx,"COMPLAINT_FORWARDED",id,"CSE forwarded complaint to BM");
    tx.Commit();
   }}
  }
  private void ResolveComplaint(int id,string remarks)
  {
   int branch=BranchId;if(branch==0)throw new InvalidOperationException("Your employee profile has no active branch.");
   using(var c=DbHelper.CreateConnection()){c.Open();using(var tx=c.BeginTransaction())
   {
    using(var q=new SqlCommand("UPDATE dbo.Complaints SET Status=2,ResolvedAt=SYSUTCDATETIME(),ResolutionRemarks=@R WHERE ComplaintId=@I AND BranchId=@B AND AssignedTo=@U AND Status=1",c,tx))
    {q.Parameters.Add("@R",SqlDbType.NVarChar,1000).Value=remarks;q.Parameters.Add("@I",SqlDbType.Int).Value=id;q.Parameters.Add("@B",SqlDbType.Int).Value=branch;q.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;if(q.ExecuteNonQuery()!=1)throw new InvalidOperationException("Complaint is not assigned to you or is no longer awaiting resolution.");}
    History(c,tx,id,"BM_RESOLVED",remarks,1,2);Audit(c,tx,"COMPLAINT_RESOLVED",id,remarks);tx.Commit();
   }}
  }
  private void History(SqlConnection c,SqlTransaction tx,int id,string action,string remarks,int oldStatus,int newStatus)
  {using(var q=new SqlCommand("INSERT dbo.ComplaintHistory(ComplaintId,ChangedBy,Action,Remarks,OldStatus,NewStatus) VALUES(@I,@U,@A,@R,@O,@N)",c,tx)){q.Parameters.Add("@I",SqlDbType.Int).Value=id;q.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;q.Parameters.Add("@A",SqlDbType.NVarChar,50).Value=action;q.Parameters.Add("@R",SqlDbType.NVarChar,1000).Value=remarks;q.Parameters.Add("@O",SqlDbType.TinyInt).Value=oldStatus;q.Parameters.Add("@N",SqlDbType.TinyInt).Value=newStatus;q.ExecuteNonQuery();}}
  private void Audit(SqlConnection c,SqlTransaction tx,string action,int id,string value)
  {using(var q=new SqlCommand("INSERT dbo.AuditLogs(UserId,Action,EntityType,EntityId,NewValues) VALUES(@U,@A,'Complaint',@I,@V)",c,tx)){q.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;q.Parameters.Add("@A",SqlDbType.NVarChar,100).Value=action;q.Parameters.Add("@I",SqlDbType.NVarChar,50).Value=id.ToString();q.Parameters.Add("@V",SqlDbType.NVarChar,-1).Value=value;q.ExecuteNonQuery();}}
  private void BindQueue()
  {
   int branch=BranchId;if(branch==0){gvComplaints.DataSource=null;gvComplaints.DataBind();Message("No active branch is assigned to your employee profile.",false);return;}
   string filter=CurrentUser.HasAnyRole("BRANCH_MGR")?"c.Status=1 AND c.AssignedTo=@U":"c.Status=0";
   using(var c=DbHelper.CreateConnection())using(var q=new SqlCommand(@"SELECT c.ComplaintId,c.ComplaintNumber,c.Subject,c.Description,c.CreatedAt,
    CASE c.Priority WHEN 1 THEN 'High' WHEN 2 THEN 'Medium' ELSE 'Low' END PriorityText,
    CASE c.Status WHEN 0 THEN 'Awaiting CSE' WHEN 1 THEN 'Awaiting BM' ELSE 'Resolved' END StatusText,
    LTRIM(RTRIM(ISNULL(cu.FirstName,'')+' '+ISNULL(cu.LastName,''))) CustomerName
    FROM dbo.Complaints c JOIN dbo.Customers cu ON cu.CustomerId=c.CustomerId
    WHERE c.BranchId=@B AND "+filter+" ORDER BY CASE c.Priority WHEN 1 THEN 0 WHEN 2 THEN 1 ELSE 2 END,c.CreatedAt",c))
   {q.Parameters.Add("@B",SqlDbType.Int).Value=branch;q.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;var dt=new DataTable();using(var da=new SqlDataAdapter(q))da.Fill(dt);gvComplaints.DataSource=dt;gvComplaints.DataBind();}
  }
  private void Message(string t,bool ok){litMessage.Text=Encode(t);pnlMessage.CssClass=ok?"alert alert-success":"alert alert-danger";pnlMessage.Visible=true;}
 }
}