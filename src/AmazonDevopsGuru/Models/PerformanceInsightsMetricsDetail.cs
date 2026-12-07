using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Extensions;
using AmazonDevopsGuru.Core.Models;

namespace AmazonDevopsGuru.Models;

public record PerformanceInsightsMetricsDetail
{
    /// <summary>
    /// The name used for a specific Performance Insights metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricDisplayName")]
    public string? MetricDisplayName { get; init; }

    /// <summary>
    /// The unit of measure for a metric. For example, a session or a process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unit")]
    public string? Unit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricQuery")]
    public PerformanceInsightsMetricQuery? MetricQuery { get; init; }

    /// <summary>
    /// For more information, see PerformanceInsightsReferenceData .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferenceData")]
    public IReadOnlyList<PerformanceInsightsReferenceData>? ReferenceData { get; init; }

    /// <summary>
    /// The metric statistics during the anomalous period detected by DevOps Guru;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatsAtAnomaly")]
    public IReadOnlyList<PerformanceInsightsStat>? StatsAtAnomaly { get; init; }

    /// <summary>
    /// Typical metric statistics that are not considered anomalous. When DevOps Guru analyzes metrics, it compares them to StatsAtBaseline to help determine if they are anomalous.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatsAtBaseline")]
    public IReadOnlyList<PerformanceInsightsStat>? StatsAtBaseline { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PerformanceInsightsMetricsDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MetricDisplayName.ValueEquals(other.MetricDisplayName)
            && Unit.ValueEquals(other.Unit)
            && MetricQuery.ValueEquals(other.MetricQuery)
            && ReferenceData.ValueEquals(other.ReferenceData)
            && StatsAtAnomaly.ValueEquals(other.StatsAtAnomaly)
            && StatsAtBaseline.ValueEquals(other.StatsAtBaseline)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MetricDisplayName);
        hash.AddValue(Unit);
        hash.AddValue(MetricQuery);
        hash.AddValue(ReferenceData);
        hash.AddValue(StatsAtAnomaly);
        hash.AddValue(StatsAtBaseline);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
