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
using AmazonConnect.Requests.IntegrationAssociations;

namespace AmazonConnect.Api;

public sealed class IntegrationAssociations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal IntegrationAssociations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Integration Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateIntegrationAssociationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateIntegrationAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon Web Services resource association with an Connect Customer instance.
    /// </remarks>
    public Task<CreateIntegrationAssociationResponse> CreateIntegrationAssociation(CreateIntegrationAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/integration-associations"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateIntegrationAssociationResponse>(),
            CreateIntegrationAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Integration Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateIntegrationAssociationResponse"/> of <see cref="CreateIntegrationAssociationError"/> instance.</returns>
    /// <remarks>
    /// Creates an Amazon Web Services resource association with an Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<CreateIntegrationAssociationResponse, CreateIntegrationAssociationError>> CreateIntegrationAssociationAsResult(CreateIntegrationAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/integration-associations"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateIntegrationAssociationResponse>(),
            CreateIntegrationAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Integration Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteIntegrationAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an Amazon Web Services resource association from an Connect Customer instance. The association must not have any use cases associated with it.
    /// </remarks>
    public Task<string> DeleteIntegrationAssociation(DeleteIntegrationAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/integration-associations/{IntegrationAssociationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("IntegrationAssociationId", request.IntegrationAssociationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteIntegrationAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Integration Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteIntegrationAssociationError"/> instance.</returns>
    /// <remarks>
    /// Deletes an Amazon Web Services resource association from an Connect Customer instance. The association must not have any use cases associated with it.
    /// </remarks>
    public Task<ApiResult<string, DeleteIntegrationAssociationError>> DeleteIntegrationAssociationAsResult(DeleteIntegrationAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/integration-associations/{IntegrationAssociationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("IntegrationAssociationId", request.IntegrationAssociationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteIntegrationAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Integration Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIntegrationAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIntegrationAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides summary information about the Amazon Web Services resource associations for the specified Connect Customer instance.
    /// </remarks>
    public Task<ListIntegrationAssociationsResponse> ListIntegrationAssociations(ListIntegrationAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/integration-associations"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("integrationType", request.IntegrationType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("integrationArn", request.IntegrationArn),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIntegrationAssociationsResponse>(),
            ListIntegrationAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Integration Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListIntegrationAssociationsResponse"/> of <see cref="ListIntegrationAssociationsError"/> instance.</returns>
    /// <remarks>
    /// Provides summary information about the Amazon Web Services resource associations for the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<ListIntegrationAssociationsResponse, ListIntegrationAssociationsError>> ListIntegrationAssociationsAsResult(ListIntegrationAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/integration-associations"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("integrationType", request.IntegrationType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("integrationArn", request.IntegrationArn),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIntegrationAssociationsResponse>(),
            ListIntegrationAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
