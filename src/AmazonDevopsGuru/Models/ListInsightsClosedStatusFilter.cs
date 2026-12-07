using System;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Models;
using AmazonDevopsGuru.Models.Enums;

namespace AmazonDevopsGuru.Models;

public record ListInsightsClosedStatusFilter
{
    /// <summary>
    /// Use to filter for either REACTIVE or PROACTIVE insights.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeAmazonDevOpsGuruInsightsApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("EndTimeRange")]
    public required EndTimeRange EndTimeRange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
