using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record DeleteUniqueIdError
{
    /// <summary>
    /// The unique ID that couldn't be deleted.
    /// </summary>
    [JsonPropertyName("uniqueId")]
    public required string UniqueId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The error type for the delete unique ID operation. The SERVICE_ERROR value indicates that an internal service-side problem occurred during the deletion operation. The VALIDATION_ERROR value indicates that the deletion operation couldn't complete because of invalid input parameters or data.
    /// </summary>
    [JsonPropertyName("errorType")]
    public required ErrorType ErrorType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
