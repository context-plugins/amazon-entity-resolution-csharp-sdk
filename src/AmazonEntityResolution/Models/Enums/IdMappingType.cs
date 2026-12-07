using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The type of ID mapping.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdMappingType>))]
public sealed class IdMappingType : OpenStringEnum<IdMappingType>
{
    private IdMappingType(string value) : base(value)
    {
    }

    public static readonly IdMappingType Provider = new("PROVIDER");

    public static readonly IdMappingType RuleBased = new("RULE_BASED");

    public TResult Match<TResult>(Func<TResult> onProvider,
        Func<TResult> onRuleBased,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Provider => onProvider(),
            _ when this == RuleBased => onRuleBased(),
            _ => otherwise(Value)
        };

    public void Match(Action onProvider, Action onRuleBased, Action<string> otherwise)
    {
        if (this == Provider) onProvider();
        else if (this == RuleBased) onRuleBased();
        else otherwise(Value);
    }
}
