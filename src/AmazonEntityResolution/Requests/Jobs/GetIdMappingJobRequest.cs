namespace AmazonEntityResolution.Requests.Jobs;

/// <summary>
/// The inputs of the GetIdMappingJob operation.
/// </summary>
public sealed record GetIdMappingJobRequest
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
