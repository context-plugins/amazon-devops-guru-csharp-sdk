using System;
using System.Text.Json.Serialization;
using AmazonDevopsGuru.Core.Enum;

namespace AmazonDevopsGuru.Models.Enums;

/// <summary>
/// The source, AWS_CLOUD_TRAIL or AWS_CODE_DEPLOY, of the events you want returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataSourceListEventsFilters>))]
public sealed class DataSourceListEventsFilters : OpenStringEnum<DataSourceListEventsFilters>
{
    private DataSourceListEventsFilters(string value) : base(value)
    {
    }

    public static readonly DataSourceListEventsFilters AwsCloudTrail = new("AWS_CLOUD_TRAIL");

    public static readonly DataSourceListEventsFilters AwsCodeDeploy = new("AWS_CODE_DEPLOY");

    public TResult Match<TResult>(Func<TResult> onAwsCloudTrail,
        Func<TResult> onAwsCodeDeploy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCloudTrail => onAwsCloudTrail(),
            _ when this == AwsCodeDeploy => onAwsCodeDeploy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloudTrail, Action onAwsCodeDeploy, Action<string> otherwise)
    {
        if (this == AwsCloudTrail) onAwsCloudTrail();
        else if (this == AwsCodeDeploy) onAwsCodeDeploy();
        else otherwise(Value);
    }
}
