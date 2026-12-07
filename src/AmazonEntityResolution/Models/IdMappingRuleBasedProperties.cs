using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record IdMappingRuleBasedProperties
{
    /// <summary>
    /// The rules that can be used for ID mapping.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rules")]
    public IReadOnlyList<Rule>? Rules { get; init; }

    /// <summary>
    /// The set of rules you can use in an ID mapping workflow. The limitations specified for the source or target to define the match rules must be compatible.
    /// </summary>
    [JsonPropertyName("ruleDefinitionType")]
    public required RuleDefinitionType RuleDefinitionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The comparison type. You can either choose ONE_TO_ONE or MANY_TO_MANY as the attributeMatchingModel. If you choose ONE_TO_ONE, the system can only match attributes if the sub-types are an exact match. For example, for the Email attribute type, the system will only consider it a match if the value of the Email field of Profile A matches the value of the Email field of Profile B. If you choose MANY_TO_MANY, the system can match attributes across the sub-types of an attribute type. For example, if the value of the Email field of Profile A matches the value of the BusinessEmail field of Profile B,
    /// </summary>
    [JsonPropertyName("attributeMatchingModel")]
    public required AttributeMatchingModel AttributeMatchingModel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of matching record that is allowed to be used in an ID mapping workflow. If the value is set to ONE_SOURCE_TO_ONE_TARGET, only one record in the source can be matched to the same record in the target. If the value is set to MANY_SOURCE_TO_ONE_TARGET, multiple records in the source can be matched to one record in the target.
    /// </summary>
    [JsonPropertyName("recordMatchingModel")]
    public required RecordMatchingModel RecordMatchingModel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdMappingRuleBasedProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Rules.ValueEquals(other.Rules)
            && RuleDefinitionType.ValueEquals(other.RuleDefinitionType)
            && AttributeMatchingModel.ValueEquals(other.AttributeMatchingModel)
            && RecordMatchingModel.ValueEquals(other.RecordMatchingModel)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Rules);
        hash.AddValue(RuleDefinitionType);
        hash.AddValue(AttributeMatchingModel);
        hash.AddValue(RecordMatchingModel);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
