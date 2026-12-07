using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record MatchGroup
{
    /// <summary>
    /// The matched records.
    /// </summary>
    [JsonPropertyName("records")]
    public required IReadOnlyList<MatchedRecord> Records
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The match ID.
    /// </summary>
    [JsonPropertyName("matchId")]
    public required string MatchId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The match rule of the match group.
    /// </summary>
    [JsonPropertyName("matchRule")]
    public required string MatchRule
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MatchGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Records.ValueEquals(other.Records)
            && MatchId.ValueEquals(other.MatchId)
            && MatchRule.ValueEquals(other.MatchRule)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Records);
        hash.AddValue(MatchId);
        hash.AddValue(MatchRule);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
