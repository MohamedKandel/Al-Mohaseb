using Al_Mohaseb_API.Models.DTO.Dcouments;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Al_Mohaseb_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly DocumentService _documentService;

        public DocumentsController(DocumentService documentService)
        {
            _documentService = documentService;
        }

        [HttpGet("GetServiceDocuments/{serviceId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetServiceDocuments(int serviceId)
        {
            var response = await _documentService.GetServiceDocuments(serviceId, true);
            return StatusCode(response.code, response);
        }

        [HttpGet("{serviceId}")]
        [Authorize()]
        public async Task<IActionResult> GetServiceDocumentsForCustomer(int serviceId)
        {
            var response = await _documentService.GetServiceDocuments(serviceId, false);
            return StatusCode(response.code, response);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddServiceDocument([FromBody] AddDocument document)
        {
            var response = await _documentService.AddServiceDocument(document);
            return StatusCode(response.code, response);
        }
    }
}
