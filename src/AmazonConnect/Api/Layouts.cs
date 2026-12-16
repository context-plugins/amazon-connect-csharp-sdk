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
using AmazonConnect.Requests.Layouts;

namespace AmazonConnect.Api;

public sealed class Layouts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Layouts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Domain Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDomainLayoutResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDomainLayoutError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates the layout to view data for a specific domain. This API can only be invoked from the Amazon Connect admin website.
    /// </remarks>
    public Task<CreateDomainLayoutResponse> CreateDomainLayout(CreateDomainLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/layouts/{LayoutDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("LayoutDefinitionName", request.LayoutDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDomainLayoutResponse>(),
            CreateDomainLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Domain Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDomainLayoutResponse"/> of <see cref="CreateDomainLayoutError"/> instance.</returns>
    /// <remarks>
    /// Creates the layout to view data for a specific domain. This API can only be invoked from the Amazon Connect admin website.
    /// </remarks>
    public Task<ApiResult<CreateDomainLayoutResponse, CreateDomainLayoutError>> CreateDomainLayoutAsResult(CreateDomainLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/layouts/{LayoutDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("LayoutDefinitionName", request.LayoutDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDomainLayoutResponse>(),
            CreateDomainLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateLayoutResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateLayoutError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a layout in the Cases domain. Layouts define the following configuration in the top section and More Info tab of the Cases user interface: Fields to display to the users Field ordering Title and Status fields cannot be part of layouts since they are not configurable.
    /// </remarks>
    public Task<CreateLayoutResponse> CreateLayout(CreateLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/layouts"),
            [new TemplateParam("domainId", request.DomainId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateLayoutResponse>(),
            CreateLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateLayoutResponse"/> of <see cref="CreateLayoutError"/> instance.</returns>
    /// <remarks>
    /// Creates a layout in the Cases domain. Layouts define the following configuration in the top section and More Info tab of the Cases user interface: Fields to display to the users Field ordering Title and Status fields cannot be part of layouts since they are not configurable.
    /// </remarks>
    public Task<ApiResult<CreateLayoutResponse, CreateLayoutError>> CreateLayoutAsResult(CreateLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/layouts"),
            [new TemplateParam("domainId", request.DomainId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateLayoutResponse>(),
            CreateLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Domain Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDomainLayoutResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDomainLayoutError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the layout used to view data for a specific domain. This API can only be invoked from the Amazon Connect admin website.
    /// </remarks>
    public Task<DeleteDomainLayoutResponse> DeleteDomainLayout(DeleteDomainLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/layouts/{LayoutDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("LayoutDefinitionName", request.LayoutDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDomainLayoutResponse>(),
            DeleteDomainLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Domain Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteDomainLayoutResponse"/> of <see cref="DeleteDomainLayoutError"/> instance.</returns>
    /// <remarks>
    /// Deletes the layout used to view data for a specific domain. This API can only be invoked from the Amazon Connect admin website.
    /// </remarks>
    public Task<ApiResult<DeleteDomainLayoutResponse, DeleteDomainLayoutError>> DeleteDomainLayoutAsResult(DeleteDomainLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/layouts/{LayoutDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("LayoutDefinitionName", request.LayoutDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDomainLayoutResponse>(),
            DeleteDomainLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteLayoutError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a layout from a Cases template. You can delete up to 100 layouts per domain. After a layout is deleted: You can still retrieve the layout by calling GetLayout. You cannot update a deleted layout by calling UpdateLayout; it throws a ValidationException. Deleted layouts are not included in the ListLayouts response.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteLayout(DeleteLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/layouts/{layoutId}"),
            [new TemplateParam("domainId", request.DomainId), new TemplateParam("layoutId", request.LayoutId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteLayoutError"/> instance.</returns>
    /// <remarks>
    /// Deletes a layout from a Cases template. You can delete up to 100 layouts per domain. After a layout is deleted: You can still retrieve the layout by calling GetLayout. You cannot update a deleted layout by calling UpdateLayout; it throws a ValidationException. Deleted layouts are not included in the ListLayouts response.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLayoutError>> DeleteLayoutAsResult(DeleteLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/layouts/{layoutId}"),
            [new TemplateParam("domainId", request.DomainId), new TemplateParam("layoutId", request.LayoutId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Domain Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDomainLayoutResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDomainLayoutError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the layout to view data for a specific domain. This API can only be invoked from the Amazon Connect admin website.
    /// </remarks>
    public Task<GetDomainLayoutResponse> GetDomainLayout(GetDomainLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/layouts/{LayoutDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("LayoutDefinitionName", request.LayoutDefinitionName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDomainLayoutResponse>(),
            GetDomainLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Domain Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDomainLayoutResponse"/> of <see cref="GetDomainLayoutError"/> instance.</returns>
    /// <remarks>
    /// Gets the layout to view data for a specific domain. This API can only be invoked from the Amazon Connect admin website.
    /// </remarks>
    public Task<ApiResult<GetDomainLayoutResponse, GetDomainLayoutError>> GetDomainLayoutAsResult(GetDomainLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/layouts/{LayoutDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("LayoutDefinitionName", request.LayoutDefinitionName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDomainLayoutResponse>(),
            GetDomainLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetLayoutResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLayoutError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the details for the requested layout.
    /// </remarks>
    public Task<GetLayoutResponse> GetLayout(GetLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/layouts/{layoutId}"),
            [new TemplateParam("domainId", request.DomainId), new TemplateParam("layoutId", request.LayoutId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetLayoutResponse>(),
            GetLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetLayoutResponse"/> of <see cref="GetLayoutError"/> instance.</returns>
    /// <remarks>
    /// Returns the details for the requested layout.
    /// </remarks>
    public Task<ApiResult<GetLayoutResponse, GetLayoutError>> GetLayoutAsResult(GetLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/layouts/{layoutId}"),
            [new TemplateParam("domainId", request.DomainId), new TemplateParam("layoutId", request.LayoutId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetLayoutResponse>(),
            GetLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domain Layouts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDomainLayoutsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDomainLayoutsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the existing layouts that can be used to view data for a specific domain. This API can only be invoked from the Amazon Connect admin website.
    /// </remarks>
    public Task<ListDomainLayoutsResponse> ListDomainLayouts(ListDomainLayoutsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/layouts"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDomainLayoutsResponse>(),
            ListDomainLayoutsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domain Layouts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDomainLayoutsResponse"/> of <see cref="ListDomainLayoutsError"/> instance.</returns>
    /// <remarks>
    /// Lists the existing layouts that can be used to view data for a specific domain. This API can only be invoked from the Amazon Connect admin website.
    /// </remarks>
    public Task<ApiResult<ListDomainLayoutsResponse, ListDomainLayoutsError>> ListDomainLayoutsAsResult(ListDomainLayoutsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/layouts"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDomainLayoutsResponse>(),
            ListDomainLayoutsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Domain Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDomainLayoutResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDomainLayoutError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the layout used to view data for a specific domain. This API can only be invoked from the Amazon Connect admin website.
    /// </remarks>
    public Task<UpdateDomainLayoutResponse> UpdateDomainLayout(UpdateDomainLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/layouts/{LayoutDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("LayoutDefinitionName", request.LayoutDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDomainLayoutResponse>(),
            UpdateDomainLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Domain Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDomainLayoutResponse"/> of <see cref="UpdateDomainLayoutError"/> instance.</returns>
    /// <remarks>
    /// Updates the layout used to view data for a specific domain. This API can only be invoked from the Amazon Connect admin website.
    /// </remarks>
    public Task<ApiResult<UpdateDomainLayoutResponse, UpdateDomainLayoutError>> UpdateDomainLayoutAsResult(UpdateDomainLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/layouts/{LayoutDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("LayoutDefinitionName", request.LayoutDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDomainLayoutResponse>(),
            UpdateDomainLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateLayoutError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the attributes of an existing layout. If the action is successful, the service sends back an HTTP 200 response with an empty HTTP body. A ValidationException is returned when you add non-existent fieldIds to a layout. Title and Status fields cannot be part of layouts because they are not configurable.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateLayout(UpdateLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/layouts/{layoutId}"),
            [new TemplateParam("domainId", request.DomainId), new TemplateParam("layoutId", request.LayoutId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Layout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateLayoutError"/> instance.</returns>
    /// <remarks>
    /// Updates the attributes of an existing layout. If the action is successful, the service sends back an HTTP 200 response with an empty HTTP body. A ValidationException is returned when you add non-existent fieldIds to a layout. Title and Status fields cannot be part of layouts because they are not configurable.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateLayoutError>> UpdateLayoutAsResult(UpdateLayoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/layouts/{layoutId}"),
            [new TemplateParam("domainId", request.DomainId), new TemplateParam("layoutId", request.LayoutId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateLayoutError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
