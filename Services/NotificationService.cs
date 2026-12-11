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
        // Tokens of accounts with RoleId = 1 (DeviceTokens JOIN Accounts)
        var tokens = await (
            from d in _context.DeviceTokens
            join a in _context.Accounts on d.AccountId equals a.Id
            where a.RoleId == AdminRoleId
            select d.Token
        ).Distinct().ToListAsync();

        if (tokens.Count == 0)
        {
            _logger.LogInformation("No admin device tokens found. FCM notification skipped.");
            return;
        }

        // FCM allows a maximum of 500 tokens per call
        foreach (var batch in tokens.Chunk(500))
        {
            var message = new MulticastMessage
            {
                Fids = batch,
                Notification = new Notification
                {
                    Title = title,
                    Body = body
                },
                Data = data
            };

            var response = await FirebaseMessaging.DefaultInstance
                .SendEachForMulticastAsync(message);

            _logger.LogInformation(
                "FCM result: {Success} succeeded, {Failure} failed.",
                response.SuccessCount, response.FailureCount);

            var deadTokens = new List<string>();

            for (int i = 0; i < response.Responses.Count; i++)
            {
                var result = response.Responses[i];
                if (result.IsSuccess) continue;

                var code = result.Exception?.MessagingErrorCode;

                if (code is MessagingErrorCode.Unregistered
                         or MessagingErrorCode.InvalidArgument)
                {
                    deadTokens.Add(batch[i]);
                }
                else
                {
                    _logger.LogWarning(result.Exception,
                        "FCM send failed with error code {Code}.", code);
                }
            }

            if (deadTokens.Count > 0)
            {
                await _context.DeviceTokens
                    .Where(t => deadTokens.Contains(t.Token))
                    .ExecuteDeleteAsync();
            }
        }
    }

    public async Task<ApiResponse<List<NotificationModel>>> GetNotifications()
    {
        var notifications = await _context.Notifications
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationModel
            {
                Id = n.NotificiationId,
                title = n.NotificationTitle,
                body = n.NotificationMsg,
                isRead = n.IsRead,
                createdAt = n.CreatedAt
            })
            .ToListAsync();

        if (notifications.Count == 0 || notifications == null)
        {
            return new ApiResponse<List<NotificationModel>>
            {
                code = 404,
                message = "No notifications found.",
                data = null,
                STATUS = STATUS.NOT_FOUND
            };
        }

        return new ApiResponse<List<NotificationModel>>
        {
            code = 200,
            message = "Notifications retrieved successfully.",
            data = notifications,
            STATUS = STATUS.ACCEPTED
        };
    }
}
