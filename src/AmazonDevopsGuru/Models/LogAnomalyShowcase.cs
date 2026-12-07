using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Extensions;
using AmazonDevopsGuru.Core.Models;

namespace AmazonDevopsGuru.Models;

public record LogAnomalyShowcase
{
    /// <summary>
    /// A list of anomalous log events that may be related.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogAnomalyClasses")]
    public IReadOnlyList<LogAnomalyClass>? LogAnomalyClasses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LogAnomalyShowcase? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LogAnomalyClasses.ValueEquals(other.LogAnomalyClasses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LogAnomalyClasses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
