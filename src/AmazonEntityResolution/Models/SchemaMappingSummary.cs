using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record SchemaMappingSummary
{
    /// <summary>
    /// The name of the schema.
    /// </summary>
    [JsonPropertyName("schemaName")]
    public required string SchemaName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN (Amazon Resource Name) that Entity Resolution generated for the SchemaMapping.
    /// </summary>
    [JsonPropertyName("schemaArn")]
    public required string SchemaArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the SchemaMapping was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the SchemaMapping was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the schema mapping has been applied to a workflow.
    /// </summary>
    [JsonPropertyName("hasWorkflows")]
    public required bool HasWorkflows { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
