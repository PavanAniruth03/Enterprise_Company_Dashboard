using EnterpriseDashboard.API.Modules.Auth.DTOs;
using EnterpriseDashboard.API.Modules.Auth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace EnterpriseDashboard.API.Modules.Auth.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    public AuthController(AuthService auth) { _auth = auth; }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        var res = _auth.Register(req);
        return Ok(res);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
    {
        var res = _auth.Login(request);
        if (res is null) return Unauthorized(new { message = "Invalid credentials" });
        return Ok(res);
    }


    [HttpPost("refresh")]
    [AllowAnonymous]
    public ActionResult<LoginResponse> Refresh([FromBody] RefreshRequest req)
    {
        // For mock, simply reject unknown tokens or issue fresh based on /me (not secure).
        return Unauthorized(new { message = "Refresh mock not implemented yet" });
    }

 

[HttpGet("me")]
[AllowAnonymous]
public async Task<ActionResult<object>> Me([FromQuery] string email)
{
    if (string.IsNullOrWhiteSpace(email))
        return BadRequest(new { message = "Email is required. Pass it as ?email=someone@domain.com" });

    // Get connection string without changing constructor
    var config = HttpContext.RequestServices.GetRequiredService<IConfiguration>();
    var cs = config.GetConnectionString("DefaultConnection");

    const string sql = @"
        SELECT TOP (1) [name]
        FROM [samp]
        WHERE [email] = @email;
    ";

    await using var conn = new SqlConnection(cs);
    await conn.OpenAsync();

    await using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@email", email);

    var result = await cmd.ExecuteScalarAsync();

    if (result is null || result == DBNull.Value)
        return NotFound(new { message = "User not found." });

    return Ok(new
    {
        email,
        name = result.ToString()
    });
}

[HttpPost("request-reset")]
    [AllowAnonymous]
    public IActionResult RequestReset([FromBody] PasswordResetRequest req)
    {
        var ok = _auth.RequestPasswordReset(req.Email);
        return ok ? Ok(new { message = "OTP sent (mock). Check console." }) : NotFound(new { message = "User not found" });
    }

    [HttpPost("verify-reset")]
    [AllowAnonymous]
    public IActionResult VerifyReset([FromBody] VerifyResetOtpRequest req)
    {
        var ok = _auth.VerifyOtpAndReset(req.Email, req.Otp, req.NewPassword);
        return ok ? Ok(new { message = "Password reset successful" }) : BadRequest(new { message = "Invalid or expired OTP" });
    }
}