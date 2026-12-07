using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Extensions;
using AmazonDevopsGuru.Core.Models;

namespace AmazonDevopsGuru.Models;

public record AnomalySourceDetails
{
    /// <summary>
    /// An array of CloudWatchMetricsDetail objects that contain information about analyzed CloudWatch metrics that show anomalous behavior.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchMetrics")]
    public IReadOnlyList<CloudWatchMetricsDetail>? CloudWatchMetrics { get; init; }

    /// <summary>
    /// An array of PerformanceInsightsMetricsDetail objects that contain information about analyzed Performance Insights metrics that show anomalous behavior.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformanceInsightsMetrics")]
    public IReadOnlyList<PerformanceInsightsMetricsDetail>? PerformanceInsightsMetrics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnomalySourceDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CloudWatchMetrics.ValueEquals(other.CloudWatchMetrics)
            && PerformanceInsightsMetrics.ValueEquals(other.PerformanceInsightsMetrics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CloudWatchMetrics);
        hash.AddValue(PerformanceInsightsMetrics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
