using System;

namespace Al_Mohaseb_API.Services;

public interface INotificationService
{
    Task SendToAdminsAsync(
        string title,
        string body,
        Dictionary<string, string>? data = null,
        CancellationToken ct = default);
}