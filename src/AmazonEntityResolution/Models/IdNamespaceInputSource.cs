using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record IdNamespaceInputSource
{
    /// <summary>
    /// An Glue table Amazon Resource Name (ARN) or a matching workflow ARN for the input source table.
    /// </summary>
    [JsonPropertyName("inputSourceARN")]
    public required string InputSourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the schema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schemaName")]
    public string? SchemaName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
