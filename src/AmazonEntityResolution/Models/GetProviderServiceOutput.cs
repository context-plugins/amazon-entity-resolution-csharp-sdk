using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record GetProviderServiceOutput
{
    /// <summary>
    /// The name of the provider. This name is typically the company name.
    /// </summary>
    [JsonPropertyName("providerName")]
    public required string ProviderName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the product that the provider service provides.
    /// </summary>
    [JsonPropertyName("providerServiceName")]
    public required string ProviderServiceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display name of the provider service.
    /// </summary>
    [JsonPropertyName("providerServiceDisplayName")]
    public required string ProviderServiceDisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of provider service.
    /// </summary>
    [JsonPropertyName("providerServiceType")]
    public required ProviderServiceType ProviderServiceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN (Amazon Resource Name) that Entity Resolution generated for the provider service.
    /// </summary>
    [JsonPropertyName("providerServiceArn")]
    public required string ProviderServiceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The definition of the provider configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerConfigurationDefinition")]
    public IReadOnlyDictionary<string, JsonElement>? ProviderConfigurationDefinition
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerIdNameSpaceConfiguration")]
    public ProviderIdNameSpaceConfiguration? ProviderIdNameSpaceConfiguration { get; init; }

    /// <summary>
    /// Provider service job configurations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerJobConfiguration")]
    public IReadOnlyDictionary<string, JsonElement>? ProviderJobConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("providerEndpointConfiguration")]
    public required ProviderEndpointConfiguration ProviderEndpointConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether output data from the provider is anonymized. A value of TRUE means the output will be anonymized and you can't relate the data that comes back from the provider to the identifying input. A value of FALSE means the output won't be anonymized and you can relate the data that comes back from the provider to your source data.
    /// </summary>
    [JsonPropertyName("anonymizedOutput")]
    public required bool AnonymizedOutput { get; init; }

    /// <summary>
    /// The definition of the provider entity output.
    /// </summary>
    [JsonPropertyName("providerEntityOutputDefinition")]
    public required IReadOnlyDictionary<string, JsonElement> ProviderEntityOutputDefinition
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerIntermediateDataAccessConfiguration")]
    public ProviderIntermediateDataAccessConfiguration? ProviderIntermediateDataAccessConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerComponentSchema")]
    public ProviderComponentSchema? ProviderComponentSchema { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetProviderServiceOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProviderName.ValueEquals(other.ProviderName)
            && ProviderServiceName.ValueEquals(other.ProviderServiceName)
            && ProviderServiceDisplayName.ValueEquals(other.ProviderServiceDisplayName)
            && ProviderServiceType.ValueEquals(other.ProviderServiceType)
            && ProviderServiceArn.ValueEquals(other.ProviderServiceArn)
            && ProviderConfigurationDefinition.ValueEquals(other.ProviderConfigurationDefinition)
            && ProviderIdNameSpaceConfiguration.ValueEquals(other.ProviderIdNameSpaceConfiguration)
            && ProviderJobConfiguration.ValueEquals(other.ProviderJobConfiguration)
            && ProviderEndpointConfiguration.ValueEquals(other.ProviderEndpointConfiguration)
            && AnonymizedOutput.ValueEquals(other.AnonymizedOutput)
            && ProviderEntityOutputDefinition.ValueEquals(other.ProviderEntityOutputDefinition)
            && ProviderIntermediateDataAccessConfiguration.ValueEquals(
                other.ProviderIntermediateDataAccessConfiguration)
            && ProviderComponentSchema.ValueEquals(other.ProviderComponentSchema)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProviderName);
        hash.AddValue(ProviderServiceName);
        hash.AddValue(ProviderServiceDisplayName);
        hash.AddValue(ProviderServiceType);
        hash.AddValue(ProviderServiceArn);
        hash.AddValue(ProviderConfigurationDefinition);
        hash.AddValue(ProviderIdNameSpaceConfiguration);
        hash.AddValue(ProviderJobConfiguration);
        hash.AddValue(ProviderEndpointConfiguration);
        hash.AddValue(AnonymizedOutput);
        hash.AddValue(ProviderEntityOutputDefinition);
        hash.AddValue(ProviderIntermediateDataAccessConfiguration);
        hash.AddValue(ProviderComponentSchema);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
