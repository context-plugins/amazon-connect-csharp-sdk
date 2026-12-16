using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonConnect.Core;
using AmazonConnect.Core.Exceptions;
using AmazonConnect.Core.Models;
using AmazonConnect.Core.Request;
using AmazonConnect.Core.Response;
using AmazonConnect.Errors;
using AmazonConnect.Models;
using AmazonConnect.Requests.TaskApi;

namespace AmazonConnect.Api;

public sealed class TaskApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TaskApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Task Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateTaskTemplateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateTaskTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new task template in the specified Connect Customer instance.
    /// </remarks>
    public Task<CreateTaskTemplateResponse> CreateTaskTemplate(CreateTaskTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/task/template"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateTaskTemplateResponse>(),
            CreateTaskTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Task Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateTaskTemplateResponse"/> of <see cref="CreateTaskTemplateError"/> instance.</returns>
    /// <remarks>
    /// Creates a new task template in the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<CreateTaskTemplateResponse, CreateTaskTemplateError>> CreateTaskTemplateAsResult(CreateTaskTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/task/template"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateTaskTemplateResponse>(),
            CreateTaskTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Task Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteTaskTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the task template.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteTaskTemplate(DeleteTaskTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/task/template/{TaskTemplateId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("TaskTemplateId", request.TaskTemplateId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteTaskTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Task Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteTaskTemplateError"/> instance.</returns>
    /// <remarks>
    /// Deletes the task template.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteTaskTemplateError>> DeleteTaskTemplateAsResult(DeleteTaskTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/task/template/{TaskTemplateId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("TaskTemplateId", request.TaskTemplateId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteTaskTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Task Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTaskTemplateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTaskTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets details about a specific task template in the specified Connect Customer instance.
    /// </remarks>
    public Task<GetTaskTemplateResponse> GetTaskTemplate(GetTaskTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/task/template/{TaskTemplateId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("TaskTemplateId", request.TaskTemplateId),
            ],
            [new Param("snapshotVersion", request.SnapshotVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTaskTemplateResponse>(),
            GetTaskTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Task Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetTaskTemplateResponse"/> of <see cref="GetTaskTemplateError"/> instance.</returns>
    /// <remarks>
    /// Gets details about a specific task template in the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<GetTaskTemplateResponse, GetTaskTemplateError>> GetTaskTemplateAsResult(GetTaskTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/task/template/{TaskTemplateId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("TaskTemplateId", request.TaskTemplateId),
            ],
            [new Param("snapshotVersion", request.SnapshotVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTaskTemplateResponse>(),
            GetTaskTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Task Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTaskTemplatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTaskTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists task templates for the specified Connect Customer instance.
    /// </remarks>
    public Task<ListTaskTemplatesResponse> ListTaskTemplates(ListTaskTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/task/template"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("status", request.Status),
                new Param("name", request.Name),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTaskTemplatesResponse>(),
            ListTaskTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Task Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListTaskTemplatesResponse"/> of <see cref="ListTaskTemplatesError"/> instance.</returns>
    /// <remarks>
    /// Lists task templates for the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<ListTaskTemplatesResponse, ListTaskTemplatesError>> ListTaskTemplatesAsResult(ListTaskTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/task/template"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("status", request.Status),
                new Param("name", request.Name),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTaskTemplatesResponse>(),
            ListTaskTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Task Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateTaskTemplateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateTaskTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates details about a specific task template in the specified Connect Customer instance. This operation does not support partial updates. Instead it does a full update of template content.
    /// </remarks>
    public Task<UpdateTaskTemplateResponse> UpdateTaskTemplate(UpdateTaskTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/task/template/{TaskTemplateId}"),
            [
                new TemplateParam("TaskTemplateId", request.TaskTemplateId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateTaskTemplateResponse>(),
            UpdateTaskTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Task Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateTaskTemplateResponse"/> of <see cref="UpdateTaskTemplateError"/> instance.</returns>
    /// <remarks>
    /// Updates details about a specific task template in the specified Connect Customer instance. This operation does not support partial updates. Instead it does a full update of template content.
    /// </remarks>
    public Task<ApiResult<UpdateTaskTemplateResponse, UpdateTaskTemplateError>> UpdateTaskTemplateAsResult(UpdateTaskTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/task/template/{TaskTemplateId}"),
            [
                new TemplateParam("TaskTemplateId", request.TaskTemplateId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateTaskTemplateResponse>(),
            UpdateTaskTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
