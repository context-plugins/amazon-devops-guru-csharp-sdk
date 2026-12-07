using System;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Enum;

namespace AmazonDevopsGuru.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SeveritySearchInsightsFilters>))]
public sealed class SeveritySearchInsightsFilters : OpenStringEnum<SeveritySearchInsightsFilters>
{
    private SeveritySearchInsightsFilters(string value) : base(value)
    {
    }

    public static readonly SeveritySearchInsightsFilters Low = new("LOW");

    public static readonly SeveritySearchInsightsFilters Medium = new("MEDIUM");

    public static readonly SeveritySearchInsightsFilters High = new("HIGH");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
