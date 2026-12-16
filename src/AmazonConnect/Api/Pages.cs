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
using AmazonConnect.Requests.Pages;

namespace AmazonConnect.Api;

public sealed class Pages
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Pages(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Workspace Page
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWorkspacePageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a view with a page in a workspace, defining what users see when they navigate to that page.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CreateWorkspacePage(CreateWorkspacePageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{InstanceId}/{WorkspaceId}/pages"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("WorkspaceId", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CreateWorkspacePageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Workspace Page
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="CreateWorkspacePageError"/> instance.</returns>
    /// <remarks>
    /// Associates a view with a page in a workspace, defining what users see when they navigate to that page.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CreateWorkspacePageError>> CreateWorkspacePageAsResult(CreateWorkspacePageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{InstanceId}/{WorkspaceId}/pages"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("WorkspaceId", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CreateWorkspacePageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Workspace Page
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWorkspacePageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the association between a view and a page in a workspace. The page will display the default view after deletion.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteWorkspacePage(DeleteWorkspacePageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{InstanceId}/{WorkspaceId}/pages/{Page}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("WorkspaceId", request.WorkspaceId),
                new TemplateParam("Page", request.Page),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteWorkspacePageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Workspace Page
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteWorkspacePageError"/> instance.</returns>
    /// <remarks>
    /// Removes the association between a view and a page in a workspace. The page will display the default view after deletion.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteWorkspacePageError>> DeleteWorkspacePageAsResult(DeleteWorkspacePageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{InstanceId}/{WorkspaceId}/pages/{Page}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("WorkspaceId", request.WorkspaceId),
                new TemplateParam("Page", request.Page),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteWorkspacePageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workspace Pages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListWorkspacePagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWorkspacePagesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the page configurations in a workspace, including the views assigned to each page.
    /// </remarks>
    public Task<ListWorkspacePagesResponse> ListWorkspacePages(ListWorkspacePagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{InstanceId}/{WorkspaceId}/pages"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("WorkspaceId", request.WorkspaceId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWorkspacePagesResponse>(),
            ListWorkspacePagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workspace Pages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListWorkspacePagesResponse"/> of <see cref="ListWorkspacePagesError"/> instance.</returns>
    /// <remarks>
    /// Lists the page configurations in a workspace, including the views assigned to each page.
    /// </remarks>
    public Task<ApiResult<ListWorkspacePagesResponse, ListWorkspacePagesError>> ListWorkspacePagesAsResult(ListWorkspacePagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{InstanceId}/{WorkspaceId}/pages"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("WorkspaceId", request.WorkspaceId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWorkspacePagesResponse>(),
            ListWorkspacePagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Workspace Page
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWorkspacePageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration of a page in a workspace, including the associated view and input data.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateWorkspacePage(UpdateWorkspacePageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{InstanceId}/{WorkspaceId}/pages/{Page}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("WorkspaceId", request.WorkspaceId),
                new TemplateParam("Page", request.Page),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateWorkspacePageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Workspace Page
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateWorkspacePageError"/> instance.</returns>
    /// <remarks>
    /// Updates the configuration of a page in a workspace, including the associated view and input data.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateWorkspacePageError>> UpdateWorkspacePageAsResult(UpdateWorkspacePageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{InstanceId}/{WorkspaceId}/pages/{Page}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("WorkspaceId", request.WorkspaceId),
                new TemplateParam("Page", request.Page),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateWorkspacePageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
