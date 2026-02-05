using EnterpriseDashboard.API.Modules.Auth.Models;

namespace EnterpriseDashboard.API.Modules.Auth.Repositories;

public interface IUserRepository
{
    User? GetByEmail(string email);
    void Update(User user);
    // For audit: record role/permission changes (mock today)
}