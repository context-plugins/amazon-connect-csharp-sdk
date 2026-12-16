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
using AmazonConnect.Requests.Views;

namespace AmazonConnect.Api;

public sealed class Views
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Views(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create View
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateViewResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateViewError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new view with the possible status of SAVED or PUBLISHED. The views will have a unique name for each connect instance. It performs basic content validation if the status is SAVED or full content validation if the status is set to PUBLISHED. An error is returned if validation fails. It associates either the $SAVED qualifier or both of the $SAVED and $LATEST qualifiers with the provided view content based on the status. The view is idempotent if ClientToken is provided.
    /// </remarks>
    public Task<CreateViewResponse> CreateView(CreateViewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/views/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateViewResponse>(),
            CreateViewError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create View
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateViewResponse"/> of <see cref="CreateViewError"/> instance.</returns>
    /// <remarks>
    /// Creates a new view with the possible status of SAVED or PUBLISHED. The views will have a unique name for each connect instance. It performs basic content validation if the status is SAVED or full content validation if the status is set to PUBLISHED. An error is returned if validation fails. It associates either the $SAVED qualifier or both of the $SAVED and $LATEST qualifiers with the provided view content based on the status. The view is idempotent if ClientToken is provided.
    /// </remarks>
    public Task<ApiResult<CreateViewResponse, CreateViewError>> CreateViewAsResult(CreateViewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/views/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateViewResponse>(),
            CreateViewError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete View
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteViewError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the view entirely. It deletes the view and all associated qualifiers (versions and aliases).
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteView(DeleteViewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/views/{InstanceId}/{ViewId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("ViewId", request.ViewId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteViewError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete View
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteViewError"/> instance.</returns>
    /// <remarks>
    /// Deletes the view entirely. It deletes the view and all associated qualifiers (versions and aliases).
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteViewError>> DeleteViewAsResult(DeleteViewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/views/{InstanceId}/{ViewId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("ViewId", request.ViewId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteViewError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe View
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeViewResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeView2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the view for the specified Connect Customer instance and view identifier. The view identifier can be supplied as a ViewId or ARN. $SAVED needs to be supplied if a view is unpublished. The view identifier can contain an optional qualifier, for example, :$SAVED, which is either an actual version number or an Connect Customer managed qualifier $SAVED | $LATEST. If it is not supplied, then $LATEST is assumed for customer managed views and an error is returned if there is no published content available. Version 1 is assumed for Amazon Web Services managed views.
    /// </remarks>
    public Task<DescribeViewResponse> DescribeView2(DescribeView2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/views/{InstanceId}/{ViewId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("ViewId", request.ViewId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeViewResponse>(),
            DescribeView2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe View
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeViewResponse"/> of <see cref="DescribeView2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves the view for the specified Connect Customer instance and view identifier. The view identifier can be supplied as a ViewId or ARN. $SAVED needs to be supplied if a view is unpublished. The view identifier can contain an optional qualifier, for example, :$SAVED, which is either an actual version number or an Connect Customer managed qualifier $SAVED | $LATEST. If it is not supplied, then $LATEST is assumed for customer managed views and an error is returned if there is no published content available. Version 1 is assumed for Amazon Web Services managed views.
    /// </remarks>
    public Task<ApiResult<DescribeViewResponse, DescribeView2Error>> DescribeView2AsResult(DescribeView2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/views/{InstanceId}/{ViewId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("ViewId", request.ViewId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeViewResponse>(),
            DescribeView2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Views
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListViewsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListViewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns views in the given instance. Results are sorted primarily by type, and secondarily by name.
    /// </remarks>
    public Task<ListViewsResponse> ListViews(ListViewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/views/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("type", request.Type),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListViewsResponse>(),
            ListViewsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Views
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListViewsResponse"/> of <see cref="ListViewsError"/> instance.</returns>
    /// <remarks>
    /// Returns views in the given instance. Results are sorted primarily by type, and secondarily by name.
    /// </remarks>
    public Task<ApiResult<ListViewsResponse, ListViewsError>> ListViewsAsResult(ListViewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/views/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("type", request.Type),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListViewsResponse>(),
            ListViewsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update View Content
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateViewContentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateViewContentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the view content of the given view identifier in the specified Connect Customer instance. It performs content validation if Status is set to SAVED and performs full content validation if Status is PUBLISHED. Note that the $SAVED alias' content will always be updated, but the $LATEST alias' content will only be updated if Status is PUBLISHED.
    /// </remarks>
    public Task<UpdateViewContentResponse> UpdateViewContent(UpdateViewContentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/views/{InstanceId}/{ViewId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("ViewId", request.ViewId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateViewContentResponse>(),
            UpdateViewContentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update View Content
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateViewContentResponse"/> of <see cref="UpdateViewContentError"/> instance.</returns>
    /// <remarks>
    /// Updates the view content of the given view identifier in the specified Connect Customer instance. It performs content validation if Status is set to SAVED and performs full content validation if Status is PUBLISHED. Note that the $SAVED alias' content will always be updated, but the $LATEST alias' content will only be updated if Status is PUBLISHED.
    /// </remarks>
    public Task<ApiResult<UpdateViewContentResponse, UpdateViewContentError>> UpdateViewContentAsResult(UpdateViewContentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/views/{InstanceId}/{ViewId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("ViewId", request.ViewId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateViewContentResponse>(),
            UpdateViewContentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
