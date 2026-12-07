using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Matchingworkflows;

/// <summary>
/// The inputs of the GetMatchId operation.
/// </summary>
public sealed record GetMatchIdRequest
{
    /// <summary>
    /// The name of the workflow.
    /// </summary>
    public required string WorkflowName { get; init; }

    public MatchingworkflowsMatchesRequest? Body { get; init; }
}
