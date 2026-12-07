using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Jobs;

/// <summary>
/// The inputs of the StartIdMappingJob operation.
/// </summary>
public sealed record StartIdMappingJobRequest
{
    /// <summary>
    /// The name of the ID mapping job to be retrieved.
    /// </summary>
    public required string WorkflowName { get; init; }

    public IdmappingworkflowsJobsRequest? Body { get; init; }
}
