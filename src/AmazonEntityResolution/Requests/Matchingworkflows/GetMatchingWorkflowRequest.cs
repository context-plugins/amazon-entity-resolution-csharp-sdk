namespace AmazonEntityResolution.Requests.Matchingworkflows;

/// <summary>
/// The inputs of the GetMatchingWorkflow operation.
/// </summary>
public sealed record GetMatchingWorkflowRequest
{
    /// <summary>
    /// The name of the workflow.
    /// </summary>
    public required string WorkflowName { get; init; }
}
