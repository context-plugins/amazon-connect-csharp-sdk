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
using AmazonConnect.Requests.FraudsterRegistrationJobApi;

namespace AmazonConnect.Api;

public sealed class FraudsterRegistrationJobApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FraudsterRegistrationJobApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Fraudster Registration Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeFraudsterRegistrationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the specified fraudster registration job.
    /// </remarks>
    public Task DescribeFraudsterRegistrationJob(DescribeFraudsterRegistrationJobOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Tertiary("/#DescribeFraudsterRegistrationJob"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DescribeFraudsterRegistrationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Fraudster Registration Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DescribeFraudsterRegistrationJobError"/> instance.</returns>
    /// <remarks>
    /// Describes the specified fraudster registration job.
    /// </remarks>
    public Task<ApiResult<VoidResponse, DescribeFraudsterRegistrationJobError>> DescribeFraudsterRegistrationJobAsResult(DescribeFraudsterRegistrationJobOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Tertiary("/#DescribeFraudsterRegistrationJob"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DescribeFraudsterRegistrationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Fraudster Registration Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFraudsterRegistrationJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all the fraudster registration jobs in the domain with the given JobStatus. If JobStatus is not provided, this lists all fraudster registration jobs in the given domain.
    /// </remarks>
    public Task ListFraudsterRegistrationJobs(ListFraudsterRegistrationJobsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Tertiary("/#ListFraudsterRegistrationJobs"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            ListFraudsterRegistrationJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Fraudster Registration Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="ListFraudsterRegistrationJobsError"/> instance.</returns>
    /// <remarks>
    /// Lists all the fraudster registration jobs in the domain with the given JobStatus. If JobStatus is not provided, this lists all fraudster registration jobs in the given domain.
    /// </remarks>
    public Task<ApiResult<VoidResponse, ListFraudsterRegistrationJobsError>> ListFraudsterRegistrationJobsAsResult(ListFraudsterRegistrationJobsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Tertiary("/#ListFraudsterRegistrationJobs"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            ListFraudsterRegistrationJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Fraudster Registration Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartFraudsterRegistrationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a new batch fraudster registration job using provided details.
    /// </remarks>
    public Task StartFraudsterRegistrationJob(StartFraudsterRegistrationJobOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Tertiary("/#StartFraudsterRegistrationJob"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            StartFraudsterRegistrationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Fraudster Registration Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="StartFraudsterRegistrationJobError"/> instance.</returns>
    /// <remarks>
    /// Starts a new batch fraudster registration job using provided details.
    /// </remarks>
    public Task<ApiResult<VoidResponse, StartFraudsterRegistrationJobError>> StartFraudsterRegistrationJobAsResult(StartFraudsterRegistrationJobOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Tertiary("/#StartFraudsterRegistrationJob"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            StartFraudsterRegistrationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
