using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The type of provider service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProviderServiceType>))]
public sealed class ProviderServiceType : OpenStringEnum<ProviderServiceType>
{
    private ProviderServiceType(string value) : base(value)
    {
    }

    public static readonly ProviderServiceType Assignment = new("ASSIGNMENT");

    public static readonly ProviderServiceType IdMapping = new("ID_MAPPING");

    public TResult Match<TResult>(Func<TResult> onAssignment,
        Func<TResult> onIdMapping,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Assignment => onAssignment(),
            _ when this == IdMapping => onIdMapping(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssignment, Action onIdMapping, Action<string> otherwise)
    {
        if (this == Assignment) onAssignment();
        else if (this == IdMapping) onIdMapping();
        else otherwise(Value);
    }
}
