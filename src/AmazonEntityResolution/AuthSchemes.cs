using AmazonEntityResolution.Core;
using AmazonEntityResolution.Core.Authentication;
using AmazonEntityResolution.Core.Authentication.ApiKey;

namespace AmazonEntityResolution;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonEntityResolutionClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_ENTITY_RESOLUTION_SIGV4"));
    }
}
