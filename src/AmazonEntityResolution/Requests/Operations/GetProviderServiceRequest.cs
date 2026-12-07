namespace AmazonEntityResolution.Requests.Operations;

/// <summary>
/// The inputs of the GetProviderService operation.
/// </summary>
public sealed record GetProviderServiceRequest
{
    /// <summary>
    /// The name of the provider. This name is typically the company name.
    /// </summary>
    public required string ProviderName { get; init; }

    /// <summary>
    /// The ARN (Amazon Resource Name) of the product that the provider service provides.
    /// </summary>
    public required string ProviderServiceName { get; init; }
}
