using AmazonDevopsGuru.Models;

namespace AmazonDevopsGuru.Requests.Recommendations;

/// <summary>
/// The inputs of the ListRecommendations operation.
/// </summary>
public sealed record ListRecommendationsRequest
{
    public RecommendationsRequest? Body { get; init; }
}
