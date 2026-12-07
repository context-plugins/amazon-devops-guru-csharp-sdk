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
using AmazonDevopsGuru.Requests.ServiceIntegrations;

namespace AmazonDevopsGuru.Api;

public sealed class ServiceIntegrations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ServiceIntegrations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Service Integration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeServiceIntegrationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeServiceIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the integration status of services that are integrated with DevOps Guru. The one service that can be integrated with DevOps Guru is Amazon Web Services Systems Manager, which can be used to create an OpsItem for each generated insight.
    /// </remarks>
    public Task<DescribeServiceIntegrationResponse> DescribeServiceIntegration(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/service-integrations"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeServiceIntegrationResponse>(),
            DescribeServiceIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Service Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateServiceIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Enables or disables integration with a service that can be integrated with DevOps Guru. The one service that can be integrated with DevOps Guru is Amazon Web Services Systems Manager, which can be used to create an OpsItem for each generated insight.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateServiceIntegration(UpdateServiceIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/service-integrations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateServiceIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
