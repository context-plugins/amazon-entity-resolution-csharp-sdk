using System.Threading;
using System.Threading.Tasks;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
