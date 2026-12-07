namespace AmazonEntityResolution.Requests.Idmappingworkflows;

/// <summary>
/// The inputs of the GetIdMappingWorkflow operation.
/// </summary>
public sealed record GetIdMappingWorkflowRequest
{
    /// <summary>
    /// The name of the workflow.
    /// </summary>
    public required string WorkflowName { get; init; }
}
