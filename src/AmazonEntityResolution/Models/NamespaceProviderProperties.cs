using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record NamespaceProviderProperties
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the provider service.
    /// </summary>
    [JsonPropertyName("providerServiceArn")]
    public required string ProviderServiceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An object which defines any additional configurations required by the provider service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerConfiguration")]
    public IReadOnlyDictionary<string, JsonElement>? ProviderConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NamespaceProviderProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProviderServiceArn.ValueEquals(other.ProviderServiceArn)
            && ProviderConfiguration.ValueEquals(other.ProviderConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProviderServiceArn);
        hash.AddValue(ProviderConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
