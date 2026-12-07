namespace AmazonEntityResolution.Requests.Schemas;

/// <summary>
/// The inputs of the GetSchemaMapping operation.
/// </summary>
public sealed record GetSchemaMappingRequest
{
    /// <summary>
    /// The name of the schema to be retrieved.
    /// </summary>
    public required string SchemaName { get; init; }
}
