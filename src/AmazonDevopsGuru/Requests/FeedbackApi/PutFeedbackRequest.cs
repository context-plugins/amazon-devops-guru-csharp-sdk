using AmazonDevopsGuru.Models;

namespace AmazonDevopsGuru.Requests.FeedbackApi;

/// <summary>
/// The inputs of the PutFeedback operation.
/// </summary>
public sealed record PutFeedbackRequest
{
    public DescribeFeedbackResponse? Body { get; init; }
}
