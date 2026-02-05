using EnterpriseDashboard.API.Modules.Auth.DTOs;
using EnterpriseDashboard.API.Modules.Auth.Models;
using EnterpriseDashboard.API.Modules.Auth.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EnterpriseDashboard.API.Modules.Auth.Services;

public class AuthService
{
    //private readonly IUserRepository _users;
    private readonly TokenService _tokens;
    private readonly AuditService _audit;
    private readonly OtpService _otp;
    private readonly IConfiguration _config;

    public AuthService(/*I/*UserRepository users,*/ TokenService tokens, AuditService audit, OtpService otp, IConfiguration config)
    {
        /*_users = users;*/ _tokens = tokens; _audit = audit; _otp = otp;
        _config = config;
    }

    //public LoginResponse? Login(LoginRequest req)
    //{
    //    var user = _users.GetByEmail(req.Email);
    //    if (user is null || user.PasswordHash != req.Password) // replace with hasher later
    //    {
    //        _audit.Record("auth.login.failed", req.Email, "invalid_credentials");
    //        return null;
    //    }
    //    if (!user.Active)
    //    {
    //        _audit.Record("auth.login.failed", req.Email, "inactive_user");
    //        return null;
    //    }
    //    var (access, exp) = _tokens.CreateAccessToken(user);
    //    var refresh = _tokens.CreateRefreshToken();
    //    _audit.Record("auth.login.success", user.Email, "ok");
    //    return new LoginResponse
    //    {
    //        AccessToken = access,
    //        RefreshToken = refresh,
    //        ExpiresAt = exp,
    //        DisplayName = user.DisplayName,
    //        Roles = user.Roles,
    //        Permissions = user.Permissions
    //    };
    //}

    public LoginResponse? Login(LoginRequest req)
    {
        // Fetch from DB (simple query like your /me endpoint)
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        conn.Open();

        const string sql = @"
        SELECT TOP 1
            email,
            name,
            password_hash,
            password_salt,
            password_iterations
        FROM samp
        WHERE email = @email;
    ";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@email", req.Email);

        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        var email = r.GetString(0);
        var name = r.GetString(1);
        var hash = r.GetString(2);
        var salt = r.GetString(3);
        var iterations = r.GetInt32(4);

        // Validate password using simple static helper
        bool ok = SimplePasswordHasher.Verify(req.Password, hash, salt, iterations);
        if (!ok) return null;

        // success → return LoginResponse
        return new LoginResponse
        {
            Email = email,
            Name = name,
            AccessToken = null,   // Add token later if needed
        };
    }

    // -------------------- NEW: REGISTER (UPSERT) --------------------
    public bool Register(RegisterRequest req)
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        conn.Open();

        // Hash password -> store hash/salt/iterations
        var (hash, salt, iterations) = SimplePasswordHasher.Hash(req.Password);

        const string sql = @"
IF EXISTS (SELECT 1 FROM samp WHERE email = @email)
BEGIN
    UPDATE samp
    SET
        name = @name,
        password_hash = @hash,
        password_salt = @salt,
        password_iterations = @iterations
    WHERE email = @email;
END
ELSE
BEGIN
    INSERT INTO samp (email, name, password_hash, password_salt, password_iterations)
    VALUES (@email, @name, @hash, @salt, @iterations);
END
";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@email", req.Email);
        cmd.Parameters.AddWithValue("@name", req.Name);
        cmd.Parameters.AddWithValue("@hash", hash);
        cmd.Parameters.AddWithValue("@salt", salt);
        cmd.Parameters.AddWithValue("@iterations", iterations);

        var rows = cmd.ExecuteNonQuery();

        // Optional audit - consistent with your style
        _audit.Record("auth.register", req.Email, "upsert");

        return rows > 0;
    }
    // ---------------------------------------------------------------

    public bool RequestPasswordReset(string email) => _otp.Issue(email);
    public bool VerifyOtpAndReset(string email, string otp, string newPwd) => _otp.VerifyAndSet(email, otp, newPwd);
}