using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ProviderEndpointConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("marketplaceConfiguration")]
    public ProviderMarketplaceConfiguration? MarketplaceConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
