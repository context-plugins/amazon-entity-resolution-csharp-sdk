using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RuleDefinitionTypeAwsEntityResolutionIdnamespacesApi>))]
public sealed class RuleDefinitionTypeAwsEntityResolutionIdnamespacesApi : OpenStringEnum<RuleDefinitionTypeAwsEntityResolutionIdnamespacesApi>
{
    private RuleDefinitionTypeAwsEntityResolutionIdnamespacesApi(string value) : base(value)
    {
    }

    public static readonly RuleDefinitionTypeAwsEntityResolutionIdnamespacesApi Source = new("SOURCE");

    public static readonly RuleDefinitionTypeAwsEntityResolutionIdnamespacesApi Target = new("TARGET");

    public TResult Match<TResult>(Func<TResult> onSource, Func<TResult> onTarget, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Source => onSource(),
            _ when this == Target => onTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onSource, Action onTarget, Action<string> otherwise)
    {
        if (this == Source) onSource();
        else if (this == Target) onTarget();
        else otherwise(Value);
    }
}
