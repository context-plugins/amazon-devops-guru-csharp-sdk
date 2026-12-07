using System;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Models;
using AmazonDevopsGuru.Models.Enums;

namespace AmazonDevopsGuru.Models;

public record ResourceCollectionsRequest
{
    /// <summary>
    /// Specifies if the resource collection in the request is added or deleted to the resource collection.
    /// </summary>
    [JsonPropertyName("Action")]
    public required ActionEnum Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ResourceCollection")]
    public required UpdateResourceCollectionFilter ResourceCollection
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
