using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Al_Mohaseb_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet("Notifications")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetNotifications([FromQuery] PaginationParams pagination)
        {
            var result = await _notificationService.GetNotifications(pagination);
            return StatusCode(result.code, result);
        }
    }
}