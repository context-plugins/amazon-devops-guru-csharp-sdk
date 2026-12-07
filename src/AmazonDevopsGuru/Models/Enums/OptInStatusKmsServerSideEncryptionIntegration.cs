using System;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Enum;

namespace AmazonDevopsGuru.Models.Enums;

/// <summary>
/// Specifies if DevOps Guru is enabled for customer managed keys.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OptInStatusKmsServerSideEncryptionIntegration>))]
public sealed class OptInStatusKmsServerSideEncryptionIntegration : OpenStringEnum<OptInStatusKmsServerSideEncryptionIntegration>
{
    private OptInStatusKmsServerSideEncryptionIntegration(string value) : base(value)
    {
    }

    public static readonly OptInStatusKmsServerSideEncryptionIntegration Enabled = new("ENABLED");

    public static readonly OptInStatusKmsServerSideEncryptionIntegration Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
