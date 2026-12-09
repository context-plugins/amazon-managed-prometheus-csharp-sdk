using System.Threading;
using System.Threading.Tasks;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
