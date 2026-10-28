using System.ComponentModel;
using System.Security.Claims;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Al_Mohaseb_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestController : ControllerBase
    {
        private readonly RequestService _service;
        public RequestController(RequestService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpPost("RequestService")]
        public async Task<IActionResult> RequestService([FromForm] RequestModelAdd model)
        {
            var accountIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.AddRequest(accountIdClaim!, model);
            switch (result.STATUS)
            {
                case STATUS.NOT_FOUND:
                    return NotFound(new ApiResponse<RequestModelResponse>
                    {
                        code = 404,
                        message = result.message
                    });
                case STATUS.BAD_REQUEST:
                    return BadRequest(new ApiResponse<RequestModelResponse>
                    {
                        code = 400,
                        message = "errors in uploaded files",
                        errors = result.errors
                    });
                case STATUS.CREATED:
                    return Ok(new ApiResponse<RequestModelResponse>
                    {
                        code = 201,
                        message = "Request sent successfully",
                        data = result.data
                    });
                default:
                    return BadRequest();
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("Read")]
        public async Task<IActionResult> ReadRequest([FromBody] ReadRequestModel model)
        {
            var result = await _service.ReadRequest(model);
            switch (result)
            {
                case STATUS.NOT_FOUND:
                    return NotFound(new ApiResponse<string>
                    {
                        code = 404,
                        message = "Request not found with theses Id"
                    });
                case STATUS.INVALID:
                    return BadRequest(new ApiResponse<string>
                    {
                        code = 400,
                        message = "Order Already read"
                    });
                case STATUS.ACCEPTED:
                    return Ok(new ApiResponse<string>
                    {
                        code = 200,
                        message = "Request marked as read successfully"
                    });
                default:
                    return BadRequest();
            }
        }

        [Authorize]
        [HttpPost("RequestOrders")]
        public async Task<ActionResult<PagedResult<CustomerOrdersView>>> GetAllCustomerOrders([FromQuery] PaginationParams paginationParams, [FromQuery] bool? completePaid)
        {
            var accountIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.GetCstOrders(paginationParams, accountIdClaim!, completePaid);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("RequestsView")]
        public async Task<ActionResult<PagedResult<CustomerOrderResponse>>> GetAllCustomerOrdersAdmin(
            [FromQuery] PaginationParams paginationParams, bool? isSpam
        )
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var result = await _service.GetCustomerOrdersAdmin(paginationParams, baseUrl, isSpam);
            return Ok(result);
        }

        [SwaggerOperation(
            Description = "Don't call this API, this is a helper API to only get the image meta data"
        )]
        [HttpGet("DepoistRecipt/{id}")]
        public async Task<IActionResult> GetThumbnail(int id)
        {
            var thumbnail = await _service.GetRequestAsync(id);
            if(thumbnail == null)
            {
                return NotFound();
            }
            if (thumbnail.Receipt == null)
                return NotFound();

            return File(thumbnail.Receipt, thumbnail.ContentType ?? "image/jpeg");
        }

        [SwaggerOperation(
            Description = "Don't call this API, this is a helper API to only get the image meta data"
        )]
        [HttpGet("RemainingRecipt/{id}")]
        public async Task<IActionResult> GetRemaining(int id)
        {
            var thumbnail = await _service.GetRequestAsync(id);
            if (thumbnail?.RemainingReceipt == null)
                return NotFound();

            return File(thumbnail.RemainingReceipt, thumbnail.RemainingContentType ?? "image/jpeg");
        }

        [SwaggerOperation(
            Description = "Don't call this API, this is a helper API to only get the image meta data"
        )]
        [HttpGet("RequestDocument/{requestId}/{id}")]
        public async Task<IActionResult> GetDocumentsUploaded(int requestId,int id)
        {
            var thumbnail = await _service.GetDocumentAsync(requestId, id);
            if (thumbnail?.Content == null)
                return NotFound();

            return File(thumbnail.Content, thumbnail.ContentType ?? "image/jpeg");
        }

        [Authorize]
        [SwaggerOperation(
            Description = "Upload the remaining receipt file"
        )]
        [HttpPatch("Request")]
        public async Task<IActionResult> CompletePayment([FromForm] CompletePaymentRequest request)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var result = await _service.CompletePayment(request, email!);
            return StatusCode(result.code, result);
        }

        [Authorize]
        [SwaggerOperation(
            Description = "Get specific request with ID for specific user"
        )]
        [HttpGet("Request/{Id}")]
        public async Task<IActionResult> GetRequestData(int Id)
        {
            var accountID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.GetRequestData(Id,accountID!);
            return StatusCode(result.code,result);
        }
    }
}
