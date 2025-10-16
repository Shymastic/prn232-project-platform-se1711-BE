using BLL.DTO;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EVAndBatteryTradingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Đăng ký tài khoản mới
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new AuthResponse
            {
                Success = false,
                Message = "Dữ liệu không hợp lệ",
            });
        }

        var result = await _authService.RegisterAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Đăng nhập
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return Unauthorized(new AuthResponse
            {
                Success = false,
                Message = "Dữ liệu không hợp lệ"
            });
        }

        var result = await _authService.LoginAsync(request);

        if (!result.Success)
        {
            return Unauthorized(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Lấy thông tin member hiện tại (yêu cầu JWT token)
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult GetCurrentMember()
    {
        var memberId = User.FindFirst("MemberId")?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var displayName = User.FindFirst(ClaimTypes.Name)?.Value;

        if (string.IsNullOrEmpty(memberId))
        {
            return Unauthorized(new { message = "Token không hợp lệ" });
        }

        return Ok(new
        {
            memberId = int.Parse(memberId),
            email = email,
            displayName = displayName,
            message = "Đã xác thực thành công"
        });
    }

    /// <summary>
    /// Test endpoint - Không yêu cầu authentication
    /// </summary>
    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok(new
        {
            message = "Auth API đang hoạt động",
            timestamp = DateTime.UtcNow
        });
    }
}