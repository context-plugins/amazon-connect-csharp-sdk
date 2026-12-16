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
using AmazonConnect.Requests.Overrides;

namespace AmazonConnect.Api;

public sealed class Overrides
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Overrides(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Hours Of Operation Override
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateHoursOfOperationOverrideResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateHoursOfOperationOverrideError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an hours of operation override in an Connect Customer hours of operation resource.
    /// </remarks>
    public Task<CreateHoursOfOperationOverrideResponse> CreateHoursOfOperationOverride(CreateHoursOfOperationOverrideRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/hours-of-operations/{InstanceId}/{HoursOfOperationId}/overrides"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateHoursOfOperationOverrideResponse>(),
            CreateHoursOfOperationOverrideError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Hours Of Operation Override
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateHoursOfOperationOverrideResponse"/> of <see cref="CreateHoursOfOperationOverrideError"/> instance.</returns>
    /// <remarks>
    /// Creates an hours of operation override in an Connect Customer hours of operation resource.
    /// </remarks>
    public Task<ApiResult<CreateHoursOfOperationOverrideResponse, CreateHoursOfOperationOverrideError>> CreateHoursOfOperationOverrideAsResult(CreateHoursOfOperationOverrideRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/hours-of-operations/{InstanceId}/{HoursOfOperationId}/overrides"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateHoursOfOperationOverrideResponse>(),
            CreateHoursOfOperationOverrideError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Hours Of Operation Override
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteHoursOfOperationOverrideError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an hours of operation override in an Connect Customer hours of operation resource.
    /// </remarks>
    public Task<string> DeleteHoursOfOperationOverride(DeleteHoursOfOperationOverrideRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/hours-of-operations/{InstanceId}/{HoursOfOperationId}/overrides/{HoursOfOperationOverrideId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
                new TemplateParam("HoursOfOperationOverrideId", request.HoursOfOperationOverrideId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteHoursOfOperationOverrideError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Hours Of Operation Override
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteHoursOfOperationOverrideError"/> instance.</returns>
    /// <remarks>
    /// Deletes an hours of operation override in an Connect Customer hours of operation resource.
    /// </remarks>
    public Task<ApiResult<string, DeleteHoursOfOperationOverrideError>> DeleteHoursOfOperationOverrideAsResult(DeleteHoursOfOperationOverrideRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/hours-of-operations/{InstanceId}/{HoursOfOperationId}/overrides/{HoursOfOperationOverrideId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
                new TemplateParam("HoursOfOperationOverrideId", request.HoursOfOperationOverrideId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteHoursOfOperationOverrideError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Hours Of Operation Override
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeHoursOfOperationOverrideResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeHoursOfOperationOverrideError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the hours of operation override.
    /// </remarks>
    public Task<DescribeHoursOfOperationOverrideResponse> DescribeHoursOfOperationOverride(DescribeHoursOfOperationOverrideRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/hours-of-operations/{InstanceId}/{HoursOfOperationId}/overrides/{HoursOfOperationOverrideId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
                new TemplateParam("HoursOfOperationOverrideId", request.HoursOfOperationOverrideId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeHoursOfOperationOverrideResponse>(),
            DescribeHoursOfOperationOverrideError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Hours Of Operation Override
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeHoursOfOperationOverrideResponse"/> of <see cref="DescribeHoursOfOperationOverrideError"/> instance.</returns>
    /// <remarks>
    /// Describes the hours of operation override.
    /// </remarks>
    public Task<ApiResult<DescribeHoursOfOperationOverrideResponse, DescribeHoursOfOperationOverrideError>> DescribeHoursOfOperationOverrideAsResult(DescribeHoursOfOperationOverrideRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/hours-of-operations/{InstanceId}/{HoursOfOperationId}/overrides/{HoursOfOperationOverrideId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
                new TemplateParam("HoursOfOperationOverrideId", request.HoursOfOperationOverrideId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeHoursOfOperationOverrideResponse>(),
            DescribeHoursOfOperationOverrideError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Hours Of Operation Overrides
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListHoursOfOperationOverridesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListHoursOfOperationOverridesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the hours of operation overrides.
    /// </remarks>
    public Task<ListHoursOfOperationOverridesResponse> ListHoursOfOperationOverrides(ListHoursOfOperationOverridesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/hours-of-operations/{InstanceId}/{HoursOfOperationId}/overrides"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListHoursOfOperationOverridesResponse>(),
            ListHoursOfOperationOverridesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Hours Of Operation Overrides
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListHoursOfOperationOverridesResponse"/> of <see cref="ListHoursOfOperationOverridesError"/> instance.</returns>
    /// <remarks>
    /// List the hours of operation overrides.
    /// </remarks>
    public Task<ApiResult<ListHoursOfOperationOverridesResponse, ListHoursOfOperationOverridesError>> ListHoursOfOperationOverridesAsResult(ListHoursOfOperationOverridesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/hours-of-operations/{InstanceId}/{HoursOfOperationId}/overrides"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListHoursOfOperationOverridesResponse>(),
            ListHoursOfOperationOverridesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Hours Of Operation Override
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateHoursOfOperationOverrideError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update the hours of operation override.
    /// </remarks>
    public Task<string> UpdateHoursOfOperationOverride(UpdateHoursOfOperationOverrideRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/hours-of-operations/{InstanceId}/{HoursOfOperationId}/overrides/{HoursOfOperationOverrideId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
                new TemplateParam("HoursOfOperationOverrideId", request.HoursOfOperationOverrideId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateHoursOfOperationOverrideError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Hours Of Operation Override
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateHoursOfOperationOverrideError"/> instance.</returns>
    /// <remarks>
    /// Update the hours of operation override.
    /// </remarks>
    public Task<ApiResult<string, UpdateHoursOfOperationOverrideError>> UpdateHoursOfOperationOverrideAsResult(UpdateHoursOfOperationOverrideRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/hours-of-operations/{InstanceId}/{HoursOfOperationId}/overrides/{HoursOfOperationOverrideId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
                new TemplateParam("HoursOfOperationOverrideId", request.HoursOfOperationOverrideId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateHoursOfOperationOverrideError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
