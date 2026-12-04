using System.Threading;
using System.Threading.Tasks;
using Airbyte.Core.Models;

namespace Airbyte.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
