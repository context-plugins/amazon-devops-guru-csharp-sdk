using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Extensions;
using AmazonDevopsGuru.Core.Models;
using AmazonDevopsGuru.Models.Enums;

namespace AmazonDevopsGuru.Models;

public record CloudWatchMetricsDataSummary
{
    /// <summary>
    /// This is a list of Amazon CloudWatch metric values at given timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimestampMetricValuePairList")]
    public IReadOnlyList<TimestampMetricValuePair>? TimestampMetricValuePairList { get; init; }

    /// <summary>
    /// This is an enum of the status showing whether the metric value pair list has partial or complete data, or if there was an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusCode")]
    public StatusCode? StatusCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CloudWatchMetricsDataSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TimestampMetricValuePairList.ValueEquals(other.TimestampMetricValuePairList)
            && StatusCode.ValueEquals(other.StatusCode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TimestampMetricValuePairList);
        hash.AddValue(StatusCode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
