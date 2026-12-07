using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record NamespaceRuleBasedProperties
{
    /// <summary>
    /// The rules for the ID namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rules")]
    public IReadOnlyList<Rule>? Rules { get; init; }

    /// <summary>
    /// The sets of rules you can use in an ID mapping workflow. The limitations specified for the source and target must be compatible.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleDefinitionTypes")]
    public IReadOnlyList<RuleDefinitionTypeAwsEntityResolutionIdnamespacesApi>? RuleDefinitionTypes { get; init; }

    /// <summary>
    /// The comparison type. You can either choose ONE_TO_ONE or MANY_TO_MANY as the attributeMatchingModel. If you choose ONE_TO_ONE, the system can only match attributes if the sub-types are an exact match. For example, for the Email attribute type, the system will only consider it a match if the value of the Email field of Profile A matches the value of the Email field of Profile B. If you choose MANY_TO_MANY, the system can match attributes across the sub-types of an attribute type. For example, if the value of the Email field of Profile A matches the value of BusinessEmail field of Profile B, the
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributeMatchingModel")]
    public AttributeMatchingModelAwsEntityResolutionIdnamespacesApi? AttributeMatchingModel { get; init; }

    /// <summary>
    /// The type of matching record that is allowed to be used in an ID mapping workflow. If the value is set to ONE_SOURCE_TO_ONE_TARGET, only one record in the source is matched to one record in the target. If the value is set to MANY_SOURCE_TO_ONE_TARGET, all matching records in the source are matched to one record in the target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordMatchingModels")]
    public IReadOnlyList<RecordMatchingModelAwsEntityResolutionIdnamespacesApi>? RecordMatchingModels { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NamespaceRuleBasedProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Rules.ValueEquals(other.Rules)
            && RuleDefinitionTypes.ValueEquals(other.RuleDefinitionTypes)
            && AttributeMatchingModel.ValueEquals(other.AttributeMatchingModel)
            && RecordMatchingModels.ValueEquals(other.RecordMatchingModels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Rules);
        hash.AddValue(RuleDefinitionTypes);
        hash.AddValue(AttributeMatchingModel);
        hash.AddValue(RecordMatchingModels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
