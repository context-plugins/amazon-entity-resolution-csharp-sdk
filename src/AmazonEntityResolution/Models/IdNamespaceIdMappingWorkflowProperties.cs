using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record IdNamespaceIdMappingWorkflowProperties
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
    public NamespaceRuleBasedProperties? RuleBasedProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerProperties")]
    public NamespaceProviderProperties? ProviderProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
