using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Models;
using AmazonDevopsGuru.Models.Enums;

namespace AmazonDevopsGuru.Models;

public record LogsAnomalyDetectionIntegrationConfig
{
    /// <summary>
    /// Specifies if DevOps Guru is configured to perform log anomaly detection on CloudWatch log groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OptInStatus")]
    public OptInStatusVariantIpftxv? OptInStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
