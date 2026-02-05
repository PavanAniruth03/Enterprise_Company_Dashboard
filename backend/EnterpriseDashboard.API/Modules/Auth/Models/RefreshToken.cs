using System;

namespace EnterpriseDashboard.API.Modules.Auth.Models;

public class RefreshToken
{
    public string Token { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public bool Revoked { get; set; }
}