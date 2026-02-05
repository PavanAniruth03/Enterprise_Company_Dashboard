using EnterpriseDashboard.API.Modules.Auth.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace EnterpriseDashboard.API.Modules.Auth.Repositories;

public class MockUserRepository : IUserRepository
{
    private readonly List<User> _users;

    public MockUserRepository()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "MockData", "users.json");
        _users = File.Exists(path)
            ? JsonSerializer.Deserialize<List<User>>(File.ReadAllText(path)) ?? new()
            : Seed();
    }

    public User? GetByEmail(string email) => _users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    public void Update(User user) { /* no-op for mock, could persist to file */ }

    private static List<User> Seed() => new()
    {
        new User {
            Id = Guid.NewGuid(),
            Email = "admin@ecd.local",
            PasswordHash = "admin@123", // plain for mock only; replace with hash
            DisplayName = "System Admin",
            Roles = new() {"Admin"},
            Permissions = new() {
                "employee.read","employee.write","leave.approve","ticket.manage","appraisal.manage","admin.master.manage"
            }
        },
        new User {
            Id = Guid.NewGuid(),
            Email = "manager@ecd.local",
            PasswordHash = "manager@123",
            DisplayName="Project Manager",
            Roles = new() {"Manager"},
            Permissions = new() {"employee.read","leave.approve","task.assign"}
        },
        new User {
            Id = Guid.NewGuid(),
            Email = "employee@ecd.local",
            PasswordHash = "employee@123",
            DisplayName="Employee One",
            Roles = new() {"Employee"},
            Permissions = new() {"employee.read","leave.apply","ticket.raise"}
        }
    };
}