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
using AmazonConnect.Requests.StorageConfig;

namespace AmazonConnect.Api;

public sealed class StorageConfig
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal StorageConfig(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Instance Storage Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateInstanceStorageConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateInstanceStorageConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Associates a storage resource type for the first time. You can only associate one type of storage configuration in a single call. This means, for example, that you can't define an instance with multiple S3 buckets for storing chat transcripts. This API does not create a resource that doesn't exist. It only associates it to the instance. Ensure that the resource being specified in the storage configuration, like an S3 bucket, exists when being used for association.
    /// </remarks>
    public Task<AssociateInstanceStorageConfigResponse> AssociateInstanceStorageConfig(AssociateInstanceStorageConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/storage-config"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateInstanceStorageConfigResponse>(),
            AssociateInstanceStorageConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Instance Storage Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociateInstanceStorageConfigResponse"/> of <see cref="AssociateInstanceStorageConfigError"/> instance.</returns>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Associates a storage resource type for the first time. You can only associate one type of storage configuration in a single call. This means, for example, that you can't define an instance with multiple S3 buckets for storing chat transcripts. This API does not create a resource that doesn't exist. It only associates it to the instance. Ensure that the resource being specified in the storage configuration, like an S3 bucket, exists when being used for association.
    /// </remarks>
    public Task<ApiResult<AssociateInstanceStorageConfigResponse, AssociateInstanceStorageConfigError>> AssociateInstanceStorageConfigAsResult(AssociateInstanceStorageConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/storage-config"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateInstanceStorageConfigResponse>(),
            AssociateInstanceStorageConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Instance Storage Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeInstanceStorageConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeInstanceStorageConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Retrieves the current storage configurations for the specified resource type, association ID, and instance ID.
    /// </remarks>
    public Task<DescribeInstanceStorageConfigResponse> DescribeInstanceStorageConfig(DescribeInstanceStorageConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/storage-config/{AssociationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AssociationId", request.AssociationId),
            ],
            [new Param("resourceType", request.ResourceType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeInstanceStorageConfigResponse>(),
            DescribeInstanceStorageConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Instance Storage Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeInstanceStorageConfigResponse"/> of <see cref="DescribeInstanceStorageConfigError"/> instance.</returns>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Retrieves the current storage configurations for the specified resource type, association ID, and instance ID.
    /// </remarks>
    public Task<ApiResult<DescribeInstanceStorageConfigResponse, DescribeInstanceStorageConfigError>> DescribeInstanceStorageConfigAsResult(DescribeInstanceStorageConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/storage-config/{AssociationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AssociationId", request.AssociationId),
            ],
            [new Param("resourceType", request.ResourceType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeInstanceStorageConfigResponse>(),
            DescribeInstanceStorageConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Instance Storage Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateInstanceStorageConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Removes the storage type configurations for the specified resource type and association ID.
    /// </remarks>
    public Task<string> DisassociateInstanceStorageConfig(DisassociateInstanceStorageConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/storage-config/{AssociationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AssociationId", request.AssociationId),
            ],
            [new Param("resourceType", request.ResourceType), new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DisassociateInstanceStorageConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Instance Storage Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DisassociateInstanceStorageConfigError"/> instance.</returns>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Removes the storage type configurations for the specified resource type and association ID.
    /// </remarks>
    public Task<ApiResult<string, DisassociateInstanceStorageConfigError>> DisassociateInstanceStorageConfigAsResult(DisassociateInstanceStorageConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/storage-config/{AssociationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AssociationId", request.AssociationId),
            ],
            [new Param("resourceType", request.ResourceType), new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DisassociateInstanceStorageConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Storage Configs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListInstanceStorageConfigsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInstanceStorageConfigs2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Returns a paginated list of storage configs for the identified instance and resource type.
    /// </remarks>
    public Task<ListInstanceStorageConfigsResponse> ListInstanceStorageConfigs2(ListInstanceStorageConfigs2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/storage-configs"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("resourceType", request.ResourceType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListInstanceStorageConfigsResponse>(),
            ListInstanceStorageConfigs2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Storage Configs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListInstanceStorageConfigsResponse"/> of <see cref="ListInstanceStorageConfigs2Error"/> instance.</returns>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Returns a paginated list of storage configs for the identified instance and resource type.
    /// </remarks>
    public Task<ApiResult<ListInstanceStorageConfigsResponse, ListInstanceStorageConfigs2Error>> ListInstanceStorageConfigs2AsResult(ListInstanceStorageConfigs2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/storage-configs"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("resourceType", request.ResourceType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListInstanceStorageConfigsResponse>(),
            ListInstanceStorageConfigs2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Storage Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateInstanceStorageConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Updates an existing configuration for a resource type. This API is idempotent.
    /// </remarks>
    public Task<string> UpdateInstanceStorageConfig(UpdateInstanceStorageConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/storage-config/{AssociationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AssociationId", request.AssociationId),
            ],
            [new Param("resourceType", request.ResourceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateInstanceStorageConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Storage Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateInstanceStorageConfigError"/> instance.</returns>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Updates an existing configuration for a resource type. This API is idempotent.
    /// </remarks>
    public Task<ApiResult<string, UpdateInstanceStorageConfigError>> UpdateInstanceStorageConfigAsResult(UpdateInstanceStorageConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/storage-config/{AssociationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AssociationId", request.AssociationId),
            ],
            [new Param("resourceType", request.ResourceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateInstanceStorageConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
