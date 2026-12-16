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
using AmazonConnect.Requests.FlowAssociations;

namespace AmazonConnect.Api;

public sealed class FlowAssociations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FlowAssociations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a connect resource to a flow.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateFlow(AssociateFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/flow-associations/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AssociateFlowError"/> instance.</returns>
    /// <remarks>
    /// Associates a connect resource to a flow.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateFlowError>> AssociateFlowAsResult(AssociateFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/flow-associations/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a connect resource from a flow.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateFlow(DisassociateFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/flow-associations/{InstanceId}/{ResourceId}/{ResourceType}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ResourceId", request.ResourceId),
                new TemplateParam("ResourceType", request.ResourceType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DisassociateFlowError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a connect resource from a flow.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateFlowError>> DisassociateFlowAsResult(DisassociateFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/flow-associations/{InstanceId}/{ResourceId}/{ResourceType}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ResourceId", request.ResourceId),
                new TemplateParam("ResourceType", request.ResourceType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Flow Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetFlowAssociationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFlowAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the flow associated for a given resource.
    /// </remarks>
    public Task<GetFlowAssociationResponse> GetFlowAssociation(GetFlowAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/flow-associations/{InstanceId}/{ResourceId}/{ResourceType}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ResourceId", request.ResourceId),
                new TemplateParam("ResourceType", request.ResourceType),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFlowAssociationResponse>(),
            GetFlowAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Flow Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetFlowAssociationResponse"/> of <see cref="GetFlowAssociationError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the flow associated for a given resource.
    /// </remarks>
    public Task<ApiResult<GetFlowAssociationResponse, GetFlowAssociationError>> GetFlowAssociationAsResult(GetFlowAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/flow-associations/{InstanceId}/{ResourceId}/{ResourceType}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ResourceId", request.ResourceId),
                new TemplateParam("ResourceType", request.ResourceType),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFlowAssociationResponse>(),
            GetFlowAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
