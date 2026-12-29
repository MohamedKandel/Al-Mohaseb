using System.Security.Claims;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Models.DTO.Review;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Al_Mohaseb_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly ReviewService _service;

        public ReviewController(ReviewService service)
        {
            _service = service;
        }

        [HttpPost("Review")]
        [Authorize]
        [SwaggerOperation(Description = "ReviewType: 1 = Location, 2 = Service")]
        public async Task<IActionResult> AddReview([FromBody] ReviewModel model)
        {
            var accountId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.AddReview(model, accountId!);
            return StatusCode(result.code, result);
        }

        [HttpGet("Review")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetReviews([FromBody] PaginationParams paginationParameters)
        {
            var result = await _service.GetAllReviewes(paginationParameters);
            return StatusCode(result.code, result);
        }

        [HttpGet("Reviews")]
        public async Task<ActionResult<PagedResult<GetReviewes>>> GetAllReviews([FromQuery] PaginationParams paginationParams)
        {
            var result = await _service.GetAllReviews(paginationParams);
            return Ok(result);
        }
    }
}
