using System;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Enum;

namespace AmazonDevopsGuru.Models.Enums;

/// <summary>
/// The status of the anomaly.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantHsabys>))]
public sealed class StatusVariantHsabys : OpenStringEnum<StatusVariantHsabys>
{
    private StatusVariantHsabys(string value) : base(value)
    {
    }

    public static readonly StatusVariantHsabys Ongoing = new("ONGOING");

    public static readonly StatusVariantHsabys Closed = new("CLOSED");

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
