using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record IdMappingTechniques
{
    /// <summary>
    /// The type of ID mapping.
    /// </summary>
    [JsonPropertyName("idMappingType")]
    public required IdMappingType IdMappingType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleBasedProperties")]
    public IdMappingRuleBasedProperties? RuleBasedProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerProperties")]
    public ProviderProperties? ProviderProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
