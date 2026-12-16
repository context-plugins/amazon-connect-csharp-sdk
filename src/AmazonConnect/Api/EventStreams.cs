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
using AmazonConnect.Requests.EventStreams;

namespace AmazonConnect.Api;

public sealed class EventStreams
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EventStreams(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Event Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateEventStreamResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateEventStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an event stream, which is a subscription to real-time events, such as when profiles are created and updated through Connect Customer Customer Profiles. Each event stream can be associated with only one Kinesis Data Stream destination in the same region and Amazon Web Services account as the customer profiles domain
    /// </remarks>
    public Task<CreateEventStreamResponse> CreateEventStream(CreateEventStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/event-streams/{EventStreamName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventStreamName", request.EventStreamName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEventStreamResponse>(),
            CreateEventStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Event Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateEventStreamResponse"/> of <see cref="CreateEventStreamError"/> instance.</returns>
    /// <remarks>
    /// Creates an event stream, which is a subscription to real-time events, such as when profiles are created and updated through Connect Customer Customer Profiles. Each event stream can be associated with only one Kinesis Data Stream destination in the same region and Amazon Web Services account as the customer profiles domain
    /// </remarks>
    public Task<ApiResult<CreateEventStreamResponse, CreateEventStreamError>> CreateEventStreamAsResult(CreateEventStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/event-streams/{EventStreamName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventStreamName", request.EventStreamName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEventStreamResponse>(),
            CreateEventStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Event Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEventStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disables and deletes the specified event stream.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteEventStream(DeleteEventStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/event-streams/{EventStreamName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventStreamName", request.EventStreamName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteEventStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Event Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteEventStreamError"/> instance.</returns>
    /// <remarks>
    /// Disables and deletes the specified event stream.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteEventStreamError>> DeleteEventStreamAsResult(DeleteEventStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/event-streams/{EventStreamName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventStreamName", request.EventStreamName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteEventStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Event Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEventStreamResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEventStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about the specified event stream in a specific domain.
    /// </remarks>
    public Task<GetEventStreamResponse> GetEventStream(GetEventStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/event-streams/{EventStreamName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventStreamName", request.EventStreamName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEventStreamResponse>(),
            GetEventStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Event Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetEventStreamResponse"/> of <see cref="GetEventStreamError"/> instance.</returns>
    /// <remarks>
    /// Returns information about the specified event stream in a specific domain.
    /// </remarks>
    public Task<ApiResult<GetEventStreamResponse, GetEventStreamError>> GetEventStreamAsResult(GetEventStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/event-streams/{EventStreamName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventStreamName", request.EventStreamName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEventStreamResponse>(),
            GetEventStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Event Streams
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEventStreamsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEventStreamsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the event streams in a specific domain.
    /// </remarks>
    public Task<ListEventStreamsResponse> ListEventStreams(ListEventStreamsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/event-streams"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEventStreamsResponse>(),
            ListEventStreamsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Event Streams
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListEventStreamsResponse"/> of <see cref="ListEventStreamsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all the event streams in a specific domain.
    /// </remarks>
    public Task<ApiResult<ListEventStreamsResponse, ListEventStreamsError>> ListEventStreamsAsResult(ListEventStreamsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/event-streams"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEventStreamsResponse>(),
            ListEventStreamsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
