using System.Net.Http;
using AmazonEntityResolution.Api;
using AmazonEntityResolution.Core;
using AmazonEntityResolution.Core.Configuration;
using AmazonEntityResolution.Core.Logging;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution;

/// <summary>
/// Generated from AWS's published Smithy model for AWS EntityResolution. 5 operation(s).
/// </summary>
public sealed class AmazonEntityResolutionClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonEntityResolutionClient(HttpClient httpClient, AmazonEntityResolutionClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonEntityResolutionClient/2018-05-10 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-05-10"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_ENTITY_RESOLUTION_LOG"),
            "AmazonEntityResolutionClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Idmappingworkflows Idmappingworkflows => field ??= new Idmappingworkflows(_rawClient, _server, _auth);

    public Idnamespaces Idnamespaces => field ??= new Idnamespaces(_rawClient, _server, _auth);

    public Jobs Jobs => field ??= new Jobs(_rawClient, _server, _auth);

    public Matchingworkflows Matchingworkflows => field ??= new Matchingworkflows(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Policies Policies => field ??= new Policies(_rawClient, _server, _auth);

    public Schemas Schemas => field ??= new Schemas(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
