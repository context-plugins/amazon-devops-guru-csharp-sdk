using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Extensions;
using AmazonDevopsGuru.Core.Models;

namespace AmazonDevopsGuru.Models;

public record AnomalousLogGroup
{
    /// <summary>
    /// The name of the CloudWatch log group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogGroupName")]
    public string? LogGroupName { get; init; }

    /// <summary>
    /// The time the anomalous log events began. The impact start time indicates the time of the first log anomaly event that occurs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImpactStartTime")]
    public DateTimeOffset? ImpactStartTime { get; init; }

    /// <summary>
    /// The time the anomalous log events stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImpactEndTime")]
    public DateTimeOffset? ImpactEndTime { get; init; }

    /// <summary>
    /// The number of log lines that were scanned for anomalous log events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfLogLinesScanned")]
    public int? NumberOfLogLinesScanned { get; init; }

    /// <summary>
    /// The log anomalies in the log group. Each log anomaly displayed represents a cluster of similar anomalous log events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogAnomalyShowcases")]
    public IReadOnlyList<LogAnomalyShowcase>? LogAnomalyShowcases { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnomalousLogGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LogGroupName.ValueEquals(other.LogGroupName)
            && ImpactStartTime.ValueEquals(other.ImpactStartTime)
            && ImpactEndTime.ValueEquals(other.ImpactEndTime)
            && NumberOfLogLinesScanned.ValueEquals(other.NumberOfLogLinesScanned)
            && LogAnomalyShowcases.ValueEquals(other.LogAnomalyShowcases)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LogGroupName);
        hash.AddValue(ImpactStartTime);
        hash.AddValue(ImpactEndTime);
        hash.AddValue(NumberOfLogLinesScanned);
        hash.AddValue(LogAnomalyShowcases);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
