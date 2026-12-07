namespace AmazonEntityResolution.Requests.Schemas;

/// <summary>
/// The inputs of the DeleteSchemaMapping operation.
/// </summary>
public sealed record DeleteSchemaMappingRequest
{
    /// <summary>
    /// The name of the schema to delete.
    /// </summary>
    public required string SchemaName { get; init; }
}
