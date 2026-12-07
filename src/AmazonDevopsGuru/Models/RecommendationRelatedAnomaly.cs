using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Extensions;
using AmazonDevopsGuru.Core.Models;

namespace AmazonDevopsGuru.Models;

public record RecommendationRelatedAnomaly
{
    /// <summary>
    /// An array of objects that represent resources in which DevOps Guru detected anomalous behavior. Each object contains the name and type of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<RecommendationRelatedAnomalyResource>? Resources { get; init; }

    /// <summary>
    /// Information about where the anomalous behavior related the recommendation was found. For example, details in Amazon CloudWatch metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDetails")]
    public IReadOnlyList<RecommendationRelatedAnomalySourceDetail>? SourceDetails { get; init; }

    /// <summary>
    /// The ID of an anomaly that generated the insight with this recommendation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnomalyId")]
    public string? AnomalyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecommendationRelatedAnomaly? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Resources.ValueEquals(other.Resources)
            && SourceDetails.ValueEquals(other.SourceDetails)
            && AnomalyId.ValueEquals(other.AnomalyId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Resources);
        hash.AddValue(SourceDetails);
        hash.AddValue(AnomalyId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
