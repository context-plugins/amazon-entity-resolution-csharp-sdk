namespace AmazonEntityResolution.Requests.Policies;

/// <summary>
/// The inputs of the GetPolicy operation.
/// </summary>
public sealed record GetPolicyRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource for which the policy need to be returned.
    /// </summary>
    public required string Arn { get; init; }
}
