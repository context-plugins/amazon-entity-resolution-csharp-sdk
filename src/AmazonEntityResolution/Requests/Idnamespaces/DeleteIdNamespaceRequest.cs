namespace AmazonEntityResolution.Requests.Idnamespaces;

/// <summary>
/// The inputs of the DeleteIdNamespace operation.
/// </summary>
public sealed record DeleteIdNamespaceRequest
{
    /// <summary>
    /// The name of the ID namespace.
    /// </summary>
    public required string IdNamespaceName { get; init; }
}
