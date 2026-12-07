using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record CustomerProfilesIntegrationConfig
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Customer Profiles domain where the matched output will be sent.
    /// </summary>
    [JsonPropertyName("domainArn")]
    public required string DomainArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Customer Profiles object type that defines the structure for the matched customer data.
    /// </summary>
    [JsonPropertyName("objectTypeArn")]
    public required string ObjectTypeArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
