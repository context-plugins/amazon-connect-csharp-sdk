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
using AmazonConnect.Requests.UploadJobs;

namespace AmazonConnect.Api;

public sealed class UploadJobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal UploadJobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Upload Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateUploadJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateUploadJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Upload job to ingest data for segment imports. The metadata is created for the job with the provided field mapping and unique key.
    /// </remarks>
    public Task<CreateUploadJobResponse> CreateUploadJob(CreateUploadJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/upload-jobs"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateUploadJobResponse>(),
            CreateUploadJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Upload Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateUploadJobResponse"/> of <see cref="CreateUploadJobError"/> instance.</returns>
    /// <remarks>
    /// Creates an Upload job to ingest data for segment imports. The metadata is created for the job with the provided field mapping and unique key.
    /// </remarks>
    public Task<ApiResult<CreateUploadJobResponse, CreateUploadJobError>> CreateUploadJobAsResult(CreateUploadJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/upload-jobs"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateUploadJobResponse>(),
            CreateUploadJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Upload Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetUploadJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetUploadJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API retrieves the details of a specific upload job.
    /// </remarks>
    public Task<GetUploadJobResponse> GetUploadJob(GetUploadJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/upload-jobs/{JobId}"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("JobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetUploadJobResponse>(),
            GetUploadJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Upload Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetUploadJobResponse"/> of <see cref="GetUploadJobError"/> instance.</returns>
    /// <remarks>
    /// This API retrieves the details of a specific upload job.
    /// </remarks>
    public Task<ApiResult<GetUploadJobResponse, GetUploadJobError>> GetUploadJobAsResult(GetUploadJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/upload-jobs/{JobId}"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("JobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetUploadJobResponse>(),
            GetUploadJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Upload Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListUploadJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListUploadJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API retrieves a list of upload jobs for the specified domain.
    /// </remarks>
    public Task<ListUploadJobsResponse> ListUploadJobs(ListUploadJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/upload-jobs"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListUploadJobsResponse>(),
            ListUploadJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Upload Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListUploadJobsResponse"/> of <see cref="ListUploadJobsError"/> instance.</returns>
    /// <remarks>
    /// This API retrieves a list of upload jobs for the specified domain.
    /// </remarks>
    public Task<ApiResult<ListUploadJobsResponse, ListUploadJobsError>> ListUploadJobsAsResult(ListUploadJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/upload-jobs"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListUploadJobsResponse>(),
            ListUploadJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Upload Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartUploadJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API starts the processing of an upload job to ingest profile data.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StartUploadJob(StartUploadJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/upload-jobs/{JobId}"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("JobId", request.JobId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StartUploadJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Upload Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="StartUploadJobError"/> instance.</returns>
    /// <remarks>
    /// This API starts the processing of an upload job to ingest profile data.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartUploadJobError>> StartUploadJobAsResult(StartUploadJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/upload-jobs/{JobId}"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("JobId", request.JobId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StartUploadJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
