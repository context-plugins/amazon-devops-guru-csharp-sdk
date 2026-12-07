using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Extensions;
using AmazonDevopsGuru.Core.Models;

namespace AmazonDevopsGuru.Models;

public record ListAnomaliesForInsightResponse
{
    /// <summary>
    /// An array of ProactiveAnomalySummary objects that represent the requested anomalies
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProactiveAnomalies")]
    public IReadOnlyList<ProactiveAnomalySummary>? ProactiveAnomalies { get; init; }

    /// <summary>
    /// An array of ReactiveAnomalySummary objects that represent the requested anomalies
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReactiveAnomalies")]
    public IReadOnlyList<ReactiveAnomalySummary>? ReactiveAnomalies { get; init; }

    /// <summary>
    /// The pagination token to use to retrieve the next page of results for this operation. If there are no more pages, this value is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListAnomaliesForInsightResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProactiveAnomalies.ValueEquals(other.ProactiveAnomalies)
            && ReactiveAnomalies.ValueEquals(other.ReactiveAnomalies)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProactiveAnomalies);
        hash.AddValue(ReactiveAnomalies);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
