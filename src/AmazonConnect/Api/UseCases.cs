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
using AmazonConnect.Requests.UseCases;

namespace AmazonConnect.Api;

public sealed class UseCases
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal UseCases(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Use Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateUseCaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateUseCaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a use case for an integration association.
    /// </remarks>
    public Task<CreateUseCaseResponse> CreateUseCase(CreateUseCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/integration-associations/{IntegrationAssociationId}/use-cases"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("IntegrationAssociationId", request.IntegrationAssociationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateUseCaseResponse>(),
            CreateUseCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Use Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateUseCaseResponse"/> of <see cref="CreateUseCaseError"/> instance.</returns>
    /// <remarks>
    /// Creates a use case for an integration association.
    /// </remarks>
    public Task<ApiResult<CreateUseCaseResponse, CreateUseCaseError>> CreateUseCaseAsResult(CreateUseCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/integration-associations/{IntegrationAssociationId}/use-cases"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("IntegrationAssociationId", request.IntegrationAssociationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateUseCaseResponse>(),
            CreateUseCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Use Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteUseCaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a use case from an integration association.
    /// </remarks>
    public Task<string> DeleteUseCase(DeleteUseCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/instance/{InstanceId}/integration-associations/{IntegrationAssociationId}/use-cases/{UseCaseId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("IntegrationAssociationId", request.IntegrationAssociationId),
                new TemplateParam("UseCaseId", request.UseCaseId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteUseCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Use Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteUseCaseError"/> instance.</returns>
    /// <remarks>
    /// Deletes a use case from an integration association.
    /// </remarks>
    public Task<ApiResult<string, DeleteUseCaseError>> DeleteUseCaseAsResult(DeleteUseCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/instance/{InstanceId}/integration-associations/{IntegrationAssociationId}/use-cases/{UseCaseId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("IntegrationAssociationId", request.IntegrationAssociationId),
                new TemplateParam("UseCaseId", request.UseCaseId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteUseCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Use Cases
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListUseCasesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListUseCasesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the use cases for the integration association.
    /// </remarks>
    public Task<ListUseCasesResponse> ListUseCases(ListUseCasesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/integration-associations/{IntegrationAssociationId}/use-cases"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("IntegrationAssociationId", request.IntegrationAssociationId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListUseCasesResponse>(),
            ListUseCasesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Use Cases
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListUseCasesResponse"/> of <see cref="ListUseCasesError"/> instance.</returns>
    /// <remarks>
    /// Lists the use cases for the integration association.
    /// </remarks>
    public Task<ApiResult<ListUseCasesResponse, ListUseCasesError>> ListUseCasesAsResult(ListUseCasesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/integration-associations/{IntegrationAssociationId}/use-cases"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("IntegrationAssociationId", request.IntegrationAssociationId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListUseCasesResponse>(),
            ListUseCasesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
