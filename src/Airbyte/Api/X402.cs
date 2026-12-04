using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Airbyte.Core;
using Airbyte.Core.Authentication;
using Airbyte.Core.Exceptions;
using Airbyte.Core.Request;
using Airbyte.Core.Response;
using Airbyte.Errors;

namespace Airbyte.Api;

public sealed class X402
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal X402(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// x402 payment discovery probe
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="X402DiscoveryProbeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns HTTP 402 with PAYMENT-REQUIRED for agent scanners. No charge on the marketing origin.
    /// </remarks>
    public Task X402DiscoveryProbe(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/x402"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            X402DiscoveryProbeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
