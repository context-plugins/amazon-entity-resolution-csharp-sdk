using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RecordMatchingModelAwsEntityResolutionIdnamespacesApi>))]
public sealed class RecordMatchingModelAwsEntityResolutionIdnamespacesApi : OpenStringEnum<RecordMatchingModelAwsEntityResolutionIdnamespacesApi>
{
    private RecordMatchingModelAwsEntityResolutionIdnamespacesApi(string value) : base(value)
    {
    }

    public static readonly RecordMatchingModelAwsEntityResolutionIdnamespacesApi OneSourceToOneTarget = new(
        "ONE_SOURCE_TO_ONE_TARGET");

    public static readonly RecordMatchingModelAwsEntityResolutionIdnamespacesApi ManySourceToOneTarget = new(
        "MANY_SOURCE_TO_ONE_TARGET");

    public TResult Match<TResult>(Func<TResult> onOneSourceToOneTarget,
        Func<TResult> onManySourceToOneTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OneSourceToOneTarget => onOneSourceToOneTarget(),
            _ when this == ManySourceToOneTarget => onManySourceToOneTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onOneSourceToOneTarget, Action onManySourceToOneTarget, Action<string> otherwise)
    {
        if (this == OneSourceToOneTarget) onOneSourceToOneTarget();
        else if (this == ManySourceToOneTarget) onManySourceToOneTarget();
        else otherwise(Value);
    }
}
