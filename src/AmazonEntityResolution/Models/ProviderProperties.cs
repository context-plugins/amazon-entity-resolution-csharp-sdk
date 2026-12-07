using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record ProviderProperties
{
    /// <summary>
    /// The ARN of the provider service.
    /// </summary>
    [JsonPropertyName("providerServiceArn")]
    public required string ProviderServiceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The required configuration fields to use with the provider service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerConfiguration")]
    public IReadOnlyDictionary<string, JsonElement>? ProviderConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intermediateSourceConfiguration")]
    public IntermediateSourceConfiguration? IntermediateSourceConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProviderProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProviderServiceArn.ValueEquals(other.ProviderServiceArn)
            && ProviderConfiguration.ValueEquals(other.ProviderConfiguration)
            && IntermediateSourceConfiguration.ValueEquals(other.IntermediateSourceConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProviderServiceArn);
        hash.AddValue(ProviderConfiguration);
        hash.AddValue(IntermediateSourceConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
