using System.Security.Claims;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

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

        //[Authorize]
        [HttpGet("Category")]
        public async Task<ActionResult<PagedResult<CategoryModelResponse>>> GetAllCategories([FromQuery] PaginationParams paginationParams, [FromQuery] bool? isValid)
        {
            string role = User.FindFirstValue(ClaimTypes.Role)!;
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var result = await _service.GetAllCategories(paginationParams, baseUrl, role, isValid);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [SwaggerOperation(
            Description = "Change validity of specific category by category ID"
        )]
        [HttpPatch("Status/{categoryID}")]
        public async Task<IActionResult> UpdateStatus(int categoryID)
        {
            var result = await _service.ChangeValidity(categoryID);
            return StatusCode(result.code, result);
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
