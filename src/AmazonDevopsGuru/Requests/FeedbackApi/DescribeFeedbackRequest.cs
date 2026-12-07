using AmazonDevopsGuru.Models;

namespace AmazonDevopsGuru.Requests.FeedbackApi;

/// <summary>
/// The inputs of the DescribeFeedback operation.
/// </summary>
public sealed record DescribeFeedbackRequest
{
    public FeedbackRequest? Body { get; init; }
}
