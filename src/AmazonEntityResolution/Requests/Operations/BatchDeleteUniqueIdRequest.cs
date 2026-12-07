using System.Collections.Generic;

namespace AmazonEntityResolution.Requests.Operations;

/// <summary>
/// The inputs of the BatchDeleteUniqueId operation.
/// </summary>
public sealed record BatchDeleteUniqueIdRequest
{
    /// <summary>
    /// The name of the workflow.
    /// </summary>
    public required string WorkflowName { get; init; }

    /// <summary>
    /// The unique IDs to delete.
    /// </summary>
    public required IReadOnlyList<string> UniqueIds { get; init; }

    /// <summary>
    /// The input source for the batch delete unique ID operation.
    /// </summary>
    public string? InputSource { get; init; }
}
