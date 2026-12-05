using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPost("AddReview")]
        [Authorize]
        public async Task<IActionResult> AddReview([FromForm] ReviewModel model)
        {
            var result = await _service.AddReview(model);
            return StatusCode(result.code, result);
        }
    }
}
