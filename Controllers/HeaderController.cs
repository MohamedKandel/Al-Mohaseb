using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Al_Mohaseb_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HeaderController : ControllerBase
    {
        private readonly HeaderContentService _service;
        private string BaseUrl => $"{Request.Scheme}://{Request.Host}{Request.PathBase}";

        public HeaderController(HeaderContentService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Header")]
        public async Task<IActionResult> AddContentHeader([FromForm] HeaderModel model)
        {
            var response = await _service.AddHeaderContent(model, BaseUrl);
            return StatusCode(response.code, response);
        }

        [HttpGet("Header")]
        [AllowAnonymous]
        public async Task<IActionResult> GetHeader()
        {
            var response = await _service.GetHeaderContent(BaseUrl);
            return StatusCode(response.code, response);
        }

        [HttpGet("{id:int}/cover")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCover(int id)
        {
            var fullPath = await _service.GetCoverPath(id);
            if (fullPath == null) return NotFound();

            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() == ".png"
                ? "image/png"
                : "image/jpeg";

            return PhysicalFile(fullPath, contentType);
        }
    }
}
