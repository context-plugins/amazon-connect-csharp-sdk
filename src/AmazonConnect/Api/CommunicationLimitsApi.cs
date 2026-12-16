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
using AmazonConnect.Requests.CommunicationLimitsApi;

namespace AmazonConnect.Api;

public sealed class CommunicationLimitsApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CommunicationLimitsApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Campaign Communication Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCampaignCommunicationLimitsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the communication limits config for a campaign. This API is idempotent.
    /// </remarks>
    public Task<string> DeleteCampaignCommunicationLimits(DeleteCampaignCommunicationLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/communication-limits"),
            [new TemplateParam("id", request.Id)],
            [new Param("config", request.Config)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteCampaignCommunicationLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Campaign Communication Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteCampaignCommunicationLimitsError"/> instance.</returns>
    /// <remarks>
    /// Deletes the communication limits config for a campaign. This API is idempotent.
    /// </remarks>
    public Task<ApiResult<string, DeleteCampaignCommunicationLimitsError>> DeleteCampaignCommunicationLimitsAsResult(DeleteCampaignCommunicationLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/communication-limits"),
            [new TemplateParam("id", request.Id)],
            [new Param("config", request.Config)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteCampaignCommunicationLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Communication Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetInstanceCommunicationLimitsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInstanceCommunicationLimitsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the instance communication limits.
    /// </remarks>
    public Task<GetInstanceCommunicationLimitsResponse> GetInstanceCommunicationLimits(GetInstanceCommunicationLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi(
                "/v2/connect-instance/{connectInstanceId}/communication-limits"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInstanceCommunicationLimitsResponse>(),
            GetInstanceCommunicationLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Communication Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetInstanceCommunicationLimitsResponse"/> of <see cref="GetInstanceCommunicationLimitsError"/> instance.</returns>
    /// <remarks>
    /// Get the instance communication limits.
    /// </remarks>
    public Task<ApiResult<GetInstanceCommunicationLimitsResponse, GetInstanceCommunicationLimitsError>> GetInstanceCommunicationLimitsAsResult(GetInstanceCommunicationLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi(
                "/v2/connect-instance/{connectInstanceId}/communication-limits"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInstanceCommunicationLimitsResponse>(),
            GetInstanceCommunicationLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Instance Communication Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutInstanceCommunicationLimitsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Put the instance communication limits. This API is idempotent.
    /// </remarks>
    public Task<string> PutInstanceCommunicationLimits(PutInstanceCommunicationLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi(
                "/v2/connect-instance/{connectInstanceId}/communication-limits"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            PutInstanceCommunicationLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Instance Communication Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="PutInstanceCommunicationLimitsError"/> instance.</returns>
    /// <remarks>
    /// Put the instance communication limits. This API is idempotent.
    /// </remarks>
    public Task<ApiResult<string, PutInstanceCommunicationLimitsError>> PutInstanceCommunicationLimitsAsResult(PutInstanceCommunicationLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi(
                "/v2/connect-instance/{connectInstanceId}/communication-limits"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            PutInstanceCommunicationLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign Communication Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCampaignCommunicationLimitsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the communication limits config for a campaign. This API is idempotent.
    /// </remarks>
    public Task<string> UpdateCampaignCommunicationLimits(UpdateCampaignCommunicationLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/communication-limits"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateCampaignCommunicationLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign Communication Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateCampaignCommunicationLimitsError"/> instance.</returns>
    /// <remarks>
    /// Updates the communication limits config for a campaign. This API is idempotent.
    /// </remarks>
    public Task<ApiResult<string, UpdateCampaignCommunicationLimitsError>> UpdateCampaignCommunicationLimitsAsResult(UpdateCampaignCommunicationLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/communication-limits"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateCampaignCommunicationLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
