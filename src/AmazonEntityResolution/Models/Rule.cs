using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record Rule
{
    /// <summary>
    /// A name for the matching rule.
    /// </summary>
    [JsonPropertyName("ruleName")]
    public required string RuleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of MatchingKeys. The MatchingKeys must have been defined in the SchemaMapping. Two records are considered to match according to this rule if all of the MatchingKeys match.
    /// </summary>
    [JsonPropertyName("matchingKeys")]
    public required IReadOnlyList<string> MatchingKeys
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Rule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleName.ValueEquals(other.RuleName)
            && MatchingKeys.ValueEquals(other.MatchingKeys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleName);
        hash.AddValue(MatchingKeys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
