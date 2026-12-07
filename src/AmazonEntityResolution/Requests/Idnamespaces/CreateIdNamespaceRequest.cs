using AmazonEntityResolution.Models;

namespace AmazonEntityResolution.Requests.Idnamespaces;

/// <summary>
/// The inputs of the CreateIdNamespace operation.
/// </summary>
public sealed record CreateIdNamespaceRequest
{
    public IdnamespacesRequest? Body { get; init; }
}
