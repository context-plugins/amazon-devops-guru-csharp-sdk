using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Extensions;
using AmazonDevopsGuru.Core.Models;
using AmazonDevopsGuru.Models.Enums;

namespace AmazonDevopsGuru.Models;

public record ServiceCollectionAmazonDevOpsGuruOrganizationApi
{
    /// <summary>
    /// An array of strings that each specifies the name of an Amazon Web Services service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceNames")]
    public IReadOnlyList<ServiceNameServiceCollection>? ServiceNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceCollectionAmazonDevOpsGuruOrganizationApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceNames.ValueEquals(other.ServiceNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
