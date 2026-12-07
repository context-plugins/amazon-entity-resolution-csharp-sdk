using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The set of rules you can use in an ID mapping workflow. The limitations specified for the source or target to define the match rules must be compatible.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleDefinitionType>))]
public sealed class RuleDefinitionType : OpenStringEnum<RuleDefinitionType>
{
    private RuleDefinitionType(string value) : base(value)
    {
    }

    public static readonly RuleDefinitionType Source = new("SOURCE");

    public static readonly RuleDefinitionType Target = new("TARGET");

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
