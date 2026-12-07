using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Models;

namespace AmazonDevopsGuru.Models;

public record DescribeFeedbackResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsightFeedback")]
    public InsightFeedback? InsightFeedback { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
