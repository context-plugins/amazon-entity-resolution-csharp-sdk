using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record RuleConditionProperties
{
    /// <summary>
    /// A list of rule objects, each of which have fields ruleName and condition.
    /// </summary>
    [JsonPropertyName("rules")]
    public required IReadOnlyList<RuleCondition> Rules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchingConfig")]
    public MatchingConfig? MatchingConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuleConditionProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Rules.ValueEquals(other.Rules)
            && MatchingConfig.ValueEquals(other.MatchingConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Rules);
        hash.AddValue(MatchingConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
