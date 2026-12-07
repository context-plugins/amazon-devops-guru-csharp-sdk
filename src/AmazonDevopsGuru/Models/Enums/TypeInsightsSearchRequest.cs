using System;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Enum;

namespace AmazonDevopsGuru.Models.Enums;

/// <summary>
/// The type of insights you are searching for (REACTIVE or PROACTIVE).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeInsightsSearchRequest>))]
public sealed class TypeInsightsSearchRequest : OpenStringEnum<TypeInsightsSearchRequest>
{
    private TypeInsightsSearchRequest(string value) : base(value)
    {
    }

    public static readonly TypeInsightsSearchRequest Reactive = new("REACTIVE");

    public static readonly TypeInsightsSearchRequest Proactive = new("PROACTIVE");

    public TResult Match<TResult>(Func<TResult> onReactive,
        Func<TResult> onProactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Reactive => onReactive(),
            _ when this == Proactive => onProactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onReactive, Action onProactive, Action<string> otherwise)
    {
        if (this == Reactive) onReactive();
        else if (this == Proactive) onProactive();
        else otherwise(Value);
    }
}
