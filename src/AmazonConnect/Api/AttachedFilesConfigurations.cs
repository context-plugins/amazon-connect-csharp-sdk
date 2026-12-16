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
using AmazonConnect.Requests.AttachedFilesConfigurations;

namespace AmazonConnect.Api;

public sealed class AttachedFilesConfigurations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AttachedFilesConfigurations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Attached Files Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAttachedFilesConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAttachedFilesConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the attached files configuration for the specified Connect Customer instance and attachment scope. If a custom configuration exists for the specified attachment scope, the custom configuration is returned. If no custom configuration exists, the default configuration values for that attachment scope are returned.
    /// </remarks>
    public Task<DescribeAttachedFilesConfigurationResponse> DescribeAttachedFilesConfiguration(DescribeAttachedFilesConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attached-files-configurations/{InstanceId}/{AttachmentScope}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AttachmentScope", request.AttachmentScope),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAttachedFilesConfigurationResponse>(),
            DescribeAttachedFilesConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Attached Files Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeAttachedFilesConfigurationResponse"/> of <see cref="DescribeAttachedFilesConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Describes the attached files configuration for the specified Connect Customer instance and attachment scope. If a custom configuration exists for the specified attachment scope, the custom configuration is returned. If no custom configuration exists, the default configuration values for that attachment scope are returned.
    /// </remarks>
    public Task<ApiResult<DescribeAttachedFilesConfigurationResponse, DescribeAttachedFilesConfigurationError>> DescribeAttachedFilesConfigurationAsResult(DescribeAttachedFilesConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attached-files-configurations/{InstanceId}/{AttachmentScope}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AttachmentScope", request.AttachmentScope),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAttachedFilesConfigurationResponse>(),
            DescribeAttachedFilesConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Attached Files Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAttachedFilesConfigurationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAttachedFilesConfigurationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides summary information about the attached files configurations for the specified Connect Customer instance. This API returns effective configurations (custom overrides or defaults) for each attachment scope. If no custom configuration exists for a scope, the default configuration values are returned.
    /// </remarks>
    public Task<ListAttachedFilesConfigurationsResponse> ListAttachedFilesConfigurations(ListAttachedFilesConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attached-files-configurations/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAttachedFilesConfigurationsResponse>(),
            ListAttachedFilesConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Attached Files Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAttachedFilesConfigurationsResponse"/> of <see cref="ListAttachedFilesConfigurationsError"/> instance.</returns>
    /// <remarks>
    /// Provides summary information about the attached files configurations for the specified Connect Customer instance. This API returns effective configurations (custom overrides or defaults) for each attachment scope. If no custom configuration exists for a scope, the default configuration values are returned.
    /// </remarks>
    public Task<ApiResult<ListAttachedFilesConfigurationsResponse, ListAttachedFilesConfigurationsError>> ListAttachedFilesConfigurationsAsResult(ListAttachedFilesConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attached-files-configurations/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAttachedFilesConfigurationsResponse>(),
            ListAttachedFilesConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Attached Files Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAttachedFilesConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAttachedFilesConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the attached files configuration for the specified Connect Customer instance and attachment scope. If no instance-specific configuration exists, this operation creates one. Partial updates are supported—only specified fields are updated, while unspecified fields retain their current values.
    /// </remarks>
    public Task<UpdateAttachedFilesConfigurationResponse> UpdateAttachedFilesConfiguration(UpdateAttachedFilesConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attached-files-configurations/{InstanceId}/{AttachmentScope}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AttachmentScope", request.AttachmentScope),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAttachedFilesConfigurationResponse>(),
            UpdateAttachedFilesConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Attached Files Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAttachedFilesConfigurationResponse"/> of <see cref="UpdateAttachedFilesConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Updates the attached files configuration for the specified Connect Customer instance and attachment scope. If no instance-specific configuration exists, this operation creates one. Partial updates are supported—only specified fields are updated, while unspecified fields retain their current values.
    /// </remarks>
    public Task<ApiResult<UpdateAttachedFilesConfigurationResponse, UpdateAttachedFilesConfigurationError>> UpdateAttachedFilesConfigurationAsResult(UpdateAttachedFilesConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attached-files-configurations/{InstanceId}/{AttachmentScope}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AttachmentScope", request.AttachmentScope),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAttachedFilesConfigurationResponse>(),
            UpdateAttachedFilesConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
