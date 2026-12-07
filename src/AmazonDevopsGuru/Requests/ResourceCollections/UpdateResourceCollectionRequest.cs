using AmazonDevopsGuru.Models;

namespace AmazonDevopsGuru.Requests.ResourceCollections;

/// <summary>
/// The inputs of the UpdateResourceCollection operation.
/// </summary>
public sealed record UpdateResourceCollectionRequest
{
    public ResourceCollectionsRequest? Body { get; init; }
}
