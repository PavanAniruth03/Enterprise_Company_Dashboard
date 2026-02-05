using System;
using System.Collections.Generic;

namespace EnterpriseDashboard.API.Modules.Auth.Models;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";   // mock hashing today
    public string DisplayName { get; set; } = "";
    public bool Active { get; set; } = true;
    public List<string> Roles { get; set; } = new(); // ["Employee","Manager",...]
    public List<string> Permissions { get; set; } = new(); // ["employee.read","leave.approve",...]
}