using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Operations;

/// <summary>
/// The inputs of the GenerateMatchId operation.
/// </summary>
public sealed record GenerateMatchIdRequest
{
    /// <summary>
    /// The name of the rule-based matching workflow.
    /// </summary>
    public required string WorkflowName { get; init; }

    public MatchingworkflowsGenerateMatchesRequest? Body { get; init; }
}
