using System.Security.Claims;
using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Al_Mohaseb_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryServiceController : ControllerBase
    {
        private readonly CatalogNodeService _service;

        public CategoryServiceController(CatalogNodeService catalogNodeService)
        {
            _service = catalogNodeService;
        }

        [HttpPost("CatalogNode")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Description = "NodeType: 1 for Category, 2 for Service. For a service, ParentId is required and must refer to an existing category. For a category, ParentId is optional and can refer to another category.")]
        public async Task<IActionResult> AddCatalogNode([FromForm] CatalogNodeModel model)
        {
            var result = await _service.AddCatalogNodeAsync(model);
            return StatusCode(result.code, result);
        }

        [HttpGet("CatalogNodes")]
        [AllowAnonymous]
        [SwaggerOperation(Description = "Public. Without a token: active nodes only, price is null. Customer token: active nodes only, price in the customer's country currency. Admin token: all nodes (active and inactive) with all prices.")]
        public async Task<IActionResult> GetCatalogNodes()
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            // A valid token still populates User on an [AllowAnonymous] endpoint.
            // No token (or an invalid/expired one) => anonymous => accountId is null.
            var isAuthenticated = User.Identity?.IsAuthenticated == true;
            var accountId = isAuthenticated ? User.FindFirstValue(ClaimTypes.NameIdentifier) : null;
            var isAdmin = isAuthenticated && User.IsInRole("Admin");

            var result = await _service.GetCatalogNodesAsync(baseUrl, accountId, isAdmin);
            return StatusCode(result.code, result);
        }

        [HttpGet("{id:int}/icon")]
        [SwaggerOperation(Description = "Returns the node's icon file. Used by iconUrl, no need to call it directly.")]
        public async Task<IActionResult> GetIcon(int id)
        {
            var icon = await _service.GetIconAsync(id);
            if (icon == null) return NotFound();

            return PhysicalFile(icon.Value.FullPath, icon.Value.ContentType);
        }
    }
}
