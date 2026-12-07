using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Models;

namespace AmazonDevopsGuru.Models;

public record NotificationChannel
{
    /// <summary>
    /// The ID of a notification channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Config")]
    public NotificationChannelConfig? Config { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
