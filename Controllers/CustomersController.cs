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
    [Authorize(Roles = "Admin")]
    public class CustomersController : ControllerBase
    {
        private readonly CustomerService _service;
        public CustomersController(CustomerService service)
        {
            _service = service;
        }

        [HttpGet("Customers")]
        public async Task<ActionResult<PagedResult<CustomerView>>> GetAllCustomers([FromQuery] PaginationParams paginationParams, [FromQuery] bool? isSpam)
        {
            var result = await _service.GetAllCustomers(paginationParams, isSpam);
            return Ok(result);
        }

        [HttpPatch("Block")]
        public async Task<IActionResult> UnblockOrBlock([FromBody] CustomerBlockModel model)
        {
            var result = await _service.BlockOrUnblock(model);
            return StatusCode(result.code, result);
        }

        [HttpPatch("Roles")]
        public async Task<IActionResult> UpdateRole([FromBody] CustomerBlockModel model)
        {
            var result = await _service.ChangeRole(model);
            return StatusCode(result.code, result);
        }
    }
}
