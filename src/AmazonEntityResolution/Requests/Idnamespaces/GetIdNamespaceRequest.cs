namespace AmazonEntityResolution.Requests.Idnamespaces;

/// <summary>
/// The inputs of the GetIdNamespace operation.
/// </summary>
public sealed record GetIdNamespaceRequest
{
    /// <summary>
    /// The name of the ID namespace.
    /// </summary>
    public required string IdNamespaceName { get; init; }
}
