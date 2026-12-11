using System;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO.Notification;

namespace Al_Mohaseb_API.Services;

public interface INotificationService
{
    Task SendToAdminsAsync(
        string title,
        string body,
        Dictionary<string, string>? data = null);

    Task<ApiResponse<PagedResult<NotificationModel>>> GetNotifications(
        PaginationParams pagination);
}