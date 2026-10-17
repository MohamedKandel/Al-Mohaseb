using System.Security.Claims;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Al_Mohaseb_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestController : ControllerBase
    {
        private readonly RequestService _service;
        public RequestController(RequestService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpPost("RequestService")]
        public async Task<IActionResult> RequestService([FromForm] RequestModelAdd model)
        {
            var accountIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.AddRequest(accountIdClaim, model);
            switch (result.STATUS)
            {
                case STATUS.NOT_FOUND:
                    return NotFound(new ApiResponse<RequestModelResponse>
                    {
                        code = 404,
                        message = result.message
                    });
                case STATUS.BAD_REQUEST:
                    return BadRequest(new ApiResponse<RequestModelResponse>
                    {
                        code = 400,
                        message = "errors in uploaded files",
                        errors = result.errors
                    });
                case STATUS.CREATED:
                    return Ok(new ApiResponse<RequestModelResponse>
                    {
                        code = 201,
                        message = "Request sent successfully",
                        data = result.data
                    });
                default:
                    return BadRequest();
            }
        }
    }
}
