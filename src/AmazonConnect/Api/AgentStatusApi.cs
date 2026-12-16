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
using AmazonConnect.Requests.AgentStatusApi;

namespace AmazonConnect.Api;

public sealed class AgentStatusApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AgentStatusApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Agent Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAgentStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAgentStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an agent status for the specified Connect Customer instance.
    /// </remarks>
    public Task<CreateAgentStatusResponse> CreateAgentStatus(CreateAgentStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/agent-status/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAgentStatusResponse>(),
            CreateAgentStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Agent Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateAgentStatusResponse"/> of <see cref="CreateAgentStatusError"/> instance.</returns>
    /// <remarks>
    /// Creates an agent status for the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<CreateAgentStatusResponse, CreateAgentStatusError>> CreateAgentStatusAsResult(CreateAgentStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/agent-status/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAgentStatusResponse>(),
            CreateAgentStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Agent Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAgentStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAgentStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes an agent status.
    /// </remarks>
    public Task<DescribeAgentStatusResponse> DescribeAgentStatus(DescribeAgentStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/agent-status/{InstanceId}/{AgentStatusId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AgentStatusId", request.AgentStatusId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAgentStatusResponse>(),
            DescribeAgentStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Agent Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeAgentStatusResponse"/> of <see cref="DescribeAgentStatusError"/> instance.</returns>
    /// <remarks>
    /// Describes an agent status.
    /// </remarks>
    public Task<ApiResult<DescribeAgentStatusResponse, DescribeAgentStatusError>> DescribeAgentStatusAsResult(DescribeAgentStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/agent-status/{InstanceId}/{AgentStatusId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AgentStatusId", request.AgentStatusId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAgentStatusResponse>(),
            DescribeAgentStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Agent Statuses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAgentStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAgentStatusesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists agent statuses.
    /// </remarks>
    public Task<ListAgentStatusResponse> ListAgentStatuses(ListAgentStatusesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/agent-status/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("AgentStatusTypes", request.AgentStatusTypes),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAgentStatusResponse>(),
            ListAgentStatusesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Agent Statuses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAgentStatusResponse"/> of <see cref="ListAgentStatusesError"/> instance.</returns>
    /// <remarks>
    /// Lists agent statuses.
    /// </remarks>
    public Task<ApiResult<ListAgentStatusResponse, ListAgentStatusesError>> ListAgentStatusesAsResult(ListAgentStatusesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/agent-status/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("AgentStatusTypes", request.AgentStatusTypes),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAgentStatusResponse>(),
            ListAgentStatusesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Agent Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAgentStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates agent status.
    /// </remarks>
    public Task<string> UpdateAgentStatus(UpdateAgentStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/agent-status/{InstanceId}/{AgentStatusId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AgentStatusId", request.AgentStatusId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateAgentStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Agent Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateAgentStatusError"/> instance.</returns>
    /// <remarks>
    /// Updates agent status.
    /// </remarks>
    public Task<ApiResult<string, UpdateAgentStatusError>> UpdateAgentStatusAsResult(UpdateAgentStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/agent-status/{InstanceId}/{AgentStatusId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AgentStatusId", request.AgentStatusId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateAgentStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
