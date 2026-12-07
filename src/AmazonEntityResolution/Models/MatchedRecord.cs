using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record MatchedRecord
{
    /// <summary>
    /// The input source ARN of the matched record.
    /// </summary>
    [JsonPropertyName("inputSourceARN")]
    public required string InputSourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The record ID of the matched record.
    /// </summary>
    [JsonPropertyName("recordId")]
    public required string RecordId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
