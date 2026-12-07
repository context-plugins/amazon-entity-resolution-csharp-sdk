using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Idmappingworkflows;

/// <summary>
/// The inputs of the CreateIdMappingWorkflow operation.
/// </summary>
public sealed record CreateIdMappingWorkflowRequest
{
    public IdmappingworkflowsRequest? Body { get; init; }
}
