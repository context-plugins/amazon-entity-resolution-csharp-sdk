namespace AmazonEntityResolution.Requests.Matchingworkflows;

/// <summary>
/// The inputs of the StartMatchingJob2 operation.
/// </summary>
public sealed record StartMatchingJob2Request
{
    /// <summary>
    /// The name of the matching job to be retrieved.
    /// </summary>
    public required string WorkflowName { get; init; }
}
