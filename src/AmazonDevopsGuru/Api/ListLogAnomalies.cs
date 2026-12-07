using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonDevopsGuru.Core;
using AmazonDevopsGuru.Core.Exceptions;
using AmazonDevopsGuru.Core.Models;
using AmazonDevopsGuru.Core.Request;
using AmazonDevopsGuru.Core.Response;
using AmazonDevopsGuru.Errors;
using AmazonDevopsGuru.Models;
using AmazonDevopsGuru.Requests.ListLogAnomalies;

namespace AmazonDevopsGuru.Api;

public sealed class ListLogAnomalies
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ListLogAnomalies(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Anomalous Log Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAnomalousLogGroupsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAnomalousLogGroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the list of log groups that contain log anomalies.
    /// </remarks>
    public Task<ListAnomalousLogGroupsResponse> ListAnomalousLogGroups(ListAnomalousLogGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/list-log-anomalies"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAnomalousLogGroupsResponse>(),
            ListAnomalousLogGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
