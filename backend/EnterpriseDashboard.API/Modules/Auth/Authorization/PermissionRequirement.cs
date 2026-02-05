using Microsoft.AspNetCore.Authorization;

namespace EnterpriseDashboard.API.Modules.Auth.Authorization
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string Permission { get; }
        public PermissionRequirement(string permission) => Permission = permission;
    }
}