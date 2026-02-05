using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Concurrent;

namespace EnterpriseDashboard.API.Modules.Auth.Services;

public class OtpService
{
    private readonly IConfiguration _config;
    private readonly ConcurrentDictionary<string, (string otp, DateTime exp)> _otps = new();

    public OtpService(IConfiguration config)
    {
        _config = config;
    }

    private bool UserExists(string email)
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        conn.Open();

        const string sql = @"SELECT 1 FROM samp WHERE email = @email;";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@email", email);

        var result = cmd.ExecuteScalar();
        return result != null;
    }

    public bool Issue(string email)
    {
        if (!UserExists(email)) return false;

        var otp = Random.Shared.Next(100000, 999999).ToString();
        _otps[email.ToLower()] = (otp, DateTime.UtcNow.AddMinutes(10));

        Console.WriteLine($"[MOCK OTP] {email} → {otp}");
        return true;
    }

    public bool VerifyAndSet(string email, string otp, string newPwd)
    {
        var key = email.ToLower();

        if (!_otps.TryGetValue(key, out var tuple)) return false;
        if (tuple.exp < DateTime.UtcNow || tuple.otp != otp) return false;

        // Hash new password
        var (hash, salt, iterations) = SimplePasswordHasher.Hash(newPwd);

        // Update DB
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        conn.Open();

        const string sql = @"
UPDATE samp
SET
    password_hash = @hash,
    password_salt = @salt,
    password_iterations = @iterations
WHERE email = @email;
";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@hash", hash);
        cmd.Parameters.AddWithValue("@salt", salt);
        cmd.Parameters.AddWithValue("@iterations", iterations);
        cmd.Parameters.AddWithValue("@email", email);

        var rows = cmd.ExecuteNonQuery();

        if (rows > 0)
            _otps.TryRemove(key, out _);

        return rows > 0;
    }
}