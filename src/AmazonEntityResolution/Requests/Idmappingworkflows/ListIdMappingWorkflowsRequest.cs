namespace AmazonEntityResolution.Requests.Idmappingworkflows;

/// <summary>
/// The inputs of the ListIdMappingWorkflows operation.
/// </summary>
public sealed record ListIdMappingWorkflowsRequest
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
