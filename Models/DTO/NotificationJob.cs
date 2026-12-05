using System;
using System.Threading.Channels;

namespace Al_Mohaseb_API.Models.DTO;

public record NotificationJob(
    string Title,
    string Body,
    Dictionary<string, string>? Data = null);

public class NotificationQueue
{
    private readonly Channel<NotificationJob> _channel =
        Channel.CreateUnbounded<NotificationJob>();

    public ValueTask EnqueueAsync(NotificationJob job)
        => _channel.Writer.WriteAsync(job);

    public IAsyncEnumerable<NotificationJob> ReadAllAsync(CancellationToken ct)
        => _channel.Reader.ReadAllAsync(ct);
}