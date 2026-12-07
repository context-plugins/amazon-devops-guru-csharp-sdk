using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Extensions;
using AmazonDevopsGuru.Core.Models;
using AmazonDevopsGuru.Models.Enums;

namespace AmazonDevopsGuru.Models;

public record Event
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceCollection")]
    public ResourceCollection? ResourceCollection { get; init; }

    /// <summary>
    /// The ID of the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// A Timestamp that specifies the time the event occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Time")]
    public DateTimeOffset? Time { get; init; }

    /// <summary>
    /// The Amazon Web Services source that emitted the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventSource")]
    public string? EventSource { get; init; }

    /// <summary>
    /// The name of the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The source, AWS_CLOUD_TRAIL or AWS_CODE_DEPLOY, where DevOps Guru analysis found the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSource")]
    public DataSource? DataSource { get; init; }

    /// <summary>
    /// The class of the event. The class specifies what the event is related to, such as an infrastructure change, a deployment, or a schema change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventClass")]
    public EventClass? EventClass { get; init; }

    /// <summary>
    /// An EventResource object that contains information about the resource that emitted the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<EventResource>? Resources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Event? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceCollection.ValueEquals(other.ResourceCollection)
            && Id.ValueEquals(other.Id)
            && Time.ValueEquals(other.Time)
            && EventSource.ValueEquals(other.EventSource)
            && Name.ValueEquals(other.Name)
            && DataSource.ValueEquals(other.DataSource)
            && EventClass.ValueEquals(other.EventClass)
            && Resources.ValueEquals(other.Resources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceCollection);
        hash.AddValue(Id);
        hash.AddValue(Time);
        hash.AddValue(EventSource);
        hash.AddValue(Name);
        hash.AddValue(DataSource);
        hash.AddValue(EventClass);
        hash.AddValue(Resources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
