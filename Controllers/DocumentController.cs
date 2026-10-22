using System.Security.Claims;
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
    public class DocumentController : ControllerBase
    {
        private readonly DocumentService _service;
        public DocumentController(DocumentService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Documents")]
        public async Task<IActionResult> AddNewDocuments([FromBody] DocumentModelAdd model)
        {
            var result = await _service.AddDocument(model);
            switch (result)
            {
                case STATUS.EXISTS:
                    return StatusCode(400, new ApiResponse<string>
                    {
                        code = 400,
                        message = "There is a document with the same name for same service before"
                    });
                case STATUS.CREATED:
                    return StatusCode(201, new ApiResponse<string>
                    {
                        code = 201,
                        message = "Document added successfully"
                    });
                default:
                    return BadRequest();
            }
        }

        [Authorize]
        [HttpGet("Documents/{ServiceID}")]
        public async Task<ActionResult<PagedResult<DocumentModelResponse>>> GetAllDocuments([FromQuery] PaginationParams paginationParams, int ServiceID)
        {
            var result = await _service.GetAllDocuments(paginationParams,ServiceID);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("Status/{ServiceID}")]
        public async Task<IActionResult> GetRequestDocumentStatus(int ServiceID)
        {
            var accountId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.GetRequestDocumentStatus(accountId!, ServiceID);
            return StatusCode(result.code, result);
        }
    }
}
