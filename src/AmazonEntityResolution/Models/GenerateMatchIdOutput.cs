using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record GenerateMatchIdOutput
{
    /// <summary>
    /// The match groups from the generated match ID.
    /// </summary>
    [JsonPropertyName("matchGroups")]
    public required IReadOnlyList<MatchGroup> MatchGroups
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The records that didn't receive a generated Match ID.
    /// </summary>
    [JsonPropertyName("failedRecords")]
    public required IReadOnlyList<FailedRecord> FailedRecords
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GenerateMatchIdOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MatchGroups.ValueEquals(other.MatchGroups)
            && FailedRecords.ValueEquals(other.FailedRecords)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MatchGroups);
        hash.AddValue(FailedRecords);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
