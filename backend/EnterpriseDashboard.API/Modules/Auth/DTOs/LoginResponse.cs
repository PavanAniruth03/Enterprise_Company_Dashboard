using System;
using System.Collections.Generic;
using System.Linq;

namespace EnterpriseDashboard.API.Modules.Auth.DTOs;

public class LoginResponse
{

    public string Email { get; set; } = default!;
    public string Name { get; set; } = default!;

    public string AccessToken { get; set; } = "";
    public string RefreshToken { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public string DisplayName { get; set; } = "";
    public IEnumerable<string> Roles { get; set; } = Enumerable.Empty<string>();
    public IEnumerable<string> Permissions { get; set; } = Enumerable.Empty<string>();
}