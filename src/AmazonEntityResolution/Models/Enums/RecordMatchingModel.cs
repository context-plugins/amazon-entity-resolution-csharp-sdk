using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The type of matching record that is allowed to be used in an ID mapping workflow. If the value is set to ONE_SOURCE_TO_ONE_TARGET, only one record in the source can be matched to the same record in the target. If the value is set to MANY_SOURCE_TO_ONE_TARGET, multiple records in the source can be matched to one record in the target.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecordMatchingModel>))]
public sealed class RecordMatchingModel : OpenStringEnum<RecordMatchingModel>
{
    private RecordMatchingModel(string value) : base(value)
    {
    }

    public static readonly RecordMatchingModel OneSourceToOneTarget = new("ONE_SOURCE_TO_ONE_TARGET");

    public static readonly RecordMatchingModel ManySourceToOneTarget = new("MANY_SOURCE_TO_ONE_TARGET");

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
