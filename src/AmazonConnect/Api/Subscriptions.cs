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
using AmazonConnect.Requests.Subscriptions;

namespace AmazonConnect.Api;

public sealed class Subscriptions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Subscriptions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Segment Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteSegmentSubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSegmentSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a segment subscription for membership events. All active event notifications for this segment are stopped.
    /// </remarks>
    public Task<DeleteSegmentSubscriptionResponse> DeleteSegmentSubscription(DeleteSegmentSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segment-definitions/{SegmentDefinitionName}/subscriptions"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteSegmentSubscriptionResponse>(),
            DeleteSegmentSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Segment Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteSegmentSubscriptionResponse"/> of <see cref="DeleteSegmentSubscriptionError"/> instance.</returns>
    /// <remarks>
    /// Deletes a segment subscription for membership events. All active event notifications for this segment are stopped.
    /// </remarks>
    public Task<ApiResult<DeleteSegmentSubscriptionResponse, DeleteSegmentSubscriptionError>> DeleteSegmentSubscriptionAsResult(DeleteSegmentSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/segment-definitions/{SegmentDefinitionName}/subscriptions"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteSegmentSubscriptionResponse>(),
            DeleteSegmentSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Segment Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSegmentSubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSegmentSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the current subscription configuration, execution schedule, and status for segment membership events.
    /// </remarks>
    public Task<GetSegmentSubscriptionResponse> GetSegmentSubscription(GetSegmentSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segment-definitions/{SegmentDefinitionName}/subscriptions"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSegmentSubscriptionResponse>(),
            GetSegmentSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Segment Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSegmentSubscriptionResponse"/> of <see cref="GetSegmentSubscriptionError"/> instance.</returns>
    /// <remarks>
    /// Returns the current subscription configuration, execution schedule, and status for segment membership events.
    /// </remarks>
    public Task<ApiResult<GetSegmentSubscriptionResponse, GetSegmentSubscriptionError>> GetSegmentSubscriptionAsResult(GetSegmentSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/segment-definitions/{SegmentDefinitionName}/subscriptions"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSegmentSubscriptionResponse>(),
            GetSegmentSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Segment Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutSegmentSubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutSegmentSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates or updates a segment subscription for membership events. When a subscription is created, an initial snapshot is taken and the system begins monitoring for membership changes. You can optionally set a schedule configuration interval to control how often membership snapshots are run. The interval can be from 1 to 24 hours. If not set, the interval defaults to 24 hours. Scheduled snapshots run on a best-effort basis. If a scheduled snapshot takes longer than the configured interval, the next scheduled run does not start until the in-progress snapshot completes, so a run might be delayed or skipped and is not guaranteed to occur at exactly the requested time. For Classic segments, membership events are generated from these scheduled snapshots and also in near real-time as profile attribute changes occur. For SQL segments, membership events are generated only from the scheduled snapshots.
    /// </remarks>
    public Task<PutSegmentSubscriptionResponse> PutSegmentSubscription(PutSegmentSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segment-definitions/{SegmentDefinitionName}/subscriptions"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutSegmentSubscriptionResponse>(),
            PutSegmentSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Segment Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PutSegmentSubscriptionResponse"/> of <see cref="PutSegmentSubscriptionError"/> instance.</returns>
    /// <remarks>
    /// Creates or updates a segment subscription for membership events. When a subscription is created, an initial snapshot is taken and the system begins monitoring for membership changes. You can optionally set a schedule configuration interval to control how often membership snapshots are run. The interval can be from 1 to 24 hours. If not set, the interval defaults to 24 hours. Scheduled snapshots run on a best-effort basis. If a scheduled snapshot takes longer than the configured interval, the next scheduled run does not start until the in-progress snapshot completes, so a run might be delayed or skipped and is not guaranteed to occur at exactly the requested time. For Classic segments, membership events are generated from these scheduled snapshots and also in near real-time as profile attribute changes occur. For SQL segments, membership events are generated only from the scheduled snapshots.
    /// </remarks>
    public Task<ApiResult<PutSegmentSubscriptionResponse, PutSegmentSubscriptionError>> PutSegmentSubscriptionAsResult(PutSegmentSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/segment-definitions/{SegmentDefinitionName}/subscriptions"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutSegmentSubscriptionResponse>(),
            PutSegmentSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
