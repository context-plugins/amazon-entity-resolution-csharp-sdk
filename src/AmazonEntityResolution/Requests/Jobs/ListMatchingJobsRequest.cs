namespace AmazonEntityResolution.Requests.Jobs;

/// <summary>
/// The inputs of the ListMatchingJobs operation.
/// </summary>
public sealed record ListMatchingJobsRequest
{
    /// <summary>
    /// The name of the workflow to be retrieved.
    /// </summary>
    public required string WorkflowName { get; init; }

    /// <summary>
    /// The pagination token from the previous API call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of objects returned per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
