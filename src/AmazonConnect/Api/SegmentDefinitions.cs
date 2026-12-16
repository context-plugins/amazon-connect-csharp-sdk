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
using AmazonConnect.Requests.SegmentDefinitions;

namespace AmazonConnect.Api;

public sealed class SegmentDefinitions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SegmentDefinitions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Segment Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSegmentDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSegmentDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a segment definition associated to the given domain.
    /// </remarks>
    public Task<CreateSegmentDefinitionResponse> CreateSegmentDefinition(CreateSegmentDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segment-definitions/{SegmentDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSegmentDefinitionResponse>(),
            CreateSegmentDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Segment Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateSegmentDefinitionResponse"/> of <see cref="CreateSegmentDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Creates a segment definition associated to the given domain.
    /// </remarks>
    public Task<ApiResult<CreateSegmentDefinitionResponse, CreateSegmentDefinitionError>> CreateSegmentDefinitionAsResult(CreateSegmentDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/segment-definitions/{SegmentDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSegmentDefinitionResponse>(),
            CreateSegmentDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Segment Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteSegmentDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSegmentDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a segment definition from the domain.
    /// </remarks>
    public Task<DeleteSegmentDefinitionResponse> DeleteSegmentDefinition(DeleteSegmentDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segment-definitions/{SegmentDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteSegmentDefinitionResponse>(),
            DeleteSegmentDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Segment Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteSegmentDefinitionResponse"/> of <see cref="DeleteSegmentDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Deletes a segment definition from the domain.
    /// </remarks>
    public Task<ApiResult<DeleteSegmentDefinitionResponse, DeleteSegmentDefinitionError>> DeleteSegmentDefinitionAsResult(DeleteSegmentDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/segment-definitions/{SegmentDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteSegmentDefinitionResponse>(),
            DeleteSegmentDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Segment Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSegmentDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSegmentDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a segment definition from the domain.
    /// </remarks>
    public Task<GetSegmentDefinitionResponse> GetSegmentDefinition(GetSegmentDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segment-definitions/{SegmentDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSegmentDefinitionResponse>(),
            GetSegmentDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Segment Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSegmentDefinitionResponse"/> of <see cref="GetSegmentDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Gets a segment definition from the domain.
    /// </remarks>
    public Task<ApiResult<GetSegmentDefinitionResponse, GetSegmentDefinitionError>> GetSegmentDefinitionAsResult(GetSegmentDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/segment-definitions/{SegmentDefinitionName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSegmentDefinitionResponse>(),
            GetSegmentDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Segment Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSegmentDefinitionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSegmentDefinitionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all segment definitions under a domain.
    /// </remarks>
    public Task<ListSegmentDefinitionsResponse> ListSegmentDefinitions(ListSegmentDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segment-definitions"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSegmentDefinitionsResponse>(),
            ListSegmentDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Segment Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSegmentDefinitionsResponse"/> of <see cref="ListSegmentDefinitionsError"/> instance.</returns>
    /// <remarks>
    /// Lists all segment definitions under a domain.
    /// </remarks>
    public Task<ApiResult<ListSegmentDefinitionsResponse, ListSegmentDefinitionsError>> ListSegmentDefinitionsAsResult(ListSegmentDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/segment-definitions"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSegmentDefinitionsResponse>(),
            ListSegmentDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
