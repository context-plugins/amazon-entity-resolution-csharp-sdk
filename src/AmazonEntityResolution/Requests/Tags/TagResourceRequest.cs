using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Tags;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    /// <summary>
    /// The ARN of the resource for which you want to view tags.
    /// </summary>
    public required string ResourceArn { get; init; }

    public ListTagsForResourceOutput? Body { get; init; }
}
