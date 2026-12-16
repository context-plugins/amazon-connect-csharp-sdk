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
using AmazonConnect.Requests.Onboarding;

namespace AmazonConnect.Api;

public sealed class Onboarding
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Onboarding(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Instance Onboarding Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteInstanceOnboardingJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete the Connect Campaigns onboarding job for the specified Amazon Connect instance.
    /// </remarks>
    public Task<string> DeleteInstanceOnboardingJob(DeleteInstanceOnboardingJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/connect-instance/{connectInstanceId}/onboarding"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteInstanceOnboardingJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Onboarding Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteInstanceOnboardingJobError"/> instance.</returns>
    /// <remarks>
    /// Delete the Connect Campaigns onboarding job for the specified Amazon Connect instance.
    /// </remarks>
    public Task<ApiResult<string, DeleteInstanceOnboardingJobError>> DeleteInstanceOnboardingJobAsResult(DeleteInstanceOnboardingJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/connect-instance/{connectInstanceId}/onboarding"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteInstanceOnboardingJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Onboarding Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteInstanceOnboardingJob1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete the Connect Campaigns onboarding job for the specified Amazon Connect instance.
    /// </remarks>
    public Task<string> DeleteInstanceOnboardingJob1(DeleteInstanceOnboardingJob1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/onboarding"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteInstanceOnboardingJob1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Onboarding Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteInstanceOnboardingJob1Error"/> instance.</returns>
    /// <remarks>
    /// Delete the Connect Campaigns onboarding job for the specified Amazon Connect instance.
    /// </remarks>
    public Task<ApiResult<string, DeleteInstanceOnboardingJob1Error>> DeleteInstanceOnboardingJob1AsResult(DeleteInstanceOnboardingJob1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/onboarding"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteInstanceOnboardingJob1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Onboarding Job Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetInstanceOnboardingJobStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInstanceOnboardingJobStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the specific instance onboarding job status.
    /// </remarks>
    public Task<GetInstanceOnboardingJobStatusResponse> GetInstanceOnboardingJobStatus(GetInstanceOnboardingJobStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/connect-instance/{connectInstanceId}/onboarding"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInstanceOnboardingJobStatusResponse>(),
            GetInstanceOnboardingJobStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Onboarding Job Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetInstanceOnboardingJobStatusResponse"/> of <see cref="GetInstanceOnboardingJobStatusError"/> instance.</returns>
    /// <remarks>
    /// Get the specific instance onboarding job status.
    /// </remarks>
    public Task<ApiResult<GetInstanceOnboardingJobStatusResponse, GetInstanceOnboardingJobStatusError>> GetInstanceOnboardingJobStatusAsResult(GetInstanceOnboardingJobStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/connect-instance/{connectInstanceId}/onboarding"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInstanceOnboardingJobStatusResponse>(),
            GetInstanceOnboardingJobStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Onboarding Job Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetInstanceOnboardingJobStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInstanceOnboardingJobStatus1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the specific instance onboarding job status.
    /// </remarks>
    public Task<GetInstanceOnboardingJobStatusResponse> GetInstanceOnboardingJobStatus1(GetInstanceOnboardingJobStatus1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/onboarding"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInstanceOnboardingJobStatusResponse>(),
            GetInstanceOnboardingJobStatus1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Onboarding Job Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetInstanceOnboardingJobStatusResponse"/> of <see cref="GetInstanceOnboardingJobStatus1Error"/> instance.</returns>
    /// <remarks>
    /// Get the specific instance onboarding job status.
    /// </remarks>
    public Task<ApiResult<GetInstanceOnboardingJobStatusResponse, GetInstanceOnboardingJobStatus1Error>> GetInstanceOnboardingJobStatus1AsResult(GetInstanceOnboardingJobStatus1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/onboarding"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInstanceOnboardingJobStatusResponse>(),
            GetInstanceOnboardingJobStatus1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Instance Onboarding Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartInstanceOnboardingJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartInstanceOnboardingJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Onboard the specific Amazon Connect instance to Connect Campaigns.
    /// </remarks>
    public Task<StartInstanceOnboardingJobResponse> StartInstanceOnboardingJob(StartInstanceOnboardingJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/connect-instance/{connectInstanceId}/onboarding"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartInstanceOnboardingJobResponse>(),
            StartInstanceOnboardingJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Instance Onboarding Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartInstanceOnboardingJobResponse"/> of <see cref="StartInstanceOnboardingJobError"/> instance.</returns>
    /// <remarks>
    /// Onboard the specific Amazon Connect instance to Connect Campaigns.
    /// </remarks>
    public Task<ApiResult<StartInstanceOnboardingJobResponse, StartInstanceOnboardingJobError>> StartInstanceOnboardingJobAsResult(StartInstanceOnboardingJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/connect-instance/{connectInstanceId}/onboarding"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartInstanceOnboardingJobResponse>(),
            StartInstanceOnboardingJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Instance Onboarding Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartInstanceOnboardingJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartInstanceOnboardingJob1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Onboard the specific Amazon Connect instance to Connect Campaigns.
    /// </remarks>
    public Task<StartInstanceOnboardingJobResponse> StartInstanceOnboardingJob1(StartInstanceOnboardingJob1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/onboarding"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartInstanceOnboardingJobResponse>(),
            StartInstanceOnboardingJob1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Instance Onboarding Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartInstanceOnboardingJobResponse"/> of <see cref="StartInstanceOnboardingJob1Error"/> instance.</returns>
    /// <remarks>
    /// Onboard the specific Amazon Connect instance to Connect Campaigns.
    /// </remarks>
    public Task<ApiResult<StartInstanceOnboardingJobResponse, StartInstanceOnboardingJob1Error>> StartInstanceOnboardingJob1AsResult(StartInstanceOnboardingJob1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/onboarding"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartInstanceOnboardingJobResponse>(),
            StartInstanceOnboardingJob1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
