namespace AmazonEntityResolution.Requests.Matchingworkflows;

/// <summary>
/// The inputs of the ListMatchingWorkflows operation.
/// </summary>
public sealed record ListMatchingWorkflowsRequest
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
