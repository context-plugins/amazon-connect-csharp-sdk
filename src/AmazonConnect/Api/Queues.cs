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
using AmazonConnect.Requests.Queues;

namespace AmazonConnect.Api;

public sealed class Queues
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Queues(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateQueueResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateQueueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new queue for the specified Connect Customer instance. If the phone number is claimed to a traffic distribution group that was created in the same Region as the Connect Customer instance where you are calling this API, then you can use a full phone number ARN or a UUID for OutboundCallerIdNumberId. However, if the phone number is claimed to a traffic distribution group that is in one Region, and you are calling this API from an instance in another Amazon Web Services Region that is associated with the traffic distribution group, you must provide a full phone number ARN. If a UUID is provided in this scenario, you will receive a ResourceNotFoundException. Only use the phone number ARN format that doesn't contain instance in the path, for example, arn:aws:connect:us-east-1:1234567890:phone-number/uuid. This is the same ARN format that is returned when you call the ListPhoneNumbersV2 API. If you plan to use IAM policies to allow/deny access to this API for phone number resources claimed to a traffic distribution group, see Allow or Deny queue API actions for phone numbers in a replica Region.
    /// </remarks>
    public Task<CreateQueueResponse> CreateQueue(CreateQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateQueueResponse>(),
            CreateQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateQueueResponse"/> of <see cref="CreateQueueError"/> instance.</returns>
    /// <remarks>
    /// Creates a new queue for the specified Connect Customer instance. If the phone number is claimed to a traffic distribution group that was created in the same Region as the Connect Customer instance where you are calling this API, then you can use a full phone number ARN or a UUID for OutboundCallerIdNumberId. However, if the phone number is claimed to a traffic distribution group that is in one Region, and you are calling this API from an instance in another Amazon Web Services Region that is associated with the traffic distribution group, you must provide a full phone number ARN. If a UUID is provided in this scenario, you will receive a ResourceNotFoundException. Only use the phone number ARN format that doesn't contain instance in the path, for example, arn:aws:connect:us-east-1:1234567890:phone-number/uuid. This is the same ARN format that is returned when you call the ListPhoneNumbersV2 API. If you plan to use IAM policies to allow/deny access to this API for phone number resources claimed to a traffic distribution group, see Allow or Deny queue API actions for phone numbers in a replica Region.
    /// </remarks>
    public Task<ApiResult<CreateQueueResponse, CreateQueueError>> CreateQueueAsResult(CreateQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/queues/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateQueueResponse>(),
            CreateQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteQueueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a queue.
    /// </remarks>
    public Task<string> DeleteQueue(DeleteQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}/{QueueId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteQueueError"/> instance.</returns>
    /// <remarks>
    /// Deletes a queue.
    /// </remarks>
    public Task<ApiResult<string, DeleteQueueError>> DeleteQueueAsResult(DeleteQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/queues/{InstanceId}/{QueueId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeQueueResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeQueueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the specified queue.
    /// </remarks>
    public Task<DescribeQueueResponse> DescribeQueue(DescribeQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}/{QueueId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeQueueResponse>(),
            DescribeQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeQueueResponse"/> of <see cref="DescribeQueueError"/> instance.</returns>
    /// <remarks>
    /// Describes the specified queue.
    /// </remarks>
    public Task<ApiResult<DescribeQueueResponse, DescribeQueueError>> DescribeQueueAsResult(DescribeQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/queues/{InstanceId}/{QueueId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeQueueResponse>(),
            DescribeQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListQueuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListQueues2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides information about the queues for the specified Connect Customer instance. If you do not specify a QueueTypes parameter, both standard and agent queues are returned. This might cause an unexpected truncation of results if you have more than 1000 agents and you limit the number of results of the API call in code. For more information about queues, see Queues: Standard and Agent in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ListQueuesResponse> ListQueues2(ListQueues2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("queueTypes", request.QueueTypes),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueuesResponse>(),
            ListQueues2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListQueuesResponse"/> of <see cref="ListQueues2Error"/> instance.</returns>
    /// <remarks>
    /// Provides information about the queues for the specified Connect Customer instance. If you do not specify a QueueTypes parameter, both standard and agent queues are returned. This might cause an unexpected truncation of results if you have more than 1000 agents and you limit the number of results of the API call in code. For more information about queues, see Queues: Standard and Agent in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ApiResult<ListQueuesResponse, ListQueues2Error>> ListQueues2AsResult(ListQueues2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/queues-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("queueTypes", request.QueueTypes),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueuesResponse>(),
            ListQueues2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Routing Profile Queues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRoutingProfileQueuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRoutingProfileQueuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the queues associated with a routing profile.
    /// </remarks>
    public Task<ListRoutingProfileQueuesResponse> ListRoutingProfileQueues(ListRoutingProfileQueuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}/queues"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRoutingProfileQueuesResponse>(),
            ListRoutingProfileQueuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Routing Profile Queues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRoutingProfileQueuesResponse"/> of <see cref="ListRoutingProfileQueuesError"/> instance.</returns>
    /// <remarks>
    /// Lists the queues associated with a routing profile.
    /// </remarks>
    public Task<ApiResult<ListRoutingProfileQueuesResponse, ListRoutingProfileQueuesError>> ListRoutingProfileQueuesAsResult(ListRoutingProfileQueuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}/queues"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRoutingProfileQueuesResponse>(),
            ListRoutingProfileQueuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Routing Profile Queues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRoutingProfileQueuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the properties associated with a set of queues for a routing profile.
    /// </remarks>
    public Task<string> UpdateRoutingProfileQueues(UpdateRoutingProfileQueuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}/queues"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateRoutingProfileQueuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Routing Profile Queues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateRoutingProfileQueuesError"/> instance.</returns>
    /// <remarks>
    /// Updates the properties associated with a set of queues for a routing profile.
    /// </remarks>
    public Task<ApiResult<string, UpdateRoutingProfileQueuesError>> UpdateRoutingProfileQueuesAsResult(UpdateRoutingProfileQueuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}/queues"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateRoutingProfileQueuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
