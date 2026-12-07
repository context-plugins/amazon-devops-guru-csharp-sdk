using System;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Models;

namespace AmazonDevopsGuru.Models;

public record ServiceIntegrationsRequest
{
    [JsonPropertyName("ServiceIntegration")]
    public required UpdateServiceIntegrationConfig ServiceIntegration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
