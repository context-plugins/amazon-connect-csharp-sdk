using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonConnect.Core;
using AmazonConnect.Core.Exceptions;
using AmazonConnect.Core.Models;
using AmazonConnect.Core.Request;
using AmazonConnect.Core.Response;
using AmazonConnect.Errors;
using AmazonConnect.Models;
using AmazonConnect.Requests.QuickConnects;

namespace AmazonConnect.Api;

public sealed class QuickConnects
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal QuickConnects(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Quick Connect
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateQuickConnectResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateQuickConnectError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a quick connect for the specified Connect Customer instance.
    /// </remarks>
    public Task<CreateQuickConnectResponse> CreateQuickConnect(CreateQuickConnectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/quick-connects/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateQuickConnectResponse>(),
            CreateQuickConnectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Quick Connect
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateQuickConnectResponse"/> of <see cref="CreateQuickConnectError"/> instance.</returns>
    /// <remarks>
    /// Creates a quick connect for the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<CreateQuickConnectResponse, CreateQuickConnectError>> CreateQuickConnectAsResult(CreateQuickConnectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/quick-connects/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateQuickConnectResponse>(),
            CreateQuickConnectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Quick Connect
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteQuickConnectError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a quick connect. After calling DeleteUser, it's important to call DeleteQuickConnect to delete any records related to the deleted users. This will help you: Avoid dangling resources that impact your service quotas. Remove deleted users so they don't appear to agents as transfer options. Avoid the disruption of other Connect Customer processes, such as instance replication and syncing if you're using Connect Customer Global Resiliency.
    /// </remarks>
    public Task<string> DeleteQuickConnect(DeleteQuickConnectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/quick-connects/{InstanceId}/{QuickConnectId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("QuickConnectId", request.QuickConnectId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteQuickConnectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Quick Connect
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteQuickConnectError"/> instance.</returns>
    /// <remarks>
    /// Deletes a quick connect. After calling DeleteUser, it's important to call DeleteQuickConnect to delete any records related to the deleted users. This will help you: Avoid dangling resources that impact your service quotas. Remove deleted users so they don't appear to agents as transfer options. Avoid the disruption of other Connect Customer processes, such as instance replication and syncing if you're using Connect Customer Global Resiliency.
    /// </remarks>
    public Task<ApiResult<string, DeleteQuickConnectError>> DeleteQuickConnectAsResult(DeleteQuickConnectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/quick-connects/{InstanceId}/{QuickConnectId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("QuickConnectId", request.QuickConnectId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteQuickConnectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Quick Connect
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeQuickConnectResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeQuickConnectError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the quick connect.
    /// </remarks>
    public Task<DescribeQuickConnectResponse> DescribeQuickConnect(DescribeQuickConnectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/quick-connects/{InstanceId}/{QuickConnectId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("QuickConnectId", request.QuickConnectId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeQuickConnectResponse>(),
            DescribeQuickConnectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Quick Connect
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeQuickConnectResponse"/> of <see cref="DescribeQuickConnectError"/> instance.</returns>
    /// <remarks>
    /// Describes the quick connect.
    /// </remarks>
    public Task<ApiResult<DescribeQuickConnectResponse, DescribeQuickConnectError>> DescribeQuickConnectAsResult(DescribeQuickConnectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/quick-connects/{InstanceId}/{QuickConnectId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("QuickConnectId", request.QuickConnectId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeQuickConnectResponse>(),
            DescribeQuickConnectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queue Quick Connects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListQueueQuickConnectsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListQueueQuickConnectsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the quick connects associated with a queue.
    /// </remarks>
    public Task<ListQueueQuickConnectsResponse> ListQueueQuickConnects(ListQueueQuickConnectsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}/{QueueId}/quick-connects"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueueQuickConnectsResponse>(),
            ListQueueQuickConnectsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queue Quick Connects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListQueueQuickConnectsResponse"/> of <see cref="ListQueueQuickConnectsError"/> instance.</returns>
    /// <remarks>
    /// Lists the quick connects associated with a queue.
    /// </remarks>
    public Task<ApiResult<ListQueueQuickConnectsResponse, ListQueueQuickConnectsError>> ListQueueQuickConnectsAsResult(ListQueueQuickConnectsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/queues/{InstanceId}/{QueueId}/quick-connects"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueueQuickConnectsResponse>(),
            ListQueueQuickConnectsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Quick Connects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListQuickConnectsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListQuickConnectsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides information about the quick connects for the specified Connect Customer instance.
    /// </remarks>
    public Task<ListQuickConnectsResponse> ListQuickConnects(ListQuickConnectsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/quick-connects/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("QuickConnectTypes", request.QuickConnectTypes),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQuickConnectsResponse>(),
            ListQuickConnectsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Quick Connects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListQuickConnectsResponse"/> of <see cref="ListQuickConnectsError"/> instance.</returns>
    /// <remarks>
    /// Provides information about the quick connects for the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<ListQuickConnectsResponse, ListQuickConnectsError>> ListQuickConnectsAsResult(ListQuickConnectsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/quick-connects/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("QuickConnectTypes", request.QuickConnectTypes),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQuickConnectsResponse>(),
            ListQuickConnectsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
