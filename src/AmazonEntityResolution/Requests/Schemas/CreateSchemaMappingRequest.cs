using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Schemas;

/// <summary>
/// The inputs of the CreateSchemaMapping operation.
/// </summary>
public sealed record CreateSchemaMappingRequest
{
    public SchemasRequest? Body { get; init; }
}
