using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Policies;

/// <summary>
/// The inputs of the AddPolicyStatement operation.
/// </summary>
public sealed record AddPolicyStatementRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource that will be accessed by the principal.
    /// </summary>
    public required string Arn { get; init; }

    /// <summary>
    /// A statement identifier that differentiates the statement from others in the same policy.
    /// </summary>
    public required string StatementId { get; init; }

    public PoliciesRequest? Body { get; init; }
}
