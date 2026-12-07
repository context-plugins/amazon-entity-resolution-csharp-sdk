using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record MatchingConfig
{
    /// <summary>
    /// Enables transitive matching for the rule-based matching workflow. When enabled, records that match through different rules are grouped together into the same match group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableTransitiveMatching")]
    public bool? EnableTransitiveMatching { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
