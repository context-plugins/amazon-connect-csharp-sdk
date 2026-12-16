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
using AmazonConnect.Requests.ObjectTypes;

namespace AmazonConnect.Api;

public sealed class ObjectTypes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ObjectTypes(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Profile Object Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteProfileObjectTypeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteProfileObjectTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a ProfileObjectType from a specific domain as well as removes all the ProfileObjects of that type. It also disables integrations from this specific ProfileObjectType. In addition, it scrubs all of the fields of the standard profile that were populated from this ProfileObjectType.
    /// </remarks>
    public Task<DeleteProfileObjectTypeResponse> DeleteProfileObjectType(DeleteProfileObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/object-types/{ObjectTypeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteProfileObjectTypeResponse>(),
            DeleteProfileObjectTypeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Profile Object Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteProfileObjectTypeResponse"/> of <see cref="DeleteProfileObjectTypeError"/> instance.</returns>
    /// <remarks>
    /// Removes a ProfileObjectType from a specific domain as well as removes all the ProfileObjects of that type. It also disables integrations from this specific ProfileObjectType. In addition, it scrubs all of the fields of the standard profile that were populated from this ProfileObjectType.
    /// </remarks>
    public Task<ApiResult<DeleteProfileObjectTypeResponse, DeleteProfileObjectTypeError>> DeleteProfileObjectTypeAsResult(DeleteProfileObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/object-types/{ObjectTypeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteProfileObjectTypeResponse>(),
            DeleteProfileObjectTypeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Profile Object Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetProfileObjectTypeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProfileObjectTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the object types for a specific domain.
    /// </remarks>
    public Task<GetProfileObjectTypeResponse> GetProfileObjectType(GetProfileObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/object-types/{ObjectTypeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetProfileObjectTypeResponse>(),
            GetProfileObjectTypeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Profile Object Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetProfileObjectTypeResponse"/> of <see cref="GetProfileObjectTypeError"/> instance.</returns>
    /// <remarks>
    /// Returns the object types for a specific domain.
    /// </remarks>
    public Task<ApiResult<GetProfileObjectTypeResponse, GetProfileObjectTypeError>> GetProfileObjectTypeAsResult(GetProfileObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/object-types/{ObjectTypeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetProfileObjectTypeResponse>(),
            GetProfileObjectTypeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Profile Object Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProfileObjectTypesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProfileObjectTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all of the templates available within the service.
    /// </remarks>
    public Task<ListProfileObjectTypesResponse> ListProfileObjectTypes(ListProfileObjectTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/object-types"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProfileObjectTypesResponse>(),
            ListProfileObjectTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Profile Object Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListProfileObjectTypesResponse"/> of <see cref="ListProfileObjectTypesError"/> instance.</returns>
    /// <remarks>
    /// Lists all of the templates available within the service.
    /// </remarks>
    public Task<ApiResult<ListProfileObjectTypesResponse, ListProfileObjectTypesError>> ListProfileObjectTypesAsResult(ListProfileObjectTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/object-types"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProfileObjectTypesResponse>(),
            ListProfileObjectTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Profile Object Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutProfileObjectTypeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutProfileObjectTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Defines a ProfileObjectType. To add or remove tags on an existing ObjectType, see TagResource/UntagResource.
    /// </remarks>
    public Task<PutProfileObjectTypeResponse> PutProfileObjectType(PutProfileObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/object-types/{ObjectTypeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutProfileObjectTypeResponse>(),
            PutProfileObjectTypeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Profile Object Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PutProfileObjectTypeResponse"/> of <see cref="PutProfileObjectTypeError"/> instance.</returns>
    /// <remarks>
    /// Defines a ProfileObjectType. To add or remove tags on an existing ObjectType, see TagResource/UntagResource.
    /// </remarks>
    public Task<ApiResult<PutProfileObjectTypeResponse, PutProfileObjectTypeError>> PutProfileObjectTypeAsResult(PutProfileObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/object-types/{ObjectTypeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutProfileObjectTypeResponse>(),
            PutProfileObjectTypeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
