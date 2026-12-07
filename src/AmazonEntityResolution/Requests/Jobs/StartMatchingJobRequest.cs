namespace AmazonEntityResolution.Requests.Jobs;

/// <summary>
/// The inputs of the StartMatchingJob operation.
/// </summary>
public sealed record StartMatchingJobRequest
{
    /// <summary>
    /// The name of the matching job to be retrieved.
    /// </summary>
    public required string WorkflowName { get; init; }
}
