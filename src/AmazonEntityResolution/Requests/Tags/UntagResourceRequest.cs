using System.Collections.Generic;

namespace AmazonEntityResolution.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The ARN of the resource for which you want to untag.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The list of tag keys to remove from the resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
