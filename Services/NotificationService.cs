using System;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO.Notification;
using FirebaseAdmin.Messaging;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class NotificationService : INotificationService
{
    private const int AdminRoleId = 1;

    private readonly AppDBContext _context;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(AppDBContext context, ILogger<NotificationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SendToAdminsAsync(string title, string body, Dictionary<string, string>? data = null)
    {
        var tokens = await (
            from d in _context.DeviceTokens
            join a in _context.Accounts on d.AccountId equals a.Id
            where a.RoleId == AdminRoleId
            select d.Token
        ).Distinct().ToListAsync();

        if (tokens.Count == 0) return;

        var message = new MulticastMessage
        {
            Fids = tokens,
            Notification = new Notification { Title = title, Body = body },
            Data = data
        };

        var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);

        var deadTokens = new List<string>();
        for (int i = 0; i < response.Responses.Count; i++)
        {
            var ex = response.Responses[i].Exception;
            if (ex?.MessagingErrorCode == MessagingErrorCode.Unregistered)
                deadTokens.Add(tokens[i]);
            else if (ex != null)
                _logger.LogWarning(ex, "FCM send failed: {Code}", ex.MessagingErrorCode);
        }

        if (deadTokens.Count > 0)
            await _context.DeviceTokens.Where(t => deadTokens.Contains(t.Token)).ExecuteDeleteAsync();
    }

    public async Task<ApiResponse<PagedResult<NotificationModel>>> GetNotifications(PaginationParams pagination)
    {
        var query = _context.Notifications.AsNoTracking();

        var totalCount = await query.CountAsync();

        if (totalCount == 0)
        {
            return new ApiResponse<PagedResult<NotificationModel>>
            {
                code = 404,
                message = "No notifications found.",
                data = null,
                STATUS = STATUS.NOT_FOUND
            };
        }

        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.NotificiationId)   // stable order when CreatedAt values are equal
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(n => new NotificationModel
            {
                Id = n.NotificiationId,
                title = n.NotificationTitle,
                body = n.NotificationMsg,
                isRead = n.IsRead,
                createdAt = DateTime.SpecifyKind(n.CreatedAt, DateTimeKind.Utc)
            })
            .ToListAsync();

        return new ApiResponse<PagedResult<NotificationModel>>
        {
            code = 200,
            message = "Notifications retrieved successfully.",
            data = new PagedResult<NotificationModel>
            {
                Items = items,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize,
                TotalCount = totalCount
            },
            STATUS = STATUS.ACCEPTED
        };
    }
}
