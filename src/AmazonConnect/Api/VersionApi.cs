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
using AmazonConnect.Requests.VersionApi;

namespace AmazonConnect.Api;

public sealed class VersionApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal VersionApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Contact Flow Module Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateContactFlowModuleVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateContactFlowModuleVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an immutable snapshot of a contact flow module, preserving its content and settings at a specific point in time for version control and rollback capabilities.
    /// </remarks>
    public Task<CreateContactFlowModuleVersionResponse> CreateContactFlowModuleVersion(CreateContactFlowModuleVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/version"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateContactFlowModuleVersionResponse>(),
            CreateContactFlowModuleVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Contact Flow Module Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateContactFlowModuleVersionResponse"/> of <see cref="CreateContactFlowModuleVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates an immutable snapshot of a contact flow module, preserving its content and settings at a specific point in time for version control and rollback capabilities.
    /// </remarks>
    public Task<ApiResult<CreateContactFlowModuleVersionResponse, CreateContactFlowModuleVersionError>> CreateContactFlowModuleVersionAsResult(CreateContactFlowModuleVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/version"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateContactFlowModuleVersionResponse>(),
            CreateContactFlowModuleVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Contact Flow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateContactFlowVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateContactFlowVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Publishes a new version of the flow provided. Versions are immutable and monotonically increasing. If the FlowContentSha256 provided is different from the FlowContentSha256 of the $LATEST published flow content, then an error is returned.
    /// </remarks>
    public Task<CreateContactFlowVersionResponse> CreateContactFlowVersion(CreateContactFlowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/version"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateContactFlowVersionResponse>(),
            CreateContactFlowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Contact Flow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateContactFlowVersionResponse"/> of <see cref="CreateContactFlowVersionError"/> instance.</returns>
    /// <remarks>
    /// Publishes a new version of the flow provided. Versions are immutable and monotonically increasing. If the FlowContentSha256 provided is different from the FlowContentSha256 of the $LATEST published flow content, then an error is returned.
    /// </remarks>
    public Task<ApiResult<CreateContactFlowVersionResponse, CreateContactFlowVersionError>> CreateContactFlowVersionAsResult(CreateContactFlowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/version"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateContactFlowVersionResponse>(),
            CreateContactFlowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create View Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateViewVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateViewVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Publishes a new version of the view identifier. Versions are immutable and monotonically increasing. It returns the highest version if there is no change in content compared to that version. An error is displayed if the supplied ViewContentSha256 is different from the ViewContentSha256 of the $LATEST alias.
    /// </remarks>
    public Task<CreateViewVersionResponse> CreateViewVersion(CreateViewVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/views/{InstanceId}/{ViewId}/versions"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("ViewId", request.ViewId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateViewVersionResponse>(),
            CreateViewVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create View Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateViewVersionResponse"/> of <see cref="CreateViewVersionError"/> instance.</returns>
    /// <remarks>
    /// Publishes a new version of the view identifier. Versions are immutable and monotonically increasing. It returns the highest version if there is no change in content compared to that version. An error is displayed if the supplied ViewContentSha256 is different from the ViewContentSha256 of the $LATEST alias.
    /// </remarks>
    public Task<ApiResult<CreateViewVersionResponse, CreateViewVersionError>> CreateViewVersionAsResult(CreateViewVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/views/{InstanceId}/{ViewId}/versions"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("ViewId", request.ViewId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateViewVersionResponse>(),
            CreateViewVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Contact Flow Module Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteContactFlowModuleVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a specific version of a contact flow module.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteContactFlowModuleVersion(DeleteContactFlowModuleVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/version/{ContactFlowModuleVersion}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
                new TemplateParam("ContactFlowModuleVersion", request.ContactFlowModuleVersion),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteContactFlowModuleVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Contact Flow Module Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteContactFlowModuleVersionError"/> instance.</returns>
    /// <remarks>
    /// Removes a specific version of a contact flow module.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteContactFlowModuleVersionError>> DeleteContactFlowModuleVersionAsResult(DeleteContactFlowModuleVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/version/{ContactFlowModuleVersion}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
                new TemplateParam("ContactFlowModuleVersion", request.ContactFlowModuleVersion),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteContactFlowModuleVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Contact Flow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteContactFlowVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the particular version specified in flow version identifier.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteContactFlowVersion(DeleteContactFlowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/version/{ContactFlowVersion}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
                new TemplateParam("ContactFlowVersion", request.ContactFlowVersion),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteContactFlowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Contact Flow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteContactFlowVersionError"/> instance.</returns>
    /// <remarks>
    /// Deletes the particular version specified in flow version identifier.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteContactFlowVersionError>> DeleteContactFlowVersionAsResult(DeleteContactFlowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/version/{ContactFlowVersion}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
                new TemplateParam("ContactFlowVersion", request.ContactFlowVersion),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteContactFlowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete View Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteViewVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the particular version specified in ViewVersion identifier.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteViewVersion(DeleteViewVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/views/{InstanceId}/{ViewId}/versions/{ViewVersion}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ViewId", request.ViewId),
                new TemplateParam("ViewVersion", request.ViewVersion),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteViewVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete View Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteViewVersionError"/> instance.</returns>
    /// <remarks>
    /// Deletes the particular version specified in ViewVersion identifier.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteViewVersionError>> DeleteViewVersionAsResult(DeleteViewVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/views/{InstanceId}/{ViewId}/versions/{ViewVersion}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ViewId", request.ViewId),
                new TemplateParam("ViewVersion", request.ViewVersion),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteViewVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contact Flow Module Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListContactFlowModuleVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListContactFlowModuleVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of all versions for a specific contact flow module.
    /// </remarks>
    public Task<ListContactFlowModuleVersionsResponse> ListContactFlowModuleVersions(ListContactFlowModuleVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/versions"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListContactFlowModuleVersionsResponse>(),
            ListContactFlowModuleVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contact Flow Module Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListContactFlowModuleVersionsResponse"/> of <see cref="ListContactFlowModuleVersionsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of all versions for a specific contact flow module.
    /// </remarks>
    public Task<ApiResult<ListContactFlowModuleVersionsResponse, ListContactFlowModuleVersionsError>> ListContactFlowModuleVersionsAsResult(ListContactFlowModuleVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/versions"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListContactFlowModuleVersionsResponse>(),
            ListContactFlowModuleVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contact Flow Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListContactFlowVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListContactFlowVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all the available versions for the specified Connect Customer instance and flow identifier.
    /// </remarks>
    public Task<ListContactFlowVersionsResponse> ListContactFlowVersions(ListContactFlowVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/versions"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListContactFlowVersionsResponse>(),
            ListContactFlowVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contact Flow Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListContactFlowVersionsResponse"/> of <see cref="ListContactFlowVersionsError"/> instance.</returns>
    /// <remarks>
    /// Returns all the available versions for the specified Connect Customer instance and flow identifier.
    /// </remarks>
    public Task<ApiResult<ListContactFlowVersionsResponse, ListContactFlowVersionsError>> ListContactFlowVersionsAsResult(ListContactFlowVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/versions"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListContactFlowVersionsResponse>(),
            ListContactFlowVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Evaluation Form Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEvaluationFormVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEvaluationFormVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists versions of an evaluation form in the specified Connect Customer instance.
    /// </remarks>
    public Task<ListEvaluationFormVersionsResponse> ListEvaluationFormVersions(ListEvaluationFormVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluation-forms/{InstanceId}/{EvaluationFormId}/versions"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationFormId", request.EvaluationFormId),
            ],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEvaluationFormVersionsResponse>(),
            ListEvaluationFormVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Evaluation Form Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListEvaluationFormVersionsResponse"/> of <see cref="ListEvaluationFormVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists versions of an evaluation form in the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<ListEvaluationFormVersionsResponse, ListEvaluationFormVersionsError>> ListEvaluationFormVersionsAsResult(ListEvaluationFormVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/evaluation-forms/{InstanceId}/{EvaluationFormId}/versions"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationFormId", request.EvaluationFormId),
            ],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEvaluationFormVersionsResponse>(),
            ListEvaluationFormVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List View Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListViewVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListViewVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all the available versions for the specified Connect Customer instance and view identifier. Results will be sorted from highest to lowest.
    /// </remarks>
    public Task<ListViewVersionsResponse> ListViewVersions(ListViewVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/views/{InstanceId}/{ViewId}/versions"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("ViewId", request.ViewId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListViewVersionsResponse>(),
            ListViewVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List View Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListViewVersionsResponse"/> of <see cref="ListViewVersionsError"/> instance.</returns>
    /// <remarks>
    /// Returns all the available versions for the specified Connect Customer instance and view identifier. Results will be sorted from highest to lowest.
    /// </remarks>
    public Task<ApiResult<ListViewVersionsResponse, ListViewVersionsError>> ListViewVersionsAsResult(ListViewVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/views/{InstanceId}/{ViewId}/versions"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("ViewId", request.ViewId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListViewVersionsResponse>(),
            ListViewVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
