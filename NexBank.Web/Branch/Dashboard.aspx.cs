using System;
using System.Data;
using System.Data.SqlClient;
using NexBank.DAL.Helpers;
namespace NexBank.Web.Branch
{
 public partial class Dashboard : BasePage
 {
  protected void Page_Load(object sender,EventArgs e)
  {
   if(!CurrentUser.HasAnyRole("BRANCH_MGR"))
   {
    Response.Redirect("~/Error/AccessDenied.aspx",true);
    return;
   }
   if(!IsPostBack){var m=Master as MasterPages.Main;if(m!=null)m.SetPageTitle("Branch dashboard");BindSummary();}
  }
  private void BindSummary()
  {
   using(var c=DbHelper.CreateConnection())
   using(var q=new SqlCommand(@"SELECT b.BranchName,
    (SELECT COUNT(*) FROM dbo.Customers cu WHERE cu.BranchId=b.BranchId AND cu.CustomerStatus=1) Customers,
    (SELECT COUNT(*) FROM dbo.Accounts a WHERE a.BranchId=b.BranchId AND a.AccountStatus=1) ActiveAccounts,
    (SELECT COUNT(*) FROM dbo.ApprovalRequests ar WHERE ar.BranchId=b.BranchId AND ar.CurrentStatus=0) PendingApprovals,
    (SELECT ISNULL(SUM(a.CurrentBalance),0) FROM dbo.Accounts a WHERE a.BranchId=b.BranchId AND a.AccountStatus=1) Deposits
    FROM dbo.Branches b JOIN dbo.Employees e ON e.BranchId=b.BranchId AND e.UserId=@U AND e.EmploymentStatus=1 WHERE b.IsActive=1",c))
   {
    q.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;c.Open();using(var r=q.ExecuteReader())
    {if(!r.Read()){pnlMessage.Visible=true;litMessage.Text="Your employee profile is not assigned to an active branch.";return;}
     litBranchName.Text=Server.HtmlEncode(Convert.ToString(r["BranchName"]));
     litCustomers.Text=Convert.ToInt32(r["Customers"]).ToString("N0");litAccounts.Text=Convert.ToInt32(r["ActiveAccounts"]).ToString("N0");
     litPending.Text=Convert.ToInt32(r["PendingApprovals"]).ToString("N0");litDeposits.Text=Convert.ToDecimal(r["Deposits"]).ToString("N2");
    }
   }
  }
 }
}