using System;
using System.Web;
using System.Web.UI;
using NexBank.BLL.Models;
using NexBank.BLL.Services;
using NexBank.Common.Exceptions;

namespace NexBank.Web
{
    /// <summary>
    /// Base page for all authenticated pages.
    /// Enforces authentication and optional permission checks server-side.
    /// </summary>
    public class BasePage : Page
    {
        private AuthenticatedUser _currentUser;
        private readonly AuthService _authService = new AuthService();

        protected override void OnInit(EventArgs e)
        {
            // Bind Web Forms view state to the authenticated server session.
            if (Context != null && Context.Session != null)
                ViewStateUserKey = Context.Session.SessionID;
            base.OnInit(e);
        }

        /// <summary>
        /// Currently authenticated user (null if not logged in).
        /// </summary>
        protected AuthenticatedUser CurrentUser
        {
            get
            {
                if (_currentUser == null)
                    _currentUser = SessionHelper.GetAuthenticatedUser();
                return _currentUser;
            }
        }

        /// <summary>
        /// Override in derived pages to require a specific permission.
        /// Return null or empty to only require authentication.
        /// </summary>
        protected virtual string RequiredPermission
        {
            get { return null; }
        }

        /// <summary>
        /// Override to require any of the listed permissions.
        /// </summary>
        protected virtual string[] RequiredAnyPermissions
        {
            get { return null; }
        }

        /// <summary>
        /// Optional role-based alternative for pages shared by designated role groups.
        /// Permission checks remain the default; use this only for explicitly role-scoped pages.
        /// </summary>
        protected virtual string[] RequiredAnyRoles
        {
            get { return null; }
        }

        protected override void OnPreInit(EventArgs e)
        {
            base.OnPreInit(e);

            // Allow public pages to skip (they should not inherit BasePage)
            if (!SessionHelper.IsAuthenticated() || CurrentUser == null)
            {
                SessionHelper.SignOut();
                string returnUrl = HttpUtility.UrlEncode(Request.RawUrl);
                Response.Redirect("~/Public/Login.aspx?returnUrl=" + returnUrl, true);
                return;
            }

            // Require the opaque per-login URL reference on every authenticated page.
            // It is only a session consistency marker; it never authenticates a request by itself.
            string expectedRef = SessionHelper.GetSessionReference();
            string suppliedRef = Request.QueryString["sid"];
            if (string.IsNullOrEmpty(expectedRef))
            {
                SessionHelper.SignOut();
                Response.Redirect("~/Public/Login.aspx", true);
                return;
            }
            if (!string.Equals(expectedRef, suppliedRef, StringComparison.Ordinal))
            {
                if (string.IsNullOrEmpty(suppliedRef))
                {
                    var query = HttpUtility.ParseQueryString(Request.Url.Query);
                    query["sid"] = expectedRef;
                    string target = Request.Url.AbsolutePath + "?" + query.ToString();
                    Response.Redirect(target, true);
                    return;
                }
                SessionHelper.SignOut();
                Response.Redirect("~/Public/Login.aspx?session=invalid", true);
                return;
            }

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            // Permission check
            if (!string.IsNullOrEmpty(RequiredPermission))
            {
                if (!CurrentUser.HasPermission(RequiredPermission) &&
                    !(IsAdminArea() && CurrentUser.HasAnyRole("APP_ADMIN", "SYS_ADMIN")))
                {
                    DenyAccess();
                    return;
                }
            }

            if (RequiredAnyPermissions != null && RequiredAnyPermissions.Length > 0)
            {
                bool hasAny = false;
                foreach (var p in RequiredAnyPermissions)
                {
                    if (CurrentUser.HasPermission(p))
                    {
                        hasAny = true;
                        break;
                    }
                }
                if (!hasAny && RequiredAnyRoles != null)
                {
                    foreach (var role in RequiredAnyRoles)
                    {
                        if (CurrentUser.HasAnyRole(role))
                        {
                            hasAny = true;
                            break;
                        }
                    }
                }
                if (!hasAny && !(IsAdminArea() && CurrentUser.HasAnyRole("APP_ADMIN", "SYS_ADMIN")))
                {
                    DenyAccess();
                    return;
                }
            }
        }

        protected void EnsurePermission(string permissionCode)
        {
            _authService.EnsurePermission(CurrentUser, permissionCode);
        }

        protected bool HasPermission(string permissionCode)
        {
            return CurrentUser != null && CurrentUser.HasPermission(permissionCode);
        }

        private bool IsAdminArea()
        {
            return GetType().Namespace != null &&
                   GetType().Namespace.StartsWith("NexBank.Web.Admin", StringComparison.Ordinal);
        }

        private void DenyAccess()
        {
            Response.Redirect("~/Error/AccessDenied.aspx", true);
        }

        protected string Encode(string value)
        {
            return string.IsNullOrEmpty(value) ? string.Empty : Server.HtmlEncode(value);
        }
    }
}
