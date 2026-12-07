using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record RuleBasedProperties
{
    /// <summary>
    /// A list of Rule objects, each of which have fields RuleName and MatchingKeys.
    /// </summary>
    [JsonPropertyName("rules")]
    public required IReadOnlyList<Rule> Rules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The comparison type. You can choose ONE_TO_ONE or MANY_TO_MANY as the attributeMatchingModel. If you choose ONE_TO_ONE, the system can only match attributes if the sub-types are an exact match. For example, for the Email attribute type, the system will only consider it a match if the value of the Email field of Profile A matches the value of the Email field of Profile B. If you choose MANY_TO_MANY, the system can match attributes across the sub-types of an attribute type. For example, if the value of the Email field of Profile A and the value of BusinessEmail field of Profile B matches, the tw
    /// </summary>
    [JsonPropertyName("attributeMatchingModel")]
    public required AttributeMatchingModelAwsEntityResolutionMatchingworkflowsApi AttributeMatchingModel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An indicator of whether to generate IDs and index the data or not. If you choose IDENTIFIER_GENERATION, the process generates IDs and indexes the data. If you choose INDEXING, the process indexes the data without generating IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchPurpose")]
    public MatchPurpose? MatchPurpose { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuleBasedProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Rules.ValueEquals(other.Rules)
            && AttributeMatchingModel.ValueEquals(other.AttributeMatchingModel)
            && MatchPurpose.ValueEquals(other.MatchPurpose)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Rules);
        hash.AddValue(AttributeMatchingModel);
        hash.AddValue(MatchPurpose);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
