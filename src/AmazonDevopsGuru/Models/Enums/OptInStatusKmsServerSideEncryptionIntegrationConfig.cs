using System;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Enum;

namespace AmazonDevopsGuru.Models.Enums;

/// <summary>
/// Specifies if DevOps Guru is enabled for KMS integration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OptInStatusKmsServerSideEncryptionIntegrationConfig>))]
public sealed class OptInStatusKmsServerSideEncryptionIntegrationConfig : OpenStringEnum<OptInStatusKmsServerSideEncryptionIntegrationConfig>
{
    private OptInStatusKmsServerSideEncryptionIntegrationConfig(string value) : base(value)
    {
    }

    public static readonly OptInStatusKmsServerSideEncryptionIntegrationConfig Enabled = new("ENABLED");

    public static readonly OptInStatusKmsServerSideEncryptionIntegrationConfig Disabled = new("DISABLED");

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
