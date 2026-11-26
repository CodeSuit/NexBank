using System;
using System.Data;
using System.Data.SqlClient;
using NexBank.DAL.Helpers;
namespace NexBank.Web.Employee
{
 public partial class Transactions : global::NexBank.Web.BasePage
 {
  protected void Page_Load(object sender,EventArgs e)
  {
   if(!IsPostBack){var m=Master as MasterPages.Main;if(m!=null)m.SetPageTitle("Branch transactions");BindRows();}
  }
  private void BindRows()
  {
   using(var c=DbHelper.CreateConnection())
   using(var q=new SqlCommand(@"SELECT TOP 300 l.PostedAt,a.AccountNumber,l.TransactionReference,l.TransactionType,l.EntryType,l.Amount,l.BalanceAfter,l.Narration
    FROM dbo.AccountLedger l JOIN dbo.Accounts a ON a.AccountId=l.AccountId
    JOIN dbo.Employees e ON e.BranchId=a.BranchId AND e.UserId=@U AND e.EmploymentStatus=1
    ORDER BY l.PostedAt DESC",c))
   {
    q.Parameters.Add("@U",SqlDbType.Int).Value=CurrentUser.UserId;var dt=new DataTable();using(var da=new SqlDataAdapter(q))da.Fill(dt);
    gvTransactions.DataSource=dt;gvTransactions.DataBind();
    if(dt.Rows.Count==0){litMessage.Text="No transactions exist for accounts in your branch.";pnlMessage.Visible=true;}
   }
  }
 }
}