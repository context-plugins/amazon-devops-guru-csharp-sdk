using System;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Enum;

namespace AmazonDevopsGuru.Models.Enums;

/// <summary>
/// The type of insights you are searching for (REACTIVE or PROACTIVE).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeOrganizationInsightsSearchRequest>))]
public sealed class TypeOrganizationInsightsSearchRequest : OpenStringEnum<TypeOrganizationInsightsSearchRequest>
{
    private TypeOrganizationInsightsSearchRequest(string value) : base(value)
    {
    }

    public static readonly TypeOrganizationInsightsSearchRequest Reactive = new("REACTIVE");

    public static readonly TypeOrganizationInsightsSearchRequest Proactive = new("PROACTIVE");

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
