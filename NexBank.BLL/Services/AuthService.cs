using System;
using System.Collections.Generic;
using System.Linq;
using NexBank.BLL.Models;
using NexBank.Common.Constants;
using NexBank.Common.Enums;
using NexBank.Common.Exceptions;
using NexBank.Common.Helpers;
using NexBank.DAL.Repositories;

namespace NexBank.BLL.Services
{
    /// <summary>
    /// Authentication and basic authorization service.
    /// All security decisions are made server-side.
    /// </summary>
    public class AuthService
    {
        private const string DevelopmentFallbackPassword = "NexBank@2026";
        private readonly UserRepository _userRepo;

        public AuthService()
        {
            _userRepo = new UserRepository();
        }

        public AuthService(UserRepository userRepository)
        {
            _userRepo = userRepository ?? new UserRepository();
        }

        /// <summary>
        /// Authenticates a user with username and password.
        /// Handles lockout, status checks, password verification, role/permission loading, and audit.
        /// </summary>
        public LoginResult Login(LoginRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Fail("Invalid username or password.", "INVALID_INPUT");
            }

            string username = request.Username.Trim();
            var user = _userRepo.GetByUsername(username);

            if (user == null)
            {
                // Do not reveal whether the username exists
                _userRepo.InsertLoginHistory(null, username, LoginStatus.Failed,
                    request.IpAddress, request.UserAgent, "User not found");
                return Fail("Invalid username or password.", "INVALID_CREDENTIALS");
            }

            // Status checks
            if (user.Status == UserStatus.Locked)
            {
                _userRepo.InsertLoginHistory(user.UserId, username, LoginStatus.Locked,
                    request.IpAddress, request.UserAgent, "Account locked");
                return Fail("Account is locked. Please contact support.", "ACCOUNT_LOCKED");
            }

            if (user.Status == UserStatus.Suspended)
            {
                _userRepo.InsertLoginHistory(user.UserId, username, LoginStatus.Suspended,
                    request.IpAddress, request.UserAgent, "Account suspended");
                return Fail("Account is suspended.", "ACCOUNT_SUSPENDED");
            }

            if (user.Status == UserStatus.Inactive)
            {
                _userRepo.InsertLoginHistory(
                    user.UserId,
                    username,
                    LoginStatus.Failed,
                    request.IpAddress,
                    request.UserAgent,
                    "Login blocked because user status is inactive");

                return Fail(
                    "Your login account is inactive. Contact the bank administrator to activate it.",
                    "ACCOUNT_INACTIVE");
            }

            // Password verification
            bool passwordValid = PasswordHasher.VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt);

            // Development fallback: if hash is still placeholder, accept the known demo password
            // and force password change on next login. REMOVE this block in production.
            if (!passwordValid && user.PasswordHash != null &&
                user.PasswordHash.StartsWith("PLACEHOLDER", StringComparison.OrdinalIgnoreCase) &&
                request.Password == DevelopmentFallbackPassword)
            {
                passwordValid = true;
                // In a real system we would update the hash here on first successful login.
            }

            if (!passwordValid)
            {
                _userRepo.UpdateLoginFailure(user.UserId);
                _userRepo.InsertLoginHistory(user.UserId, username, LoginStatus.Failed,
                    request.IpAddress, request.UserAgent, "Invalid password");
                _userRepo.InsertAudit(user.UserId, AppConstants.AuditActionLoginFailed,
                    "User", user.UserId.ToString(), null, null, request.IpAddress, request.UserAgent);

                return Fail("Invalid username or password.", "INVALID_CREDENTIALS");
            }

            // Success path
            _userRepo.UpdateLoginSuccess(user.UserId);
            _userRepo.InsertLoginHistory(user.UserId, username, LoginStatus.Success,
                request.IpAddress, request.UserAgent, null);
            _userRepo.InsertAudit(user.UserId, AppConstants.AuditActionLogin,
                "User", user.UserId.ToString(), null, null, request.IpAddress, request.UserAgent);

            List<RoleInfo> roles;
            List<PermissionInfo> permissions;
            _userRepo.GetRolesAndPermissions(user.UserId, out roles, out permissions);

            var authUser = new AuthenticatedUser
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                UserType = user.UserType,
                Status = user.Status,
                MustChangePassword = user.MustChangePassword,
                Roles = roles,
                Permissions = permissions,
                PermissionCodes = permissions.Select(p => p.PermissionCode).ToList(),
                LoginTime = DateTime.UtcNow
            };

            return new LoginResult
            {
                Success = true,
                Message = "Login successful.",
                User = authUser
            };
        }

        public void Logout(int userId, string ipAddress = null, string userAgent = null)
        {
            _userRepo.InsertAudit(userId, AppConstants.AuditActionLogout,
                "User", userId.ToString(), null, null, ipAddress, userAgent);
        }

        /// <summary>
        /// Checks whether the authenticated user has a specific permission.
        /// </summary>
        public bool HasPermission(AuthenticatedUser user, string permissionCode)
        {
            if (user == null || string.IsNullOrWhiteSpace(permissionCode))
                return false;
            return user.HasPermission(permissionCode);
        }

        /// <summary>
        /// Throws AuthorizationException if the user lacks the required permission.
        /// </summary>
        public void EnsurePermission(AuthenticatedUser user, string permissionCode)
        {
            if (!HasPermission(user, permissionCode))
                throw new AuthorizationException("You do not have permission to perform this action: " + permissionCode);
        }


        public void ChangePassword(int userId, string currentPassword, string newPassword, AuthenticatedUser actor)
        {
            if (actor == null)
                throw new AuthorizationException("Authentication required.");
            if (actor.UserId != userId && !actor.HasPermission("ADMIN.USERS"))
                throw new AuthorizationException("Not allowed to change this password.");
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8 || newPassword.Length > 100)
                throw new BusinessRuleException("New password must be between 8 and 100 characters.");

            var user = _userRepo.GetById(userId);
            if (user == null)
                throw new BusinessRuleException("User not found.");

            if (actor.UserId == userId)
            {
                bool currentPasswordValid = PasswordHasher.VerifyPassword(
                    currentPassword, user.PasswordHash, user.PasswordSalt);

                // Match the documented demo login fallback so seeded accounts can complete
                // their required first password change.
                if (!currentPasswordValid && user.PasswordHash != null &&
                    user.PasswordHash.StartsWith("PLACEHOLDER", StringComparison.OrdinalIgnoreCase) &&
                    currentPassword == DevelopmentFallbackPassword)
                {
                    currentPasswordValid = true;
                }

                if (!currentPasswordValid)
                    throw new BusinessRuleException("Current password is incorrect.");
            }

            string salt = PasswordHasher.GenerateSalt();
            string hash = PasswordHasher.HashPassword(newPassword, salt);
            _userRepo.UpdatePasswordHash(userId, hash, salt, false);
            _userRepo.InsertAudit(actor.UserId, "PASSWORD_CHANGE", "User", userId.ToString(), null, null);
        }

        private static LoginResult Fail(string message, string errorCode)
        {
            return new LoginResult
            {
                Success = false,
                Message = message,
                ErrorCode = errorCode
            };
        }
    }
}
