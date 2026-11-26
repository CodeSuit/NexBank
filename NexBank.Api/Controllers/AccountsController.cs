using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using NexBank.BLL.Models;
using NexBank.BLL.Services;
using NexBank.DAL.Repositories;

namespace NexBank.Api.Controllers
{
    [RoutePrefix("api/accounts")]
    public class AccountsController : ApiController
    {
        private readonly AccountService _accountService = new AccountService();

        // Demo: resolve user from a simple header. Replace with real token validation filter.
        private AuthenticatedUser GetCurrentUser()
        {
            // In production: validate Bearer token / session and load AuthenticatedUser
            IEnumerable<string> values;
            if (Request.Headers.TryGetValues("X-Demo-UserId", out values))
            {
                int userId;
                if (int.TryParse(values.FirstOrDefault(), out userId))
                {
                    return new AuthenticatedUser
                    {
                        UserId = userId,
                        Username = "api-user",
                        PermissionCodes = new List<string>
                        {
                            "ACCT.VIEW_OWN", "ACCT.VIEW_BRANCH", "XFER.INITIATE", "XFER.VIEW_OWN"
                        }
                    };
                }
            }
            return null;
        }

        [HttpGet]
        [Route("")]
        public HttpResponseMessage GetMyAccounts([FromUri] int customerId = 1)
        {
            var user = GetCurrentUser();
            if (user == null)
                return Request.CreateResponse(HttpStatusCode.Unauthorized, new { Message = "Authentication required. Send X-Demo-UserId header for demo." });

            try
            {
                var accounts = _accountService.GetCustomerAccounts(customerId, user);
                var dto = accounts.Select(a => new
                {
                    a.AccountId,
                    a.AccountNumber,
                    AccountType = a.AccountType.ToString(),
                    Status = a.AccountStatus.ToString(),
                    a.CurrentBalance,
                    a.AvailableBalance,
                    a.CurrencyCode,
                    a.BranchCode
                });
                return Request.CreateResponse(HttpStatusCode.OK, dto);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new { Message = ex.Message });
            }
        }

        [HttpGet]
        [Route("{id:int}")]
        public HttpResponseMessage GetAccount(int id)
        {
            var user = GetCurrentUser();
            if (user == null)
                return Request.CreateResponse(HttpStatusCode.Unauthorized, new { Message = "Authentication required." });

            var account = _accountService.GetAccount(id);
            if (account == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, new { Message = "Account not found." });

            return Request.CreateResponse(HttpStatusCode.OK, new
            {
                account.AccountId,
                account.AccountNumber,
                AccountType = account.AccountType.ToString(),
                Status = account.AccountStatus.ToString(),
                account.CurrentBalance,
                account.AvailableBalance,
                account.CurrencyCode
            });
        }

        [HttpGet]
        [Route("{id:int}/transactions")]
        public HttpResponseMessage GetTransactions(int id, [FromUri] int max = 50)
        {
            var user = GetCurrentUser();
            if (user == null)
                return Request.CreateResponse(HttpStatusCode.Unauthorized, new { Message = "Authentication required." });

            try
            {
                var list = _accountService.GetTransactionHistory(id, user, max);
                var dto = list.Select(l => new
                {
                    l.LedgerEntryId,
                    l.TransactionReference,
                    l.EntryType,
                    l.Amount,
                    l.BalanceAfter,
                    l.TransactionType,
                    l.Narration,
                    l.PostedAt
                });
                return Request.CreateResponse(HttpStatusCode.OK, dto);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new { Message = ex.Message });
            }
        }
    }
}
