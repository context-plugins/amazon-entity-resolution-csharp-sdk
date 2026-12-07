namespace AmazonEntityResolution.Requests.Matchingworkflows;

/// <summary>
/// The inputs of the DeleteMatchingWorkflow operation.
/// </summary>
public sealed record DeleteMatchingWorkflowRequest
{
    /// <summary>
    /// The name of the workflow to be retrieved.
    /// </summary>
    public required string WorkflowName { get; init; }
}
