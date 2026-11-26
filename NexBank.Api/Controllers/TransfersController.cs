using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using NexBank.BLL.Models;
using NexBank.BLL.Services;
using NexBank.Common.Exceptions;

namespace NexBank.Api.Controllers
{
    [RoutePrefix("api/transfers")]
    public class TransfersController : ApiController
    {
        private readonly TransferService _transferService = new TransferService();

        public class TransferRequestDto
        {
            public string FromAccountNumber { get; set; }
            public string ToAccountNumber { get; set; }
            public decimal Amount { get; set; }
            public string Narration { get; set; }
            public string IdempotencyKey { get; set; }
        }

        private AuthenticatedUser GetCurrentUser()
        {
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
                        PermissionCodes = new List<string> { "XFER.INITIATE", "XFER.VIEW_OWN", "ACCT.VIEW_OWN" }
                    };
                }
            }
            return null;
        }

        [HttpPost]
        [Route("")]
        public HttpResponseMessage CreateTransfer([FromBody] TransferRequestDto request)
        {
            var user = GetCurrentUser();
            if (user == null)
                return Request.CreateResponse(HttpStatusCode.Unauthorized, new { Message = "Authentication required. Send X-Demo-UserId header." });

            if (request == null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, new { Message = "Request body required." });

            try
            {
                string key = string.IsNullOrWhiteSpace(request.IdempotencyKey)
                    ? Guid.NewGuid().ToString("N")
                    : request.IdempotencyKey;

                var result = _transferService.InitiateInternalTransfer(
                    request.FromAccountNumber,
                    request.ToAccountNumber,
                    request.Amount,
                    request.Narration,
                    key,
                    user);

                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    result.Success,
                    result.RequiresApproval,
                    result.TransferId,
                    result.TransferReference,
                    result.ApprovalReference,
                    result.Message
                });
            }
            catch (InsufficientBalanceException)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new { Message = "Insufficient balance.", ErrorCode = "INSUFFICIENT_BALANCE" });
            }
            catch (BusinessRuleException ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new { Message = ex.Message, ErrorCode = ex.ErrorCode });
            }
            catch (AuthorizationException ex)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, new { Message = ex.Message });
            }
            catch (Exception)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { Message = "Transfer failed." });
            }
        }
    }
}
