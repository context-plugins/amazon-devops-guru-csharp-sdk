using AmazonDevopsGuru.Models;

namespace AmazonDevopsGuru.Requests.Channels;

/// <summary>
/// The inputs of the ListNotificationChannels operation.
/// </summary>
public sealed record ListNotificationChannelsRequest
{
    public ChannelsRequestListNotificationChannels? Body { get; init; }
}
