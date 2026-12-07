using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Schemas;

/// <summary>
/// The inputs of the UpdateSchemaMapping operation.
/// </summary>
public sealed record UpdateSchemaMappingRequest
{
    /// <summary>
    /// The name of the schema. There can't be multiple SchemaMappings with the same name.
    /// </summary>
    public required string SchemaName { get; init; }

    public SchemasRequestUpdateSchemaMapping? Body { get; init; }
}
