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
    public class ServiceController : ControllerBase
    {
        private readonly ServiceHandler _service;
        public ServiceController(ServiceHandler service)
        {
            _service = service;
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Service/{ServiceID}")]
        public async Task<IActionResult> Delete(int ServiceID)
        {
            var result = await _service.DeleteService(ServiceID);
            return StatusCode(result.code, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Service")]
        public async Task<IActionResult> AddService([FromForm] ServiceModelAdd model)
        {
            var result = await _service.AddService(model);
            switch (result)
            {
                case STATUS.EXISTS:
                    return StatusCode(400, new ApiResponse<string>
                    {
                        code = 400,
                        message = "There is a service with the same name found"
                    });
                case STATUS.CREATED:
                    return StatusCode(201, new ApiResponse<string>
                    {
                        code = 201,
                        message = "Service added successfully"
                    });
                default:
                    return BadRequest();
            }
        }

        [Authorize]
        [HttpGet("Service/{categoryId}")]
        public async Task<ActionResult<PagedResult<ServiceModelResponse>>> GetAllServices([FromQuery] PaginationParams paginationParams, int categoryId)
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var result = await _service.GetAllServices(paginationParams, baseUrl, categoryId);
            return Ok(result);
        }

        [HttpGet("thumbnail/{id}")]
        public async Task<IActionResult> GetThumbnail(int id)
        {
            var thumbnail = await _service.GetServiceAsync(id);
            if (thumbnail?.Thumbnail == null)
                return NotFound();

            return File(thumbnail.Thumbnail, thumbnail.ContentType ?? "image/jpeg");
        }
    }
}
