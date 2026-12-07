using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record ProviderIdNameSpaceConfiguration
{
    /// <summary>
    /// The description of the ID namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Configurations required for the target ID namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerTargetConfigurationDefinition")]
    public IReadOnlyDictionary<string, JsonElement>? ProviderTargetConfigurationDefinition
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Configurations required for the source ID namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerSourceConfigurationDefinition")]
    public IReadOnlyDictionary<string, JsonElement>? ProviderSourceConfigurationDefinition
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProviderIdNameSpaceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && ProviderTargetConfigurationDefinition.ValueEquals(other.ProviderTargetConfigurationDefinition)
            && ProviderSourceConfigurationDefinition.ValueEquals(other.ProviderSourceConfigurationDefinition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(ProviderTargetConfigurationDefinition);
        hash.AddValue(ProviderSourceConfigurationDefinition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
