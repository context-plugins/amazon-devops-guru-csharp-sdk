using System.Threading;
using System.Threading.Tasks;
using AmazonDevopsGuru.Core.Models;

namespace AmazonDevopsGuru.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
