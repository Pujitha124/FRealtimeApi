using ForexRealtimeApi.Models;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using YourAppNamespace.Services; // <-- make sure to include your TokenService namespace

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ITokenService _tokenService;

    public AuthController(ITokenService tokenService)
    {
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] Login request)
    {
        // Temporary: hardcoded validation
        if (request.Username == "admin" && request.Password == "password")
        {
            // Generate JWT token
            var token = _tokenService.GenerateToken("1", request.Username);

            return Ok(new { Token = token });
        }

        return Unauthorized("Invalid username or password");
    }
}
