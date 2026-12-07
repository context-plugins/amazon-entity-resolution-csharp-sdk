using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record ResolutionTechniques
{
    /// <summary>
    /// The type of matching workflow to create. Specify one of the following types: RULE_MATCHING: Match records using configurable rule-based criteria ML_MATCHING: Match records using machine learning models PROVIDER: Match records using a third-party matching provider
    /// </summary>
    [JsonPropertyName("resolutionType")]
    public required ResolutionType ResolutionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleBasedProperties")]
    public RuleBasedProperties? RuleBasedProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleConditionProperties")]
    public RuleConditionProperties? RuleConditionProperties { get; init; }

    /// <summary>
    /// Specifies whether real-time matching is enabled for the rule-based matching workflow. When you enable real-time matching, you can use the GenerateMatchId operation with the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableRealTimeMatching")]
    public bool? EnableRealTimeMatching { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerProperties")]
    public ProviderProperties? ProviderProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
