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
using AmazonConnect.Requests.SegmentStreams;

namespace AmazonConnect.Api;

public sealed class SegmentStreams
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SegmentStreams(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Stream For Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateStreamForSegmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates an Amazon Kinesis data stream to receive segment membership events for a given domain. This is a domain-level configuration that applies to all segment subscriptions within the domain. A domain can have only one associated stream at a time.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateStreamForSegments(AssociateStreamForSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segment-streams"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateStreamForSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Stream For Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AssociateStreamForSegmentsError"/> instance.</returns>
    /// <remarks>
    /// Associates an Amazon Kinesis data stream to receive segment membership events for a given domain. This is a domain-level configuration that applies to all segment subscriptions within the domain. A domain can have only one associated stream at a time.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateStreamForSegmentsError>> AssociateStreamForSegmentsAsResult(AssociateStreamForSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/segment-streams"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateStreamForSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Stream For Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DisassociateStreamForSegmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateStreamForSegmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates the Amazon Kinesis data stream configured for segment membership events. All active segment subscriptions delivering events to this stream are eventually stopped.
    /// </remarks>
    public Task<DisassociateStreamForSegmentsResponse> DisassociateStreamForSegments(DisassociateStreamForSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segment-streams"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DisassociateStreamForSegmentsResponse>(),
            DisassociateStreamForSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Stream For Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DisassociateStreamForSegmentsResponse"/> of <see cref="DisassociateStreamForSegmentsError"/> instance.</returns>
    /// <remarks>
    /// Disassociates the Amazon Kinesis data stream configured for segment membership events. All active segment subscriptions delivering events to this stream are eventually stopped.
    /// </remarks>
    public Task<ApiResult<DisassociateStreamForSegmentsResponse, DisassociateStreamForSegmentsError>> DisassociateStreamForSegmentsAsResult(DisassociateStreamForSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/segment-streams"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DisassociateStreamForSegmentsResponse>(),
            DisassociateStreamForSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Stream For Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetStreamForSegmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStreamForSegmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about the segment membership event stream configured for a specific domain, including the stream state and associated segments.
    /// </remarks>
    public Task<GetStreamForSegmentsResponse> GetStreamForSegments(GetStreamForSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segment-streams"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStreamForSegmentsResponse>(),
            GetStreamForSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Stream For Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetStreamForSegmentsResponse"/> of <see cref="GetStreamForSegmentsError"/> instance.</returns>
    /// <remarks>
    /// Returns information about the segment membership event stream configured for a specific domain, including the stream state and associated segments.
    /// </remarks>
    public Task<ApiResult<GetStreamForSegmentsResponse, GetStreamForSegmentsError>> GetStreamForSegmentsAsResult(GetStreamForSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/segment-streams"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStreamForSegmentsResponse>(),
            GetStreamForSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
