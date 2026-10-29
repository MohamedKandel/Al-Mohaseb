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
    public class PaymentController : ControllerBase
    {
        private readonly PaymentService _service;

        public PaymentController(PaymentService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Admin")]
        [SwaggerOperation(
            Description = "Added an Payment information -authorized only for Admins-"
        )]
        [HttpPost("Payment")]
        public async Task<IActionResult> AddPaymentData([FromBody] PaymentModel model)
        {
            var result = await _service.AddPaymentData(model);
            return StatusCode(result.code, result);
        }

        [Authorize]
        [SwaggerOperation(
            "Get payment data authorized for both admin and user"
        )]
        [HttpGet("Payment")]
        public async Task<IActionResult> GetPaymentData()
        {
            var result = await _service.GetPaymentData();
            return StatusCode(result.code, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Payment/{Id}")]
        public async Task<IActionResult> Delete(int Id)
        {
            var result = await _service.DeletePayment(Id);
            return StatusCode(result.code, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("AccountTypes")]
        public async Task<IActionResult> GetAccountTypes()
        {
            var result = await _service.GetAccountTypes();
            return StatusCode(result.code, result);
        }
    }
}