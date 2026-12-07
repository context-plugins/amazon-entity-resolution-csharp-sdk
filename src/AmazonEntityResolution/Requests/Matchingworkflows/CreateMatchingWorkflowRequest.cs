using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Matchingworkflows;

/// <summary>
/// The inputs of the CreateMatchingWorkflow operation.
/// </summary>
public sealed record CreateMatchingWorkflowRequest
{
    public MatchingworkflowsRequest? Body { get; init; }
}
