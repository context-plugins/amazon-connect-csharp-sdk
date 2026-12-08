using System.Threading;
using System.Threading.Tasks;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
