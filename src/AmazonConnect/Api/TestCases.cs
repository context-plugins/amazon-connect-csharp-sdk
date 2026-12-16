using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonConnect.Core;
using AmazonConnect.Core.Exceptions;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Core.Request;
using AmazonConnect.Core.Response;
using AmazonConnect.Errors;
using AmazonConnect.Models;
using AmazonConnect.Requests.TestCases;

namespace AmazonConnect.Api;

public sealed class TestCases
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TestCases(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Test Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateTestCaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateTestCaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a test case with its content and metadata for the specified Amazon Connect instance.
    /// </remarks>
    public Task<CreateTestCaseResponse> CreateTestCase(CreateTestCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/test-cases/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [
                new HeaderParam("x-amz-resource-id", request.XAmzResourceId),
                new HeaderParam("x-amz-last-modified-time", request.XAmzLastModifiedTime?.ToIso8601()),
                new HeaderParam("x-amz-last-modified-region", request.XAmzLastModifiedRegion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateTestCaseResponse>(),
            CreateTestCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Test Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateTestCaseResponse"/> of <see cref="CreateTestCaseError"/> instance.</returns>
    /// <remarks>
    /// Creates a test case with its content and metadata for the specified Amazon Connect instance.
    /// </remarks>
    public Task<ApiResult<CreateTestCaseResponse, CreateTestCaseError>> CreateTestCaseAsResult(CreateTestCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/test-cases/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [
                new HeaderParam("x-amz-resource-id", request.XAmzResourceId),
                new HeaderParam("x-amz-last-modified-time", request.XAmzLastModifiedTime?.ToIso8601()),
                new HeaderParam("x-amz-last-modified-region", request.XAmzLastModifiedRegion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateTestCaseResponse>(),
            CreateTestCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Test Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteTestCaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the test case that has already been created for the specified Amazon Connect instance.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteTestCase(DeleteTestCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/test-cases/{InstanceId}/{TestCaseId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("TestCaseId", request.TestCaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteTestCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Test Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteTestCaseError"/> instance.</returns>
    /// <remarks>
    /// Deletes the test case that has already been created for the specified Amazon Connect instance.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteTestCaseError>> DeleteTestCaseAsResult(DeleteTestCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/test-cases/{InstanceId}/{TestCaseId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("TestCaseId", request.TestCaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteTestCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Test Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeTestCaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeTestCaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the specified test case and allows you to get the content and metadata of the test case for the specified Amazon Connect instance.
    /// </remarks>
    public Task<DescribeTestCaseResponse> DescribeTestCase(DescribeTestCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/test-cases/{InstanceId}/{TestCaseId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("TestCaseId", request.TestCaseId)],
            [new Param("status", request.Status)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeTestCaseResponse>(),
            DescribeTestCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Test Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeTestCaseResponse"/> of <see cref="DescribeTestCaseError"/> instance.</returns>
    /// <remarks>
    /// Describes the specified test case and allows you to get the content and metadata of the test case for the specified Amazon Connect instance.
    /// </remarks>
    public Task<ApiResult<DescribeTestCaseResponse, DescribeTestCaseError>> DescribeTestCaseAsResult(DescribeTestCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/test-cases/{InstanceId}/{TestCaseId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("TestCaseId", request.TestCaseId)],
            [new Param("status", request.Status)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeTestCaseResponse>(),
            DescribeTestCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Test Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateTestCaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates any of the metadata for a test case, such as the name, description, and status or content of an existing test case. This API doesn't allow customers to update the tags of the test case resource for the specified Amazon Connect instance.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateTestCase(UpdateTestCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/test-cases/{InstanceId}/{TestCaseId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("TestCaseId", request.TestCaseId)],
            [],
            [
                new HeaderParam("x-amz-last-modified-time", request.XAmzLastModifiedTime?.ToIso8601()),
                new HeaderParam("x-amz-last-modified-region", request.XAmzLastModifiedRegion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateTestCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Test Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateTestCaseError"/> instance.</returns>
    /// <remarks>
    /// Updates any of the metadata for a test case, such as the name, description, and status or content of an existing test case. This API doesn't allow customers to update the tags of the test case resource for the specified Amazon Connect instance.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateTestCaseError>> UpdateTestCaseAsResult(UpdateTestCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/test-cases/{InstanceId}/{TestCaseId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("TestCaseId", request.TestCaseId)],
            [],
            [
                new HeaderParam("x-amz-last-modified-time", request.XAmzLastModifiedTime?.ToIso8601()),
                new HeaderParam("x-amz-last-modified-region", request.XAmzLastModifiedRegion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateTestCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
