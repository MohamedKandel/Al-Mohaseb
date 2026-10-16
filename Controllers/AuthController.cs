using System;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;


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
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _service.Register(request);
        switch (result)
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
                    data = null
                });
            default:
                return BadRequest();
        }
    }
}