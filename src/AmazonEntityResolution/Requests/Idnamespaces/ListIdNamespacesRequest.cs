namespace AmazonEntityResolution.Requests.Idnamespaces;

/// <summary>
/// The inputs of the ListIdNamespaces operation.
/// </summary>
public sealed record ListIdNamespacesRequest
{
    /// <summary>
    /// The pagination token from the previous API call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of IdNamespace objects returned per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
