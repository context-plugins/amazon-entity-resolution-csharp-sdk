using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Policies;

/// <summary>
/// The inputs of the PutPolicy operation.
/// </summary>
public sealed record PutPolicyRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource for which the policy needs to be updated.
    /// </summary>
    public required string Arn { get; init; }

    public PoliciesRequestPutPolicy? Body { get; init; }
}
