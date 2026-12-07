using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The status of the batch delete unique ID operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsEntityResolutionOperationsApi>))]
public sealed class StatusAwsEntityResolutionOperationsApi : OpenStringEnum<StatusAwsEntityResolutionOperationsApi>
{
    private StatusAwsEntityResolutionOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsEntityResolutionOperationsApi Completed = new("COMPLETED");

    public static readonly StatusAwsEntityResolutionOperationsApi Accepted = new("ACCEPTED");

    public TResult Match<TResult>(Func<TResult> onCompleted,
        Func<TResult> onAccepted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Completed => onCompleted(),
            _ when this == Accepted => onAccepted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleted, Action onAccepted, Action<string> otherwise)
    {
        if (this == Completed) onCompleted();
        else if (this == Accepted) onAccepted();
        else otherwise(Value);
    }
}
