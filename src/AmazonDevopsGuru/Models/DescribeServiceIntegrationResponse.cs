using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Models;

namespace AmazonDevopsGuru.Models;

public record DescribeServiceIntegrationResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceIntegration")]
    public ServiceIntegrationConfig? ServiceIntegration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
