using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Idmappingworkflows;

/// <summary>
/// The inputs of the UpdateIdMappingWorkflow operation.
/// </summary>
public sealed record UpdateIdMappingWorkflowRequest
{
    /// <summary>
    /// The name of the workflow.
    /// </summary>
    public required string WorkflowName { get; init; }

    public IdmappingworkflowsRequestUpdateIdMappingWorkflow? Body { get; init; }
}
