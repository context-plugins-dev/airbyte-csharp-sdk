using System.Net.Http;
using Airbyte.Api;
using Airbyte.Core;
using Airbyte.Core.Configuration;
using Airbyte.Core.Logging;
using Airbyte.Core.Models;

namespace Airbyte;

/// <summary>
/// Discovery and documentation surface for airbyte.com. Programmatic data plane APIs are hosted at https://api.airbyte.com.
/// </summary>
public sealed class AirbyteClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    public AirbyteClient(HttpClient httpClient, AirbyteClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AirbyteClient/1.0.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.0.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AIRBYTE_LOG"),
            "AirbyteClient",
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
    }

    public WellKnown WellKnown => field ??= new WellKnown(_rawClient, _server);

    public AirbyteMarketingSite AirbyteMarketingSite => field ??= new AirbyteMarketingSite(_rawClient, _server);

    public X402 X402 => field ??= new X402(_rawClient, _server);
}
