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
    public class ContactUsController : ControllerBase
    {
        private readonly ContactUsService _service;

        public ContactUsController(ContactUsService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Admin")]
        [SwaggerOperation(
            Description = "Add contact us data (authorized for admin only)"
        )]
        [HttpPut("ContactUs")]
        public async Task<IActionResult> AddContactUs([FromBody] ContactUsModelAdd model)
        {
            var result = await _service.Add(model);
            return StatusCode(result.code, result);
        }

        // [Authorize]
        [SwaggerOperation(
            Description = "Get contact us data which added by admin before"
        )]
        [HttpGet("ContactUs")]
        public async Task<IActionResult> GetContactUs()
        {
            var result = await _service.GetContactData();
            switch (result.STATUS)
            {
                case STATUS.NOT_FOUND:
                    return NotFound(new ApiResponse<string>
                    {
                        code = 404,
                        message = result.message
                    });
                case STATUS.ACCEPTED:
                    return Ok(new ApiResponse<ContactUsModel>
                    {
                        code = 200,
                        message = "Accepted Request",
                        data = result.data
                    });
                default:
                    return BadRequest();
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Location/{Id}")]
        public async Task<IActionResult> DeleteLocationById(int Id)
        {
            var result = await _service.DeleteLocation(Id);
            return StatusCode(result.code, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Phone/{Id}")]
        public async Task<IActionResult> DeletePhoneById(int Id)
        {
            var result = await _service.DeletePhone(Id);
            return StatusCode(result.code, result);
        }
    }
}