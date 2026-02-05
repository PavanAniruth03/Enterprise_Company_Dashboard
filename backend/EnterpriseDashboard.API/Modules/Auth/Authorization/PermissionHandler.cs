using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;

namespace EnterpriseDashboard.API.Modules.Auth.Authorization
{
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            var has = context.User.Claims.Any(c => c.Type == "perm" && c.Value == requirement.Permission);
            if (has)
                context.Succeed(requirement);   // IMPORTANT: use the same requirement instance
            return Task.CompletedTask;
        }
    }
}