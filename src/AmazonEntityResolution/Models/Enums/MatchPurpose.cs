using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// An indicator of whether to generate IDs and index the data or not. If you choose IDENTIFIER_GENERATION, the process generates IDs and indexes the data. If you choose INDEXING, the process indexes the data without generating IDs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MatchPurpose>))]
public sealed class MatchPurpose : OpenStringEnum<MatchPurpose>
{
    private MatchPurpose(string value) : base(value)
    {
    }

    public static readonly MatchPurpose IdentifierGeneration = new("IDENTIFIER_GENERATION");

    public static readonly MatchPurpose Indexing = new("INDEXING");

    public TResult Match<TResult>(Func<TResult> onIdentifierGeneration,
        Func<TResult> onIndexing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IdentifierGeneration => onIdentifierGeneration(),
            _ when this == Indexing => onIndexing(),
            _ => otherwise(Value)
        };

    public void Match(Action onIdentifierGeneration, Action onIndexing, Action<string> otherwise)
    {
        if (this == IdentifierGeneration) onIdentifierGeneration();
        else if (this == Indexing) onIndexing();
        else otherwise(Value);
    }
}
