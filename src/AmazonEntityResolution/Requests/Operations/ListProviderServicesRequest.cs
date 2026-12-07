namespace AmazonEntityResolution.Requests.Operations;

/// <summary>
/// The inputs of the ListProviderServices operation.
/// </summary>
public sealed record ListProviderServicesRequest
{
    /// <summary>
    /// The pagination token from the previous API call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of objects returned per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The name of the provider. This name is typically the company name.
    /// </summary>
    public string? ProviderName { get; init; }
}
