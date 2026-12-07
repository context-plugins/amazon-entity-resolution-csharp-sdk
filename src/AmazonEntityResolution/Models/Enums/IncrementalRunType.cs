using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The incremental run type for an ID mapping workflow. It takes only one value: ON_DEMAND. This setting runs the ID mapping workflow when it's manually triggered through the StartIdMappingJob API.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IncrementalRunType>))]
public sealed class IncrementalRunType : OpenStringEnum<IncrementalRunType>
{
    private IncrementalRunType(string value) : base(value)
    {
    }

    public static readonly IncrementalRunType OnDemand = new("ON_DEMAND");

    public TResult Match<TResult>(Func<TResult> onOnDemand, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemand => onOnDemand(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemand, Action<string> otherwise)
    {
        if (this == OnDemand) onOnDemand();
        else otherwise(Value);
    }
}
