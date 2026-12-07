using AmazonDevopsGuru.Models;

namespace AmazonDevopsGuru.Requests.Events;

/// <summary>
/// The inputs of the ListEvents operation.
/// </summary>
public sealed record ListEventsRequest
{
    public EventsRequest? Body { get; init; }
}
