using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonDevopsGuru.Core;
using AmazonDevopsGuru.Core.Exceptions;
using AmazonDevopsGuru.Core.Models;
using AmazonDevopsGuru.Core.Request;
using AmazonDevopsGuru.Core.Response;
using AmazonDevopsGuru.Errors;
using AmazonDevopsGuru.Models;
using AmazonDevopsGuru.Requests.FeedbackApi;

namespace AmazonDevopsGuru.Api;

public sealed class FeedbackApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FeedbackApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Feedback
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeFeedbackResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeFeedbackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the most recent feedback submitted in the current Amazon Web Services account and Region.
    /// </remarks>
    public Task<DescribeFeedbackResponse> DescribeFeedback(DescribeFeedbackRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/feedback"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeFeedbackResponse>(),
            DescribeFeedbackError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Feedback
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutFeedbackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Collects customer feedback about the specified insight.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> PutFeedback(PutFeedbackRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/feedback"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            PutFeedbackError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
