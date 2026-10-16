using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Al_Mohaseb_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService _service;
        public CategoryController(CategoryService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Category")]
        public async Task<IActionResult> AddCategory([FromForm] CategoryModelAdd model)
        {
            //var accountIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.AddCategory(model);
            switch (result)
            {
                case STATUS.EXISTS:
                    return StatusCode(400, new ApiResponse<string>
                    {
                        code = 400,
                        message = "There is a category with the same name found"
                    });
                case STATUS.CREATED:
                    return StatusCode(201, new ApiResponse<string>
                    {
                        code = 201,
                        message = "Category added successfully"
                    });
                default:
                    return BadRequest();
            }
        }

        [Authorize]
        [HttpGet("Category")]
        public async Task<ActionResult<PagedResult<CategoryModelResponse>>> GetAllCategories([FromQuery] PaginationParams paginationParams)
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var result = await _service.GetAllCategories(paginationParams, baseUrl);
            return Ok(result);
        }

        [HttpGet("thumbnail/{id}")]
        public async Task<IActionResult> GetThumbnail(int id)
        {
            var thumbnail = await _service.GetCategoryAsync(id);
            if (thumbnail?.Thumbnail == null)
                return NotFound();

            return File(thumbnail.Thumbnail, thumbnail.ContentType ?? "image/jpeg");
        }
    }
}
