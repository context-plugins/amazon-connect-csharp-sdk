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
using AmazonConnect.Requests.EmailAddresses;

namespace AmazonConnect.Api;

public sealed class EmailAddresses
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EmailAddresses(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Email Address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateEmailAddressResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateEmailAddressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create new email address in the specified Connect Customer instance. For more information about email addresses, see Create email addresses in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<CreateEmailAddressResponse> CreateEmailAddress(CreateEmailAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/email-addresses/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEmailAddressResponse>(),
            CreateEmailAddressError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Email Address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateEmailAddressResponse"/> of <see cref="CreateEmailAddressError"/> instance.</returns>
    /// <remarks>
    /// Create new email address in the specified Connect Customer instance. For more information about email addresses, see Create email addresses in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ApiResult<CreateEmailAddressResponse, CreateEmailAddressError>> CreateEmailAddressAsResult(CreateEmailAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/email-addresses/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEmailAddressResponse>(),
            CreateEmailAddressError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Email Address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEmailAddressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes email address from the specified Connect Customer instance.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteEmailAddress(DeleteEmailAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/email-addresses/{InstanceId}/{EmailAddressId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EmailAddressId", request.EmailAddressId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteEmailAddressError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Email Address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteEmailAddressError"/> instance.</returns>
    /// <remarks>
    /// Deletes email address from the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteEmailAddressError>> DeleteEmailAddressAsResult(DeleteEmailAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/email-addresses/{InstanceId}/{EmailAddressId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EmailAddressId", request.EmailAddressId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteEmailAddressError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Email Address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeEmailAddressResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeEmailAddressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describe email address form the specified Connect Customer instance.
    /// </remarks>
    public Task<DescribeEmailAddressResponse> DescribeEmailAddress(DescribeEmailAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/email-addresses/{InstanceId}/{EmailAddressId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EmailAddressId", request.EmailAddressId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeEmailAddressResponse>(),
            DescribeEmailAddressError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Email Address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeEmailAddressResponse"/> of <see cref="DescribeEmailAddressError"/> instance.</returns>
    /// <remarks>
    /// Describe email address form the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<DescribeEmailAddressResponse, DescribeEmailAddressError>> DescribeEmailAddressAsResult(DescribeEmailAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/email-addresses/{InstanceId}/{EmailAddressId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EmailAddressId", request.EmailAddressId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeEmailAddressResponse>(),
            DescribeEmailAddressError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queue Email Addresses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListQueueEmailAddressesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListQueueEmailAddressesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all email addresses that are currently associated with a specific queue, providing details about which "From" email addresses agents can select when handling email contacts. This helps administrators manage agent email address options and understand the available choices for different brands and business units. Important things to know The response includes metadata about each email address available for agent selection, including whether it's configured as the default outbound email. Agents can select from these email addresses when replying to inbound contacts or initiating outbound contacts in this queue. The list includes both explicitly associated email addresses and any default outbound email address configured for the queue. Results are paginated to handle queues with many associated email addresses (up to 50 per queue).
    /// </remarks>
    public Task<ListQueueEmailAddressesResponse> ListQueueEmailAddresses(ListQueueEmailAddressesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}/{QueueId}/email-addresses"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueueEmailAddressesResponse>(),
            ListQueueEmailAddressesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queue Email Addresses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListQueueEmailAddressesResponse"/> of <see cref="ListQueueEmailAddressesError"/> instance.</returns>
    /// <remarks>
    /// Lists all email addresses that are currently associated with a specific queue, providing details about which "From" email addresses agents can select when handling email contacts. This helps administrators manage agent email address options and understand the available choices for different brands and business units. Important things to know The response includes metadata about each email address available for agent selection, including whether it's configured as the default outbound email. Agents can select from these email addresses when replying to inbound contacts or initiating outbound contacts in this queue. The list includes both explicitly associated email addresses and any default outbound email address configured for the queue. Results are paginated to handle queues with many associated email addresses (up to 50 per queue).
    /// </remarks>
    public Task<ApiResult<ListQueueEmailAddressesResponse, ListQueueEmailAddressesError>> ListQueueEmailAddressesAsResult(ListQueueEmailAddressesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/queues/{InstanceId}/{QueueId}/email-addresses"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueueEmailAddressesResponse>(),
            ListQueueEmailAddressesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Email Address Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateEmailAddressMetadataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEmailAddressMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an email address metadata. For more information about email addresses, see Create email addresses in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<UpdateEmailAddressMetadataResponse> UpdateEmailAddressMetadata(UpdateEmailAddressMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/email-addresses/{InstanceId}/{EmailAddressId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EmailAddressId", request.EmailAddressId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEmailAddressMetadataResponse>(),
            UpdateEmailAddressMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Email Address Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateEmailAddressMetadataResponse"/> of <see cref="UpdateEmailAddressMetadataError"/> instance.</returns>
    /// <remarks>
    /// Updates an email address metadata. For more information about email addresses, see Create email addresses in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ApiResult<UpdateEmailAddressMetadataResponse, UpdateEmailAddressMetadataError>> UpdateEmailAddressMetadataAsResult(UpdateEmailAddressMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/email-addresses/{InstanceId}/{EmailAddressId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EmailAddressId", request.EmailAddressId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEmailAddressMetadataResponse>(),
            UpdateEmailAddressMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
