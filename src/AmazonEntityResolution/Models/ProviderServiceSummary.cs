using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record ProviderServiceSummary
{
    /// <summary>
    /// The ARN (Amazon Resource Name) that Entity Resolution generated for the providerService.
    /// </summary>
    [JsonPropertyName("providerServiceArn")]
    public required string ProviderServiceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The display name of the provider service.
    /// </summary>
    [JsonPropertyName("providerServiceDisplayName")]
    public required string ProviderServiceDisplayName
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
    /// The type of provider service.
    /// </summary>
    [JsonPropertyName("providerServiceType")]
    public required ProviderServiceType ProviderServiceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
