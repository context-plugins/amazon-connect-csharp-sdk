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
using AmazonConnect.Requests.EventTriggers;

namespace AmazonConnect.Api;

public sealed class EventTriggers
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EventTriggers(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Event Trigger
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateEventTriggerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateEventTriggerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an event trigger, which specifies the rules when to perform action based on customer's ingested data. Each event stream can be associated with only one integration in the same region and AWS account as the event stream.
    /// </remarks>
    public Task<CreateEventTriggerResponse> CreateEventTrigger(CreateEventTriggerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/event-triggers/{EventTriggerName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventTriggerName", request.EventTriggerName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEventTriggerResponse>(),
            CreateEventTriggerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Event Trigger
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateEventTriggerResponse"/> of <see cref="CreateEventTriggerError"/> instance.</returns>
    /// <remarks>
    /// Creates an event trigger, which specifies the rules when to perform action based on customer's ingested data. Each event stream can be associated with only one integration in the same region and AWS account as the event stream.
    /// </remarks>
    public Task<ApiResult<CreateEventTriggerResponse, CreateEventTriggerError>> CreateEventTriggerAsResult(CreateEventTriggerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/event-triggers/{EventTriggerName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventTriggerName", request.EventTriggerName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEventTriggerResponse>(),
            CreateEventTriggerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Event Trigger
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteEventTriggerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEventTriggerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disable and deletes the Event Trigger. You cannot delete an Event Trigger with an active Integration associated.
    /// </remarks>
    public Task<DeleteEventTriggerResponse> DeleteEventTrigger(DeleteEventTriggerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/event-triggers/{EventTriggerName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventTriggerName", request.EventTriggerName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteEventTriggerResponse>(),
            DeleteEventTriggerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Event Trigger
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteEventTriggerResponse"/> of <see cref="DeleteEventTriggerError"/> instance.</returns>
    /// <remarks>
    /// Disable and deletes the Event Trigger. You cannot delete an Event Trigger with an active Integration associated.
    /// </remarks>
    public Task<ApiResult<DeleteEventTriggerResponse, DeleteEventTriggerError>> DeleteEventTriggerAsResult(DeleteEventTriggerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/event-triggers/{EventTriggerName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventTriggerName", request.EventTriggerName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteEventTriggerResponse>(),
            DeleteEventTriggerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Event Trigger
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEventTriggerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEventTriggerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a specific Event Trigger from the domain.
    /// </remarks>
    public Task<GetEventTriggerResponse> GetEventTrigger(GetEventTriggerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/event-triggers/{EventTriggerName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventTriggerName", request.EventTriggerName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEventTriggerResponse>(),
            GetEventTriggerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Event Trigger
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetEventTriggerResponse"/> of <see cref="GetEventTriggerError"/> instance.</returns>
    /// <remarks>
    /// Get a specific Event Trigger from the domain.
    /// </remarks>
    public Task<ApiResult<GetEventTriggerResponse, GetEventTriggerError>> GetEventTriggerAsResult(GetEventTriggerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/event-triggers/{EventTriggerName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventTriggerName", request.EventTriggerName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEventTriggerResponse>(),
            GetEventTriggerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Event Triggers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEventTriggersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEventTriggersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all Event Triggers under a domain.
    /// </remarks>
    public Task<ListEventTriggersResponse> ListEventTriggers(ListEventTriggersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/event-triggers"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEventTriggersResponse>(),
            ListEventTriggersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Event Triggers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListEventTriggersResponse"/> of <see cref="ListEventTriggersError"/> instance.</returns>
    /// <remarks>
    /// List all Event Triggers under a domain.
    /// </remarks>
    public Task<ApiResult<ListEventTriggersResponse, ListEventTriggersError>> ListEventTriggersAsResult(ListEventTriggersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/event-triggers"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEventTriggersResponse>(),
            ListEventTriggersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Event Trigger
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateEventTriggerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEventTriggerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update the properties of an Event Trigger.
    /// </remarks>
    public Task<UpdateEventTriggerResponse> UpdateEventTrigger(UpdateEventTriggerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/event-triggers/{EventTriggerName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventTriggerName", request.EventTriggerName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEventTriggerResponse>(),
            UpdateEventTriggerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Event Trigger
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateEventTriggerResponse"/> of <see cref="UpdateEventTriggerError"/> instance.</returns>
    /// <remarks>
    /// Update the properties of an Event Trigger.
    /// </remarks>
    public Task<ApiResult<UpdateEventTriggerResponse, UpdateEventTriggerError>> UpdateEventTriggerAsResult(UpdateEventTriggerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/event-triggers/{EventTriggerName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("EventTriggerName", request.EventTriggerName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEventTriggerResponse>(),
            UpdateEventTriggerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
