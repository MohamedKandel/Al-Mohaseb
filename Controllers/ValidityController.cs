using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Al_Mohaseb_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValidityController : ControllerBase
    {
        private readonly ValidityService _validityService;

        public ValidityController(ValidityService validityService)
        {
            _validityService = validityService;
        }

        [HttpPut("Validity")]
        public async Task<IActionResult> AddValidity([FromBody] ValidityModel validityModel)
        {
            var response = await _validityService.AddValidity(validityModel);
            return StatusCode(response.code, response);
        }

        [HttpGet("Validity")]
        public async Task<IActionResult> GetValidity()
        {
            var response = await _validityService.GetValidity();
            return StatusCode(response.code, response);
        }
    }
}
