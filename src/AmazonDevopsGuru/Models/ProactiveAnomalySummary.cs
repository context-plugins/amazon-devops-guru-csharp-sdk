using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Extensions;
using AmazonDevopsGuru.Core.Models;
using AmazonDevopsGuru.Models.Enums;

namespace AmazonDevopsGuru.Models;

public record ProactiveAnomalySummary
{
    /// <summary>
    /// The ID of the anomaly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The severity of the anomaly. The severity of anomalies that generate an insight determine that insight's severity. For more information, see Understanding insight severities in the Amazon DevOps Guru User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Severity")]
    public Severity? Severity { get; init; }

    /// <summary>
    /// The status of the anomaly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusVariantHsabys? Status { get; init; }

    /// <summary>
    /// The time of the anomaly's most recent update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateTime")]
    public DateTimeOffset? UpdateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnomalyTimeRange")]
    public AnomalyTimeRange? AnomalyTimeRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnomalyReportedTimeRange")]
    public AnomalyReportedTimeRange? AnomalyReportedTimeRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PredictionTimeRange")]
    public PredictionTimeRange? PredictionTimeRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDetails")]
    public AnomalySourceDetails? SourceDetails { get; init; }

    /// <summary>
    /// The ID of the insight that contains this anomaly. An insight is composed of related anomalies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedInsightId")]
    public string? AssociatedInsightId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceCollection")]
    public ResourceCollection? ResourceCollection { get; init; }

    /// <summary>
    /// A threshold that was exceeded by behavior in analyzed resources. Exceeding this threshold is related to the anomalous behavior that generated this anomaly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Limit")]
    public double? Limit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceMetadata")]
    public AnomalySourceMetadata? SourceMetadata { get; init; }

    /// <summary>
    /// Information about a resource in which DevOps Guru detected anomalous behavior.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnomalyResources")]
    public IReadOnlyList<AnomalyResource>? AnomalyResources { get; init; }

    /// <summary>
    /// A description of the proactive anomaly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProactiveAnomalySummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Severity.ValueEquals(other.Severity)
            && Status.ValueEquals(other.Status)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && AnomalyTimeRange.ValueEquals(other.AnomalyTimeRange)
            && AnomalyReportedTimeRange.ValueEquals(other.AnomalyReportedTimeRange)
            && PredictionTimeRange.ValueEquals(other.PredictionTimeRange)
            && SourceDetails.ValueEquals(other.SourceDetails)
            && AssociatedInsightId.ValueEquals(other.AssociatedInsightId)
            && ResourceCollection.ValueEquals(other.ResourceCollection)
            && Limit.ValueEquals(other.Limit)
            && SourceMetadata.ValueEquals(other.SourceMetadata)
            && AnomalyResources.ValueEquals(other.AnomalyResources)
            && Description.ValueEquals(other.Description)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Severity);
        hash.AddValue(Status);
        hash.AddValue(UpdateTime);
        hash.AddValue(AnomalyTimeRange);
        hash.AddValue(AnomalyReportedTimeRange);
        hash.AddValue(PredictionTimeRange);
        hash.AddValue(SourceDetails);
        hash.AddValue(AssociatedInsightId);
        hash.AddValue(ResourceCollection);
        hash.AddValue(Limit);
        hash.AddValue(SourceMetadata);
        hash.AddValue(AnomalyResources);
        hash.AddValue(Description);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
