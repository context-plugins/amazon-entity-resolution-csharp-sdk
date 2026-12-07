using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record DeleteIdMappingWorkflowOutput
{
    /// <summary>
    /// A successful operation message.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
