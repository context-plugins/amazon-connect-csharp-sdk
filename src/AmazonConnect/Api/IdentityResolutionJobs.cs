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
using AmazonConnect.Requests.IdentityResolutionJobs;

namespace AmazonConnect.Api;

public sealed class IdentityResolutionJobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal IdentityResolutionJobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Auto Merging Preview
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAutoMergingPreviewResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAutoMergingPreviewError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Tests the auto-merging settings of your Identity Resolution Job without merging your data. It randomly selects a sample of matching groups from the existing matching results, and applies the automerging settings that you provided. You can then view the number of profiles in the sample, the number of matches, and the number of profiles identified to be merged. This enables you to evaluate the accuracy of the attributes in your matching list. You can't view which profiles are matched and would be merged. We strongly recommend you use this API to do a dry run of the automerging process before running the Identity Resolution Job. Include at least two matching attributes. If your matching list includes too few attributes (such as only FirstName or only LastName), there may be a large number of matches. This increases the chances of erroneous merges.
    /// </remarks>
    public Task<GetAutoMergingPreviewResponse> GetAutoMergingPreview(GetAutoMergingPreviewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/identity-resolution-jobs/auto-merging-preview"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetAutoMergingPreviewResponse>(),
            GetAutoMergingPreviewError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Auto Merging Preview
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAutoMergingPreviewResponse"/> of <see cref="GetAutoMergingPreviewError"/> instance.</returns>
    /// <remarks>
    /// Tests the auto-merging settings of your Identity Resolution Job without merging your data. It randomly selects a sample of matching groups from the existing matching results, and applies the automerging settings that you provided. You can then view the number of profiles in the sample, the number of matches, and the number of profiles identified to be merged. This enables you to evaluate the accuracy of the attributes in your matching list. You can't view which profiles are matched and would be merged. We strongly recommend you use this API to do a dry run of the automerging process before running the Identity Resolution Job. Include at least two matching attributes. If your matching list includes too few attributes (such as only FirstName or only LastName), there may be a large number of matches. This increases the chances of erroneous merges.
    /// </remarks>
    public Task<ApiResult<GetAutoMergingPreviewResponse, GetAutoMergingPreviewError>> GetAutoMergingPreviewAsResult(GetAutoMergingPreviewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/identity-resolution-jobs/auto-merging-preview"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetAutoMergingPreviewResponse>(),
            GetAutoMergingPreviewError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Identity Resolution Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIdentityResolutionJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIdentityResolutionJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about an Identity Resolution Job in a specific domain. Identity Resolution Jobs are set up using the Amazon Connect admin console. For more information, see Use Identity Resolution to consolidate similar profiles.
    /// </remarks>
    public Task<GetIdentityResolutionJobResponse> GetIdentityResolutionJob(GetIdentityResolutionJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/identity-resolution-jobs/{JobId}"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("JobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIdentityResolutionJobResponse>(),
            GetIdentityResolutionJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Identity Resolution Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetIdentityResolutionJobResponse"/> of <see cref="GetIdentityResolutionJobError"/> instance.</returns>
    /// <remarks>
    /// Returns information about an Identity Resolution Job in a specific domain. Identity Resolution Jobs are set up using the Amazon Connect admin console. For more information, see Use Identity Resolution to consolidate similar profiles.
    /// </remarks>
    public Task<ApiResult<GetIdentityResolutionJobResponse, GetIdentityResolutionJobError>> GetIdentityResolutionJobAsResult(GetIdentityResolutionJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/identity-resolution-jobs/{JobId}"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("JobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIdentityResolutionJobResponse>(),
            GetIdentityResolutionJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Identity Resolution Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIdentityResolutionJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIdentityResolutionJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all of the Identity Resolution Jobs in your domain. The response sorts the list by JobStartTime.
    /// </remarks>
    public Task<ListIdentityResolutionJobsResponse> ListIdentityResolutionJobs(ListIdentityResolutionJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/identity-resolution-jobs"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIdentityResolutionJobsResponse>(),
            ListIdentityResolutionJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Identity Resolution Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListIdentityResolutionJobsResponse"/> of <see cref="ListIdentityResolutionJobsError"/> instance.</returns>
    /// <remarks>
    /// Lists all of the Identity Resolution Jobs in your domain. The response sorts the list by JobStartTime.
    /// </remarks>
    public Task<ApiResult<ListIdentityResolutionJobsResponse, ListIdentityResolutionJobsError>> ListIdentityResolutionJobsAsResult(ListIdentityResolutionJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/identity-resolution-jobs"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIdentityResolutionJobsResponse>(),
            ListIdentityResolutionJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
