using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Extensions;
using AmazonDevopsGuru.Core.Models;
using AmazonDevopsGuru.Models.Enums;

namespace AmazonDevopsGuru.Models;

public record SearchOrganizationInsightsFilters
{
    /// <summary>
    /// An array of severity values used to search for insights.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Severities")]
    public IReadOnlyList<SeveritySearchOrganizationInsightsFilters>? Severities { get; init; }

    /// <summary>
    /// An array of status values used to search for insights.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Statuses")]
    public IReadOnlyList<StatusSearchOrganizationInsightsFilters>? Statuses { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceCollection")]
    public ResourceCollection? ResourceCollection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceCollection")]
    public ServiceCollectionAmazonDevOpsGuruOrganizationApi? ServiceCollection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchOrganizationInsightsFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Severities.ValueEquals(other.Severities)
            && Statuses.ValueEquals(other.Statuses)
            && ResourceCollection.ValueEquals(other.ResourceCollection)
            && ServiceCollection.ValueEquals(other.ServiceCollection)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Severities);
        hash.AddValue(Statuses);
        hash.AddValue(ResourceCollection);
        hash.AddValue(ServiceCollection);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
