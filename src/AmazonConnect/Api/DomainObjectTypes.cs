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
using AmazonConnect.Requests.DomainObjectTypes;

namespace AmazonConnect.Api;

public sealed class DomainObjectTypes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DomainObjectTypes(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Domain Object Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDomainObjectTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a DomainObjectType for the given Domain and ObjectType name.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteDomainObjectType(DeleteDomainObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/domain-object-types/{ObjectTypeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteDomainObjectTypeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Domain Object Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteDomainObjectTypeError"/> instance.</returns>
    /// <remarks>
    /// Delete a DomainObjectType for the given Domain and ObjectType name.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteDomainObjectTypeError>> DeleteDomainObjectTypeAsResult(DeleteDomainObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/domain-object-types/{ObjectTypeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteDomainObjectTypeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Domain Object Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDomainObjectTypeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDomainObjectTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return a DomainObjectType for the input Domain and ObjectType names.
    /// </remarks>
    public Task<GetDomainObjectTypeResponse> GetDomainObjectType(GetDomainObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/domain-object-types/{ObjectTypeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDomainObjectTypeResponse>(),
            GetDomainObjectTypeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Domain Object Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDomainObjectTypeResponse"/> of <see cref="GetDomainObjectTypeError"/> instance.</returns>
    /// <remarks>
    /// Return a DomainObjectType for the input Domain and ObjectType names.
    /// </remarks>
    public Task<ApiResult<GetDomainObjectTypeResponse, GetDomainObjectTypeError>> GetDomainObjectTypeAsResult(GetDomainObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/domain-object-types/{ObjectTypeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDomainObjectTypeResponse>(),
            GetDomainObjectTypeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domain Object Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDomainObjectTypesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDomainObjectTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all DomainObjectType(s) in a Customer Profiles domain.
    /// </remarks>
    public Task<ListDomainObjectTypesResponse> ListDomainObjectTypes(ListDomainObjectTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/domain-object-types"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDomainObjectTypesResponse>(),
            ListDomainObjectTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domain Object Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDomainObjectTypesResponse"/> of <see cref="ListDomainObjectTypesError"/> instance.</returns>
    /// <remarks>
    /// List all DomainObjectType(s) in a Customer Profiles domain.
    /// </remarks>
    public Task<ApiResult<ListDomainObjectTypesResponse, ListDomainObjectTypesError>> ListDomainObjectTypesAsResult(ListDomainObjectTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/domain-object-types"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDomainObjectTypesResponse>(),
            ListDomainObjectTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Domain Object Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutDomainObjectTypeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutDomainObjectTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create/Update a DomainObjectType in a Customer Profiles domain. To create a new DomainObjectType, Data Store needs to be enabled on the Domain.
    /// </remarks>
    public Task<PutDomainObjectTypeResponse> PutDomainObjectType(PutDomainObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/domain-object-types/{ObjectTypeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutDomainObjectTypeResponse>(),
            PutDomainObjectTypeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Domain Object Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PutDomainObjectTypeResponse"/> of <see cref="PutDomainObjectTypeError"/> instance.</returns>
    /// <remarks>
    /// Create/Update a DomainObjectType in a Customer Profiles domain. To create a new DomainObjectType, Data Store needs to be enabled on the Domain.
    /// </remarks>
    public Task<ApiResult<PutDomainObjectTypeResponse, PutDomainObjectTypeError>> PutDomainObjectTypeAsResult(PutDomainObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/domain-object-types/{ObjectTypeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutDomainObjectTypeResponse>(),
            PutDomainObjectTypeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
