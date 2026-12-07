using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Idnamespaces;

/// <summary>
/// The inputs of the UpdateIdNamespace operation.
/// </summary>
public sealed record UpdateIdNamespaceRequest
{
    /// <summary>
    /// The name of the ID namespace.
    /// </summary>
    public required string IdNamespaceName { get; init; }

    public IdnamespacesRequestUpdateIdNamespace? Body { get; init; }
}
