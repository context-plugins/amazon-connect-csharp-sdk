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
using AmazonConnect.Requests.Alias;

namespace AmazonConnect.Api;

public sealed class Alias
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Alias(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Contact Flow Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateContactFlowAliasResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateContactFlowAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a named alias that points to a specific version of a flow.
    /// </remarks>
    public Task<CreateContactFlowAliasResponse> CreateContactFlowAlias(CreateContactFlowAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/alias"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateContactFlowAliasResponse>(),
            CreateContactFlowAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Contact Flow Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateContactFlowAliasResponse"/> of <see cref="CreateContactFlowAliasError"/> instance.</returns>
    /// <remarks>
    /// Creates a named alias that points to a specific version of a flow.
    /// </remarks>
    public Task<ApiResult<CreateContactFlowAliasResponse, CreateContactFlowAliasError>> CreateContactFlowAliasAsResult(CreateContactFlowAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/alias"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateContactFlowAliasResponse>(),
            CreateContactFlowAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Contact Flow Module Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateContactFlowModuleAliasResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateContactFlowModuleAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a named alias that points to a specific version of a contact flow module.
    /// </remarks>
    public Task<CreateContactFlowModuleAliasResponse> CreateContactFlowModuleAlias(CreateContactFlowModuleAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/alias"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateContactFlowModuleAliasResponse>(),
            CreateContactFlowModuleAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Contact Flow Module Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateContactFlowModuleAliasResponse"/> of <see cref="CreateContactFlowModuleAliasError"/> instance.</returns>
    /// <remarks>
    /// Creates a named alias that points to a specific version of a contact flow module.
    /// </remarks>
    public Task<ApiResult<CreateContactFlowModuleAliasResponse, CreateContactFlowModuleAliasError>> CreateContactFlowModuleAliasAsResult(CreateContactFlowModuleAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/alias"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateContactFlowModuleAliasResponse>(),
            CreateContactFlowModuleAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Contact Flow Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteContactFlowAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an alias from a flow without deleting the version that the alias points to.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteContactFlowAlias(DeleteContactFlowAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/alias/{AliasId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
                new TemplateParam("AliasId", request.AliasId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteContactFlowAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Contact Flow Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteContactFlowAliasError"/> instance.</returns>
    /// <remarks>
    /// Deletes an alias from a flow without deleting the version that the alias points to.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteContactFlowAliasError>> DeleteContactFlowAliasAsResult(DeleteContactFlowAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/alias/{AliasId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
                new TemplateParam("AliasId", request.AliasId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteContactFlowAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Contact Flow Module Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteContactFlowModuleAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes an alias reference, breaking the named connection to the underlying module version without affecting the version itself.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteContactFlowModuleAlias(DeleteContactFlowModuleAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/alias/{AliasId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
                new TemplateParam("AliasId", request.AliasId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteContactFlowModuleAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Contact Flow Module Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteContactFlowModuleAliasError"/> instance.</returns>
    /// <remarks>
    /// Removes an alias reference, breaking the named connection to the underlying module version without affecting the version itself.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteContactFlowModuleAliasError>> DeleteContactFlowModuleAliasAsResult(DeleteContactFlowModuleAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/alias/{AliasId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
                new TemplateParam("AliasId", request.AliasId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteContactFlowModuleAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Contact Flow Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeContactFlowAliasResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeContactFlowAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a specific flow alias, including the version that it points to.
    /// </remarks>
    public Task<DescribeContactFlowAliasResponse> DescribeContactFlowAlias(DescribeContactFlowAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/alias/{AliasId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
                new TemplateParam("AliasId", request.AliasId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeContactFlowAliasResponse>(),
            DescribeContactFlowAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Contact Flow Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeContactFlowAliasResponse"/> of <see cref="DescribeContactFlowAliasError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a specific flow alias, including the version that it points to.
    /// </remarks>
    public Task<ApiResult<DescribeContactFlowAliasResponse, DescribeContactFlowAliasError>> DescribeContactFlowAliasAsResult(DescribeContactFlowAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/alias/{AliasId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
                new TemplateParam("AliasId", request.AliasId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeContactFlowAliasResponse>(),
            DescribeContactFlowAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Contact Flow Module Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeContactFlowModuleAliasResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeContactFlowModuleAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about a specific alias, including which version it currently points to and its metadata.
    /// </remarks>
    public Task<DescribeContactFlowModuleAliasResponse> DescribeContactFlowModuleAlias(DescribeContactFlowModuleAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/alias/{AliasId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
                new TemplateParam("AliasId", request.AliasId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeContactFlowModuleAliasResponse>(),
            DescribeContactFlowModuleAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Contact Flow Module Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeContactFlowModuleAliasResponse"/> of <see cref="DescribeContactFlowModuleAliasError"/> instance.</returns>
    /// <remarks>
    /// Retrieves detailed information about a specific alias, including which version it currently points to and its metadata.
    /// </remarks>
    public Task<ApiResult<DescribeContactFlowModuleAliasResponse, DescribeContactFlowModuleAliasError>> DescribeContactFlowModuleAliasAsResult(DescribeContactFlowModuleAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/alias/{AliasId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
                new TemplateParam("AliasId", request.AliasId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeContactFlowModuleAliasResponse>(),
            DescribeContactFlowModuleAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Contact Flow Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateContactFlowAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the name, description, or flow version associated with an alias.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateContactFlowAlias(UpdateContactFlowAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/alias/{AliasId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
                new TemplateParam("AliasId", request.AliasId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateContactFlowAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Contact Flow Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateContactFlowAliasError"/> instance.</returns>
    /// <remarks>
    /// Updates the name, description, or flow version associated with an alias.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateContactFlowAliasError>> UpdateContactFlowAliasAsResult(UpdateContactFlowAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/alias/{AliasId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
                new TemplateParam("AliasId", request.AliasId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateContactFlowAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Contact Flow Module Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateContactFlowModuleAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a specific Aliases metadata, including the version it’s tied to, it’s name, and description.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateContactFlowModuleAlias(UpdateContactFlowModuleAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/alias/{AliasId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
                new TemplateParam("AliasId", request.AliasId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateContactFlowModuleAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Contact Flow Module Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateContactFlowModuleAliasError"/> instance.</returns>
    /// <remarks>
    /// Updates a specific Aliases metadata, including the version it’s tied to, it’s name, and description.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateContactFlowModuleAliasError>> UpdateContactFlowModuleAliasAsResult(UpdateContactFlowModuleAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/alias/{AliasId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
                new TemplateParam("AliasId", request.AliasId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateContactFlowModuleAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
