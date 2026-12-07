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
using AmazonDevopsGuru.Requests.ResourceCollections;

namespace AmazonDevopsGuru.Api;

public sealed class ResourceCollections
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ResourceCollections(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Resource Collection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetResourceCollectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResourceCollectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns lists Amazon Web Services resources that are of the specified resource collection type. The two types of Amazon Web Services resource collections supported are Amazon Web Services CloudFormation stacks and Amazon Web Services resources that contain the same Amazon Web Services tag. DevOps Guru can be configured to analyze the Amazon Web Services resources that are defined in the stacks or that are tagged using the same tag key. You can specify up to 500 Amazon Web Services CloudFormation stacks.
    /// </remarks>
    public Task<GetResourceCollectionResponse> GetResourceCollection(GetResourceCollectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/resource-collections/{ResourceCollectionType}"),
            [new TemplateParam("ResourceCollectionType", request.ResourceCollectionType)],
            [new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetResourceCollectionResponse>(),
            GetResourceCollectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Resource Collection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateResourceCollectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the collection of resources that DevOps Guru analyzes. The two types of Amazon Web Services resource collections supported are Amazon Web Services CloudFormation stacks and Amazon Web Services resources that contain the same Amazon Web Services tag. DevOps Guru can be configured to analyze the Amazon Web Services resources that are defined in the stacks or that are tagged using the same tag key. You can specify up to 500 Amazon Web Services CloudFormation stacks. This method also creates the IAM role required for you to use DevOps Guru.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateResourceCollection(UpdateResourceCollectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/resource-collections"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateResourceCollectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
