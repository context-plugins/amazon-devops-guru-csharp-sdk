using AmazonDevopsGuru.Models;

namespace AmazonDevopsGuru.Requests.Channels;

/// <summary>
/// The inputs of the AddNotificationChannel operation.
/// </summary>
public sealed record AddNotificationChannelRequest
{
    public ChannelsRequest? Body { get; init; }
}
