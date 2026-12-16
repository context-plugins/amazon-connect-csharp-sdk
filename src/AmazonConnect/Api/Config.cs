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
using AmazonConnect.Requests.Config;

namespace AmazonConnect.Api;

public sealed class Config
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Config(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Connect Instance Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConnectInstanceConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a connect instance config from the specified AWS account.
    /// </remarks>
    public Task<string> DeleteConnectInstanceConfig(DeleteConnectInstanceConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/connect-instance/{connectInstanceId}/config"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteConnectInstanceConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Connect Instance Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteConnectInstanceConfigError"/> instance.</returns>
    /// <remarks>
    /// Deletes a connect instance config from the specified AWS account.
    /// </remarks>
    public Task<ApiResult<string, DeleteConnectInstanceConfigError>> DeleteConnectInstanceConfigAsResult(DeleteConnectInstanceConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/connect-instance/{connectInstanceId}/config"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteConnectInstanceConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Connect Instance Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a connect instance config from the specified AWS account.
    /// </remarks>
    public Task<string> DeleteConnectInstanceConfigAmazonConnectServiceConfigApi(DeleteConnectInstanceConfigAmazonConnectServiceConfigApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/config"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [new Param("campaignDeletionPolicy", request.CampaignDeletionPolicy)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Connect Instance Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError"/> instance.</returns>
    /// <remarks>
    /// Deletes a connect instance config from the specified AWS account.
    /// </remarks>
    public Task<ApiResult<string, DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError>> DeleteConnectInstanceConfigAmazonConnectServiceConfigApiAsResult(DeleteConnectInstanceConfigAmazonConnectServiceConfigApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/config"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [new Param("campaignDeletionPolicy", request.CampaignDeletionPolicy)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connect Instance Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConnectInstanceConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConnectInstanceConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the specific Connect instance config.
    /// </remarks>
    public Task<GetConnectInstanceConfigResponse> GetConnectInstanceConfig(GetConnectInstanceConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/connect-instance/{connectInstanceId}/config"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectInstanceConfigResponse>(),
            GetConnectInstanceConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connect Instance Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetConnectInstanceConfigResponse"/> of <see cref="GetConnectInstanceConfigError"/> instance.</returns>
    /// <remarks>
    /// Get the specific Connect instance config.
    /// </remarks>
    public Task<ApiResult<GetConnectInstanceConfigResponse, GetConnectInstanceConfigError>> GetConnectInstanceConfigAsResult(GetConnectInstanceConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/connect-instance/{connectInstanceId}/config"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectInstanceConfigResponse>(),
            GetConnectInstanceConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connect Instance Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConnectInstanceConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConnectInstanceConfig1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the specific Connect instance config.
    /// </remarks>
    public Task<GetConnectInstanceConfigResponse> GetConnectInstanceConfig1(GetConnectInstanceConfig1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/config"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectInstanceConfigResponse>(),
            GetConnectInstanceConfig1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connect Instance Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetConnectInstanceConfigResponse"/> of <see cref="GetConnectInstanceConfig1Error"/> instance.</returns>
    /// <remarks>
    /// Get the specific Connect instance config.
    /// </remarks>
    public Task<ApiResult<GetConnectInstanceConfigResponse, GetConnectInstanceConfig1Error>> GetConnectInstanceConfig1AsResult(GetConnectInstanceConfig1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/config"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectInstanceConfigResponse>(),
            GetConnectInstanceConfig1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Quick Connect Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateQuickConnectConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration settings for the specified quick connect.
    /// </remarks>
    public Task<string> UpdateQuickConnectConfig(UpdateQuickConnectConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/quick-connects/{InstanceId}/{QuickConnectId}/config"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("QuickConnectId", request.QuickConnectId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateQuickConnectConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Quick Connect Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateQuickConnectConfigError"/> instance.</returns>
    /// <remarks>
    /// Updates the configuration settings for the specified quick connect.
    /// </remarks>
    public Task<ApiResult<string, UpdateQuickConnectConfigError>> UpdateQuickConnectConfigAsResult(UpdateQuickConnectConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/quick-connects/{InstanceId}/{QuickConnectId}/config"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("QuickConnectId", request.QuickConnectId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateQuickConnectConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update User Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateUserConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration settings for the specified user, including per-channel auto-accept and after contact work (ACW) timeout settings. This operation replaces the UpdateUserPhoneConfig API. While UpdateUserPhoneConfig applies the same ACW timeout to all channels, UpdateUserConfig allows you to set different auto-accept and ACW timeout values for each channel type.
    /// </remarks>
    public Task<string> UpdateUserConfig(UpdateUserConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users/{InstanceId}/{UserId}/config"),
            [new TemplateParam("UserId", request.UserId), new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateUserConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update User Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateUserConfigError"/> instance.</returns>
    /// <remarks>
    /// Updates the configuration settings for the specified user, including per-channel auto-accept and after contact work (ACW) timeout settings. This operation replaces the UpdateUserPhoneConfig API. While UpdateUserPhoneConfig applies the same ACW timeout to all channels, UpdateUserConfig allows you to set different auto-accept and ACW timeout values for each channel type.
    /// </remarks>
    public Task<ApiResult<string, UpdateUserConfigError>> UpdateUserConfigAsResult(UpdateUserConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/users/{InstanceId}/{UserId}/config"),
            [new TemplateParam("UserId", request.UserId), new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateUserConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
