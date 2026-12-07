namespace AmazonEntityResolution.Requests.Schemas;

/// <summary>
/// The inputs of the ListSchemaMappings operation.
/// </summary>
public sealed record ListSchemaMappingsRequest
{
    /// <summary>
    /// The pagination token from the previous API call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of objects returned per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
