using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Al_Mohaseb_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly ClientsService _service;
        public ClientsController(ClientsService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Admin")]
        [SwaggerOperation(
            Description = "Add new Client to mohaseb platform -authorized for admin only-"
        )]
        [HttpPost("Clients")]
        public async Task<IActionResult> AddClient([FromForm] AddClientModel model)
        {
            var result = await _service.AddClient(model);
            return StatusCode(result.code, result);
        }

        //[Authorize]
        [HttpGet("Clients")]
        public async Task<ActionResult<PagedResult<GetClientsModel>>> GetAllClients([FromQuery] PaginationParams paginationParams)
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var result = await _service.GetClients(paginationParams, baseUrl);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Clients/{Id}")]
        public async Task<IActionResult> DeleteClient(int Id)
        {
            var result = await _service.DeleteClient(Id);
            return StatusCode(result.code, result);
        }

        [HttpGet("thumbnail/{Id}")]
        [SwaggerOperation(
            Description = "Don't call this API, it's just return meta data for image"
        )]
        public async Task<IActionResult> GetIcon(int Id)
        {
            var thumbnail = await _service.GetClientsAsync(Id);
            if (thumbnail?.Img == null)
                return NotFound();

            return File(thumbnail.Img, thumbnail.ContentType ?? "image/jpeg");
        }

    }
}
