using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Models;

namespace AmazonDevopsGuru.Models;

public record PerformanceInsightsReferenceComparisonValues
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferenceScalar")]
    public PerformanceInsightsReferenceScalar? ReferenceScalar { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferenceMetric")]
    public PerformanceInsightsReferenceMetric? ReferenceMetric { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
