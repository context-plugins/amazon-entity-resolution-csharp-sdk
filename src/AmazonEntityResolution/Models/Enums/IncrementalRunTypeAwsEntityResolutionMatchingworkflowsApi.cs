using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The type of incremental run. The only valid value is IMMEDIATE. This appears as "Automatic" in the console. For workflows where resolutionType is PROVIDER, incremental processing is not supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IncrementalRunTypeAwsEntityResolutionMatchingworkflowsApi>))]
public sealed class IncrementalRunTypeAwsEntityResolutionMatchingworkflowsApi : OpenStringEnum<IncrementalRunTypeAwsEntityResolutionMatchingworkflowsApi>
{
    private IncrementalRunTypeAwsEntityResolutionMatchingworkflowsApi(string value) : base(value)
    {
    }

    public static readonly IncrementalRunTypeAwsEntityResolutionMatchingworkflowsApi Immediate = new("IMMEDIATE");

    public TResult Match<TResult>(Func<TResult> onImmediate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Immediate => onImmediate(),
            _ => otherwise(Value)
        };

    public void Match(Action onImmediate, Action<string> otherwise)
    {
        if (this == Immediate) onImmediate();
        else otherwise(Value);
    }
}
