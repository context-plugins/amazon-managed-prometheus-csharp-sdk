using System.Net.Http;
using AmazonManagedPrometheus.Api;
using AmazonManagedPrometheus.Core;
using AmazonManagedPrometheus.Core.Configuration;
using AmazonManagedPrometheus.Core.Logging;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Prometheus Service. 5 operation(s).
/// </summary>
public sealed class AmazonManagedPrometheusClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonManagedPrometheusClient(HttpClient httpClient, AmazonManagedPrometheusClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonManagedPrometheusClient/2020-08-01 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2020-08-01"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_MANAGED_PROMETHEUS_LOG"),
            "AmazonManagedPrometheusClient",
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

    public Anomalydetectors Anomalydetectors => field ??= new Anomalydetectors(_rawClient, _server, _auth);

    public LoggingApi LoggingApi => field ??= new LoggingApi(_rawClient, _server, _auth);

    public LoggingConfiguration LoggingConfiguration => field ??= new LoggingConfiguration(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Policy Policy => field ??= new Policy(_rawClient, _server, _auth);

    public Scrapers Scrapers => field ??= new Scrapers(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public Workspaces Workspaces => field ??= new Workspaces(_rawClient, _server, _auth);
}
