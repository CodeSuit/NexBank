using System;
using System.Collections.Generic;
using NexBank.Common.Enums;
using NexBank.DAL.Repositories;

namespace NexBank.BLL.Models
{
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
    }

    public class LoginResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public AuthenticatedUser User { get; set; }
    }

    public class AuthenticatedUser
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public UserType UserType { get; set; }
        public UserStatus Status { get; set; }
        public bool MustChangePassword { get; set; }
        public List<RoleInfo> Roles { get; set; }
        public List<PermissionInfo> Permissions { get; set; }
        public List<string> PermissionCodes { get; set; }
        public DateTime LoginTime { get; set; }

        public bool HasPermission(string permissionCode)
        {
            if (PermissionCodes == null) return false;
            return PermissionCodes.Contains(permissionCode);
        }

        public bool HasAnyRole(params string[] roleCodes)
        {
            if (Roles == null || roleCodes == null) return false;
            foreach (var role in Roles)
            {
                foreach (var code in roleCodes)
                {
                    if (string.Equals(role.RoleCode, code, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            return false;
        }
    }
}
