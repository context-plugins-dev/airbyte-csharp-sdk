using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Airbyte.Core;
using Airbyte.Core.Authentication;
using Airbyte.Core.ErrorResponse;
using Airbyte.Core.Exceptions;
using Airbyte.Core.Request;
using Airbyte.Core.Response;

namespace Airbyte.Api;

public sealed class WellKnown
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal WellKnown(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// RFC 9727 API catalog
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task GetApiCatalog(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/.well-known/api-catalog"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
