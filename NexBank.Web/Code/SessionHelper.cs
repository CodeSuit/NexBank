using System;
using System.Web;
using System.Web.Security;
using NexBank.BLL.Models;

namespace NexBank.Web
{
    /// <summary>
    /// Session and Forms Authentication helper.
    /// Never rely on client-side checks for security.
    /// </summary>
    public static class SessionHelper
    {
        private const string SessionUserKey = "NexBank_AuthenticatedUser";
        private const string SessionReferenceKey = "NexBank_UrlSessionReference";

        public static void SetAuthenticatedUser(AuthenticatedUser user)
        {
            if (HttpContext.Current == null || user == null)
                return;

            // Rotate an opaque per-login reference. This is NOT an authentication credential;
            // the authenticated ASP.NET session and secure cookies remain authoritative.
            HttpContext.Current.Session[SessionReferenceKey] =
                Guid.NewGuid().ToString("N").ToLowerInvariant();
            HttpContext.Current.Session[SessionUserKey] = user;

            // Forms authentication ticket (cookie)
            var ticket = new FormsAuthenticationTicket(
                1,
                user.Username,
                DateTime.Now,
                DateTime.Now.AddMinutes(30),
                false,
                user.UserId.ToString(),
                FormsAuthentication.FormsCookiePath);

            string encrypted = FormsAuthentication.Encrypt(ticket);
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encrypted)
            {
                HttpOnly = true,
                Secure = HttpContext.Current.Request.IsSecureConnection // true when HTTPS
            };
            HttpContext.Current.Response.Cookies.Add(cookie);
        }

        public static string GetSessionReference()
        {
            if (HttpContext.Current == null || HttpContext.Current.Session == null)
                return null;
            return HttpContext.Current.Session[SessionReferenceKey] as string;
        }

        public static AuthenticatedUser GetAuthenticatedUser()
        {
            if (HttpContext.Current == null || HttpContext.Current.Session == null)
                return null;

            return HttpContext.Current.Session[SessionUserKey] as AuthenticatedUser;
        }

        public static bool IsAuthenticated()
        {
            var user = GetAuthenticatedUser();
            return user != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity.IsAuthenticated;
        }

        public static void SignOut()
        {
            if (HttpContext.Current == null)
                return;

            HttpContext.Current.Session.Clear();
            HttpContext.Current.Session.Abandon();
            FormsAuthentication.SignOut();

            // Expire the cookie
            if (HttpContext.Current.Request.Cookies[FormsAuthentication.FormsCookieName] != null)
            {
                var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, "")
                {
                    Expires = DateTime.Now.AddYears(-1)
                };
                HttpContext.Current.Response.Cookies.Add(cookie);
            }
        }

        public static string GetClientIpAddress()
        {
            if (HttpContext.Current == null || HttpContext.Current.Request == null)
                return null;

            string ip = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (!string.IsNullOrEmpty(ip))
            {
                string[] addresses = ip.Split(',');
                if (addresses.Length > 0)
                    return addresses[0].Trim();
            }
            return HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
        }

        public static string GetUserAgent()
        {
            if (HttpContext.Current == null || HttpContext.Current.Request == null)
                return null;
            return HttpContext.Current.Request.UserAgent;
        }
    }
}
