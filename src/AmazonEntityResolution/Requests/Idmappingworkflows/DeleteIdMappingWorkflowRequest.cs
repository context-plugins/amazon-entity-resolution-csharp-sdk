namespace AmazonEntityResolution.Requests.Idmappingworkflows;

/// <summary>
/// The inputs of the DeleteIdMappingWorkflow operation.
/// </summary>
public sealed record DeleteIdMappingWorkflowRequest
{
    /// <summary>
    /// The name of the workflow to be deleted.
    /// </summary>
    public required string WorkflowName { get; init; }
}
