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
using AmazonConnect.Requests.HoursOfOperations;

namespace AmazonConnect.Api;

public sealed class HoursOfOperations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal HoursOfOperations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Hours Of Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateHoursOfOperationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateHoursOfOperationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates hours of operation.
    /// </remarks>
    public Task<CreateHoursOfOperationResponse> CreateHoursOfOperation(CreateHoursOfOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/hours-of-operations/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateHoursOfOperationResponse>(),
            CreateHoursOfOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Hours Of Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateHoursOfOperationResponse"/> of <see cref="CreateHoursOfOperationError"/> instance.</returns>
    /// <remarks>
    /// Creates hours of operation.
    /// </remarks>
    public Task<ApiResult<CreateHoursOfOperationResponse, CreateHoursOfOperationError>> CreateHoursOfOperationAsResult(CreateHoursOfOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/hours-of-operations/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateHoursOfOperationResponse>(),
            CreateHoursOfOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Hours Of Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteHoursOfOperationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an hours of operation.
    /// </remarks>
    public Task<string> DeleteHoursOfOperation(DeleteHoursOfOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/hours-of-operations/{InstanceId}/{HoursOfOperationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteHoursOfOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Hours Of Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteHoursOfOperationError"/> instance.</returns>
    /// <remarks>
    /// Deletes an hours of operation.
    /// </remarks>
    public Task<ApiResult<string, DeleteHoursOfOperationError>> DeleteHoursOfOperationAsResult(DeleteHoursOfOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/hours-of-operations/{InstanceId}/{HoursOfOperationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteHoursOfOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Hours Of Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeHoursOfOperationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeHoursOfOperationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the hours of operation.
    /// </remarks>
    public Task<DescribeHoursOfOperationResponse> DescribeHoursOfOperation(DescribeHoursOfOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/hours-of-operations/{InstanceId}/{HoursOfOperationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeHoursOfOperationResponse>(),
            DescribeHoursOfOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Hours Of Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeHoursOfOperationResponse"/> of <see cref="DescribeHoursOfOperationError"/> instance.</returns>
    /// <remarks>
    /// Describes the hours of operation.
    /// </remarks>
    public Task<ApiResult<DescribeHoursOfOperationResponse, DescribeHoursOfOperationError>> DescribeHoursOfOperationAsResult(DescribeHoursOfOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/hours-of-operations/{InstanceId}/{HoursOfOperationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeHoursOfOperationResponse>(),
            DescribeHoursOfOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Hours Of Operations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListHoursOfOperationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListHoursOfOperationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides information about the hours of operation for the specified Connect Customer instance. For more information about hours of operation, see Set the Hours of Operation for a Queue in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ListHoursOfOperationsResponse> ListHoursOfOperations(ListHoursOfOperationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/hours-of-operations-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListHoursOfOperationsResponse>(),
            ListHoursOfOperationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Hours Of Operations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListHoursOfOperationsResponse"/> of <see cref="ListHoursOfOperationsError"/> instance.</returns>
    /// <remarks>
    /// Provides information about the hours of operation for the specified Connect Customer instance. For more information about hours of operation, see Set the Hours of Operation for a Queue in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ApiResult<ListHoursOfOperationsResponse, ListHoursOfOperationsError>> ListHoursOfOperationsAsResult(ListHoursOfOperationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/hours-of-operations-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListHoursOfOperationsResponse>(),
            ListHoursOfOperationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Hours Of Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateHoursOfOperationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the hours of operation.
    /// </remarks>
    public Task<string> UpdateHoursOfOperation(UpdateHoursOfOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/hours-of-operations/{InstanceId}/{HoursOfOperationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateHoursOfOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Hours Of Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateHoursOfOperationError"/> instance.</returns>
    /// <remarks>
    /// Updates the hours of operation.
    /// </remarks>
    public Task<ApiResult<string, UpdateHoursOfOperationError>> UpdateHoursOfOperationAsResult(UpdateHoursOfOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/hours-of-operations/{InstanceId}/{HoursOfOperationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateHoursOfOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Queue Hours Of Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateQueueHoursOfOperationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the hours of operation for the specified queue.
    /// </remarks>
    public Task<string> UpdateQueueHoursOfOperation(UpdateQueueHoursOfOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}/{QueueId}/hours-of-operation"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateQueueHoursOfOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Queue Hours Of Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateQueueHoursOfOperationError"/> instance.</returns>
    /// <remarks>
    /// Updates the hours of operation for the specified queue.
    /// </remarks>
    public Task<ApiResult<string, UpdateQueueHoursOfOperationError>> UpdateQueueHoursOfOperationAsResult(UpdateQueueHoursOfOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/queues/{InstanceId}/{QueueId}/hours-of-operation"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateQueueHoursOfOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
