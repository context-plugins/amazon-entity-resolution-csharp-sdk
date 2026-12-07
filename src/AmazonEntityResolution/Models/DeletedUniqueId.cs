using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record DeletedUniqueId
{
    /// <summary>
    /// The unique ID of the deleted item.
    /// </summary>
    [JsonPropertyName("uniqueId")]
    public required string UniqueId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
