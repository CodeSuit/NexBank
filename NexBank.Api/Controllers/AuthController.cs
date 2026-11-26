using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using NexBank.BLL.Models;
using NexBank.BLL.Services;

namespace NexBank.Api.Controllers
{
    /// <summary>
    /// ASP.NET Web API Auth controller (.NET Framework 4.8.1 compatible).
    /// </summary>
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        private readonly AuthService _authService = new AuthService();

        public class LoginApiRequest
        {
            public string Username { get; set; }
            public string Password { get; set; }
        }

        public class LoginApiResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public string ErrorCode { get; set; }
            public int? UserId { get; set; }
            public string Username { get; set; }
            public string UserType { get; set; }
            public string[] Roles { get; set; }
            public string[] Permissions { get; set; }
            // In production use a proper token (JWT or opaque token stored server-side)
            public string Token { get; set; }
        }

        [HttpPost]
        [Route("login")]
        [AllowAnonymous]
        public HttpResponseMessage Login([FromBody] LoginApiRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new LoginApiResponse
                {
                    Success = false,
                    Message = "Username and password are required.",
                    ErrorCode = "INVALID_INPUT"
                });
            }

            var result = _authService.Login(new LoginRequest
            {
                Username = request.Username.Trim(),
                Password = request.Password,
                IpAddress = GetClientIp(),
                UserAgent = Request.Headers.UserAgent != null ? Request.Headers.UserAgent.ToString() : null
            });

            if (!result.Success)
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, new LoginApiResponse
                {
                    Success = false,
                    Message = result.Message,
                    ErrorCode = result.ErrorCode
                });
            }

            var roles = result.User.Roles != null
                ? result.User.Roles.ConvertAll(r => r.RoleCode).ToArray()
                : new string[0];
            var perms = result.User.PermissionCodes != null
                ? result.User.PermissionCodes.ToArray()
                : new string[0];

            // Demo token – replace with real signed token / session store in production
            string token = Convert.ToBase64String(
                System.Text.Encoding.UTF8.GetBytes(result.User.UserId + "|" + result.User.Username + "|" + Guid.NewGuid()));

            return Request.CreateResponse(HttpStatusCode.OK, new LoginApiResponse
            {
                Success = true,
                Message = "Login successful.",
                UserId = result.User.UserId,
                Username = result.User.Username,
                UserType = result.User.UserType.ToString(),
                Roles = roles,
                Permissions = perms,
                Token = token
            });
        }

        [HttpPost]
        [Route("logout")]
        public HttpResponseMessage Logout()
        {
            // Full implementation would invalidate the token/server session
            return Request.CreateResponse(HttpStatusCode.OK, new { Success = true, Message = "Logged out." });
        }

        private string GetClientIp()
        {
            if (Request.Properties.ContainsKey("MS_HttpContext"))
            {
                var ctx = Request.Properties["MS_HttpContext"] as System.Web.HttpContextWrapper;
                if (ctx != null)
                    return ctx.Request.UserHostAddress;
            }
            return null;
        }
    }
}
