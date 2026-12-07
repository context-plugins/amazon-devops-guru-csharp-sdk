using System;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Enum;

namespace AmazonDevopsGuru.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusSearchOrganizationInsightsFilters>))]
public sealed class StatusSearchOrganizationInsightsFilters : OpenStringEnum<StatusSearchOrganizationInsightsFilters>
{
    private StatusSearchOrganizationInsightsFilters(string value) : base(value)
    {
    }

    public static readonly StatusSearchOrganizationInsightsFilters Ongoing = new("ONGOING");

    public static readonly StatusSearchOrganizationInsightsFilters Closed = new("CLOSED");

    public TResult Match<TResult>(Func<TResult> onOngoing, Func<TResult> onClosed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ongoing => onOngoing(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onOngoing, Action onClosed, Action<string> otherwise)
    {
        if (this == Ongoing) onOngoing();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
