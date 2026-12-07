using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Matchingworkflows;

/// <summary>
/// The inputs of the UpdateMatchingWorkflow operation.
/// </summary>
public sealed record UpdateMatchingWorkflowRequest
{
    /// <summary>
    /// The name of the workflow to be retrieved.
    /// </summary>
    public required string WorkflowName { get; init; }

    public MatchingworkflowsRequestUpdateMatchingWorkflow? Body { get; init; }
}
