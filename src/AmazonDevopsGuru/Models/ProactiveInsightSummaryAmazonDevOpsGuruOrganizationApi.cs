using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Extensions;
using AmazonDevopsGuru.Core.Models;
using AmazonDevopsGuru.Models.Enums;

namespace AmazonDevopsGuru.Models;

public record ProactiveInsightSummaryAmazonDevOpsGuruOrganizationApi
{
    /// <summary>
    /// The ID of the proactive insight.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the proactive insight.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The severity of the insight. For more information, see Understanding insight severities in the Amazon DevOps Guru User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Severity")]
    public SeverityVariantEyuikf? Severity { get; init; }

    /// <summary>
    /// The status of the proactive insight.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusProactiveInsightSummary? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsightTimeRange")]
    public InsightTimeRange? InsightTimeRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PredictionTimeRange")]
    public PredictionTimeRange? PredictionTimeRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceCollection")]
    public ResourceCollection? ResourceCollection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceCollection")]
    public ServiceCollectionAmazonDevOpsGuruOrganizationApi? ServiceCollection { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the Amazon Web Services resources that generated this insight.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedResourceArns")]
    public IReadOnlyList<string>? AssociatedResourceArns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProactiveInsightSummaryAmazonDevOpsGuruOrganizationApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Severity.ValueEquals(other.Severity)
            && Status.ValueEquals(other.Status)
            && InsightTimeRange.ValueEquals(other.InsightTimeRange)
            && PredictionTimeRange.ValueEquals(other.PredictionTimeRange)
            && ResourceCollection.ValueEquals(other.ResourceCollection)
            && ServiceCollection.ValueEquals(other.ServiceCollection)
            && AssociatedResourceArns.ValueEquals(other.AssociatedResourceArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Severity);
        hash.AddValue(Status);
        hash.AddValue(InsightTimeRange);
        hash.AddValue(PredictionTimeRange);
        hash.AddValue(ResourceCollection);
        hash.AddValue(ServiceCollection);
        hash.AddValue(AssociatedResourceArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
