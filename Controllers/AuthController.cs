using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;


namespace Al_Mohaseb_API.Controllers;

[ApiController]
[Route("[controller]/api")]
public class AuthController : ControllerBase
{
    private readonly AuthService _service;

    public AuthController(AuthService service)
    {
        _service = service;
    }

    [HttpPost("Register")]
    [SwaggerOperation(
        Description = @"Register with this API to register a customer only, if you want to register as admin
        Contact with database admin to allow you to register as an admin"
    )]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _service.Register(request);
        switch (result.data)
        {
            case STATUS.EXISTS:
                return Conflict(new ApiResponse<string>
                {
                    code = 409,
                    message = "This email is already used by another account",
                    data = null
                });
            case STATUS.CREATED:
                return StatusCode(201, new ApiResponse<string>
                {
                    code = 201,
                    message = "Account registered successfully and an OTP was sent to the email",
                    data = request.Email
                });
            case STATUS.INVALID:
                return BadRequest(new ApiResponse<string>
                {
                    code = 400,
                    message = "Invalid data: passwords must match, be non-empty and at most 72 bytes",
                });
            case STATUS.WEAK_PASSWORD:
                return StatusCode(400, new ApiResponse<string>
                {
                    code = 400,
                    message = "Weak password",
                    errors = result.errors
                });
            default:
                return BadRequest();
        }
    }

    [Authorize]
    [SkipValidity] // so users can still log out while the platform is in the "invalid" state (503)
    [HttpPost("Logout")]
    public async Task<IActionResult> Logout()
    {
        var accountId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var header = Request.Headers.Authorization.ToString();
        var token = header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
            ? header[7..].Trim() : null;

        if (accountId is null || string.IsNullOrEmpty(token))
            return Unauthorized(new ApiResponse<string>
            {
                code = 401,
                message = "Token is invalid or expired"
            });

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        await _service.Logout(accountId, jwt.Id, jwt.ValidTo);

        return Ok(new ApiResponse<string>
        {
            code = 200,
            message = "Logged out successfully"
        });
    }

    [HttpPost("RegisterDeviceToken")]
    [Authorize]
    public async Task<IActionResult> RegisterDeviceToken([FromBody] DeviceTokenModel model)
    {
        var accountId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (accountId is null)
            return Unauthorized(new ApiResponse<string>
            {
                code = 401,
                message = "Token is invalid or expired"
            });

        await _service.RegisterAccountToken(accountId, model);

        return Ok(new ApiResponse<string>
        {
            code = 200,
            message = "Device token registered successfully"
        });
    }

    [HttpDelete("UnregisterDeviceToken")]
    [Authorize]
    public async Task<IActionResult> Unregister([FromBody] DeviceTokenModel model)
    {
        var accountId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (accountId is null)
            return Unauthorized(new ApiResponse<string>
            {
                code = 401,
                message = "Token is invalid or expired"
            });
        await _service.UnregisterAsync(model.Token, accountId);
        return Ok(new ApiResponse<string>
        {
            code = 200,
            message = "Device token unregistered successfully"
        });
    }

    [HttpPost("ResetPassword")]
    public async Task<IActionResult> ResetPassword([FromBody] LoginRequest request)
    {
        var result = await _service.ResetPassword(request);
        switch (result.data)
        {
            case STATUS.ACCEPTED:
                return Ok(new ApiResponse<string>
                {
                    code = 200,
                    message = "Password Resetted successfully, login with new password"
                });
            case STATUS.WEAK_PASSWORD:
                return StatusCode(400, new ApiResponse<string>
                {
                    code = 400,
                    message = "Weak password",
                    errors = result.errors
                });
            case STATUS.INVALID:
                return StatusCode(400, new ApiResponse<string>
                {
                    code = 400,
                    message = "Password is required"
                });
            case STATUS.NOT_FOUND:
                return NotFound(new ApiResponse<string>
                {
                    code = 404,
                    message = "No account found with this email"
                });
            case STATUS.NOT_VERIFIED:
                return StatusCode(400, new ApiResponse<string>
                {
                    code = 400,
                    message = "Account didn't verified yet, please verify it first"
                });
            default:
                return BadRequest();
        }
    }

    [HttpGet("Countries")]
    public async Task<IActionResult> GetAllCountries()
    {
        List<CountryCityModel> countries = await _service.GetAllCountries();
        return Ok(new ApiResponse<List<CountryCityModel>>
        {
            code = 200,
            message = "Countries",
            data = countries
        });
    }

    [HttpGet("Cities/{countryId}")]
    public async Task<IActionResult> GetAllCitiesForCountry(int countryId)
    {
        List<CountryCityModel> cities = await _service.GetCitiesForCountry(countryId);
        return Ok(new ApiResponse<List<CountryCityModel>>
        {
            code = 200,
            message = "Cities",
            data = cities
        });
    }

    [HttpPost("Forget")]
    public async Task<IActionResult> ForgetOrResend([FromBody] ForgetRequest request)
    {
        var result = await _service.ForgetOrResend(request);
        switch (result)
        {
            case STATUS.NOT_FOUND:
                return NotFound(new ApiResponse<string>
                {
                    code = 404,
                    message = "There is no account registered with this email"
                });
            case STATUS.ACCEPTED:
                return Ok(new ApiResponse<string>
                {
                    code = 200,
                    message = "OTP sent to your registered mail"
                });
            default:
                return BadRequest();
        }
    }

    [HttpPost("Verify")]
    public async Task<IActionResult> VerifyOTP([FromBody] VerifyRequest request)
    {
        var result = await _service.VerifyOTP(request);
        switch (result)
        {
            case STATUS.EXPIRED:
                return StatusCode(400, new ApiResponse<string>
                {
                    code = 400,
                    message = "The OTP is expired, request new one"
                });
            case STATUS.INVALID:
                return StatusCode(400, new ApiResponse<string>
                {
                    code = 400,
                    message = "Incorrect OTP"
                });
            case STATUS.NOT_FOUND:
                return NotFound(new ApiResponse<string>
                {
                    code = 404,
                    message = "There is no email registered with this email"
                });
            case STATUS.ACCEPTED:
                return Ok(new ApiResponse<string>
                {
                    code = 200,
                    message = "OTP verified successfully"
                });
            default:
                return BadRequest();
        }
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _service.Login(request);
        switch (result.data)
        {
            case STATUS.NOT_FOUND:
                return NotFound(new ApiResponse<string>
                {
                    code = 404,
                    message = "No account found"
                });
            case STATUS.INVALID:
                return StatusCode(400, new ApiResponse<string>
                {
                    code = 400,
                    message = "Incorrect email or password"
                });
            case STATUS.ACCEPTED:
                return Ok(new ApiResponse<string>
                {
                    code = 200,
                    message = "Logged in successfully",
                    data = result.message
                });
            case STATUS.NOT_VERIFIED:
                return StatusCode(400, new ApiResponse<string>
                {
                    code = 400,
                    message = "Account needs to verify",
                });
            default:
                return BadRequest();
        }
    }
}