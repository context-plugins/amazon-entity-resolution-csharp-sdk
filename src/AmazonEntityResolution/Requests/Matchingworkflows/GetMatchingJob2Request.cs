namespace AmazonEntityResolution.Requests.Matchingworkflows;

/// <summary>
/// The inputs of the GetMatchingJob2 operation.
/// </summary>
public sealed record GetMatchingJob2Request
{
    /// <summary>
    /// The name of the workflow.
    /// </summary>
    public required string WorkflowName { get; init; }

    /// <summary>
    /// The ID of the job.
    /// </summary>
    public required string JobId { get; init; }
}
