using System.Net.Http;
using AmazonAppsync.Api;
using AmazonAppsync.Core;
using AmazonAppsync.Core.Configuration;
using AmazonAppsync.Core.Logging;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync;

/// <summary>
/// Generated from AWS's published Smithy model for AWS AppSync. 4 operation(s).
/// </summary>
public sealed class AmazonAppsyncClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonAppsyncClient(HttpClient httpClient, AmazonAppsyncClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonAppsyncClient/2017-07-25 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2017-07-25"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_APPSYNC_LOG"),
            "AmazonAppsyncClient",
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

    public ApiKeys ApiKeys => field ??= new ApiKeys(_rawClient, _server, _auth);

    public Apicaches Apicaches => field ??= new Apicaches(_rawClient, _server, _auth);

    public Apis Apis => field ??= new Apis(_rawClient, _server, _auth);

    public Channelnamespaces Channelnamespaces => field ??= new Channelnamespaces(_rawClient, _server, _auth);

    public DataSources DataSources => field ??= new DataSources(_rawClient, _server, _auth);

    public DomainNames DomainNames => field ??= new DomainNames(_rawClient, _server, _auth);

    public Functions Functions => field ??= new Functions(_rawClient, _server, _auth);

    public GraphqlApis GraphqlApis => field ??= new GraphqlApis(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Resolvers Resolvers => field ??= new Resolvers(_rawClient, _server, _auth);

    public Schema Schema => field ??= new Schema(_rawClient, _server, _auth);

    public Sourceapiassociations Sourceapiassociations =>
        field ??= new Sourceapiassociations(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public Types Types => field ??= new Types(_rawClient, _server, _auth);
}
