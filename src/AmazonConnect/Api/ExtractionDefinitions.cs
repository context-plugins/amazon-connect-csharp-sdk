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
using AmazonConnect.Requests.ExtractionDefinitions;

namespace AmazonConnect.Api;

public sealed class ExtractionDefinitions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ExtractionDefinitions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Extraction Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateExtractionDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateExtractionDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an extraction definition in the specified Connect Customer instance. An extraction definition specifies how structured data is extracted from customer interactions using generative AI, including the prompt hint that guides extraction and the behavior when a value cannot be found.
    /// </remarks>
    public Task<CreateExtractionDefinitionResponse> CreateExtractionDefinition(CreateExtractionDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/extraction-definitions/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateExtractionDefinitionResponse>(),
            CreateExtractionDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Extraction Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateExtractionDefinitionResponse"/> of <see cref="CreateExtractionDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Creates an extraction definition in the specified Connect Customer instance. An extraction definition specifies how structured data is extracted from customer interactions using generative AI, including the prompt hint that guides extraction and the behavior when a value cannot be found.
    /// </remarks>
    public Task<ApiResult<CreateExtractionDefinitionResponse, CreateExtractionDefinitionError>> CreateExtractionDefinitionAsResult(CreateExtractionDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/extraction-definitions/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateExtractionDefinitionResponse>(),
            CreateExtractionDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Extraction Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteExtractionDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an extraction definition from the specified Connect Customer instance.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteExtractionDefinition(DeleteExtractionDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/extraction-definitions/{InstanceId}/{ExtractionDefinitionId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ExtractionDefinitionId", request.ExtractionDefinitionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteExtractionDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Extraction Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteExtractionDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Deletes an extraction definition from the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteExtractionDefinitionError>> DeleteExtractionDefinitionAsResult(DeleteExtractionDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/extraction-definitions/{InstanceId}/{ExtractionDefinitionId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ExtractionDefinitionId", request.ExtractionDefinitionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteExtractionDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Extraction Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeExtractionDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeExtractionDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes an extraction definition in the specified Connect Customer instance.
    /// </remarks>
    public Task<DescribeExtractionDefinitionResponse> DescribeExtractionDefinition(DescribeExtractionDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/extraction-definitions/{InstanceId}/{ExtractionDefinitionId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ExtractionDefinitionId", request.ExtractionDefinitionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeExtractionDefinitionResponse>(),
            DescribeExtractionDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Extraction Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeExtractionDefinitionResponse"/> of <see cref="DescribeExtractionDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Describes an extraction definition in the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<DescribeExtractionDefinitionResponse, DescribeExtractionDefinitionError>> DescribeExtractionDefinitionAsResult(DescribeExtractionDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/extraction-definitions/{InstanceId}/{ExtractionDefinitionId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ExtractionDefinitionId", request.ExtractionDefinitionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeExtractionDefinitionResponse>(),
            DescribeExtractionDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Extraction Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListExtractionDefinitionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListExtractionDefinitionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists extraction definitions in the specified Connect Customer instance.
    /// </remarks>
    public Task<ListExtractionDefinitionsResponse> ListExtractionDefinitions(ListExtractionDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/extraction-definitions/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListExtractionDefinitionsResponse>(),
            ListExtractionDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Extraction Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListExtractionDefinitionsResponse"/> of <see cref="ListExtractionDefinitionsError"/> instance.</returns>
    /// <remarks>
    /// Lists extraction definitions in the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<ListExtractionDefinitionsResponse, ListExtractionDefinitionsError>> ListExtractionDefinitionsAsResult(ListExtractionDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/extraction-definitions/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListExtractionDefinitionsResponse>(),
            ListExtractionDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Extraction Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateExtractionDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an extraction definition in the specified Connect Customer instance.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateExtractionDefinition(UpdateExtractionDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/extraction-definitions/{InstanceId}/{ExtractionDefinitionId}"),
            [
                new TemplateParam("ExtractionDefinitionId", request.ExtractionDefinitionId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateExtractionDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Extraction Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateExtractionDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Updates an extraction definition in the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateExtractionDefinitionError>> UpdateExtractionDefinitionAsResult(UpdateExtractionDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/extraction-definitions/{InstanceId}/{ExtractionDefinitionId}"),
            [
                new TemplateParam("ExtractionDefinitionId", request.ExtractionDefinitionId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateExtractionDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
