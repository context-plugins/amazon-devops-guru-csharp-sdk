using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Extensions;
using AmazonDevopsGuru.Core.Models;
using AmazonDevopsGuru.Models.Enums;

namespace AmazonDevopsGuru.Models;

public record ListMonitoredResourcesFilters
{
    /// <summary>
    /// The permission status of a resource.
    /// </summary>
    [JsonPropertyName("ResourcePermission")]
    public required ResourcePermission ResourcePermission
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of resource that you wish to retrieve, such as log groups.
    /// </summary>
    [JsonPropertyName("ResourceTypeFilters")]
    public required IReadOnlyList<ResourceTypeFilter> ResourceTypeFilters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListMonitoredResourcesFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourcePermission.ValueEquals(other.ResourcePermission)
            && ResourceTypeFilters.ValueEquals(other.ResourceTypeFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourcePermission);
        hash.AddValue(ResourceTypeFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
