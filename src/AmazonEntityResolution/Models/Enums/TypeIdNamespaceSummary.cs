using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The type of ID namespace. There are two types: SOURCE and TARGET. The SOURCE contains configurations for sourceId data that will be processed in an ID mapping workflow. The TARGET contains a configuration of targetId which all sourceIds will resolve to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeIdNamespaceSummary>))]
public sealed class TypeIdNamespaceSummary : OpenStringEnum<TypeIdNamespaceSummary>
{
    private TypeIdNamespaceSummary(string value) : base(value)
    {
    }

    public static readonly TypeIdNamespaceSummary Source = new("SOURCE");

    public static readonly TypeIdNamespaceSummary Target = new("TARGET");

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
