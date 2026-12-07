namespace AmazonEntityResolution.Requests.Policies;

/// <summary>
/// The inputs of the DeletePolicyStatement operation.
/// </summary>
public sealed record DeletePolicyStatementRequest
{
    /// <summary>
    /// The ARN of the resource for which the policy need to be deleted.
    /// </summary>
    public required string Arn { get; init; }

    /// <summary>
    /// A statement identifier that differentiates the statement from others in the same policy.
    /// </summary>
    public required string StatementId { get; init; }
}
