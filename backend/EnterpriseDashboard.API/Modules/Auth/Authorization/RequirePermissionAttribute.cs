using Microsoft.AspNetCore.Authorization;

namespace EnterpriseDashboard.API.Modules.Auth.Authorization;

public class RequirePermissionAttribute : AuthorizeAttribute
{
    public RequirePermissionAttribute(string permission)
    {
        Policy = $"perm:{permission}";
    }
}