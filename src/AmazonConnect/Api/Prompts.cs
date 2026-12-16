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
using AmazonConnect.Requests.Prompts;

namespace AmazonConnect.Api;

public sealed class Prompts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Prompts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Prompt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePromptResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePromptError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a prompt. For more information about prompts, such as supported file types and maximum length, see Create prompts in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<CreatePromptResponse> CreatePrompt(CreatePromptRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/prompts/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePromptResponse>(),
            CreatePromptError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Prompt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatePromptResponse"/> of <see cref="CreatePromptError"/> instance.</returns>
    /// <remarks>
    /// Creates a prompt. For more information about prompts, such as supported file types and maximum length, see Create prompts in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ApiResult<CreatePromptResponse, CreatePromptError>> CreatePromptAsResult(CreatePromptRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/prompts/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePromptResponse>(),
            CreatePromptError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Prompt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePromptError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a prompt.
    /// </remarks>
    public Task<string> DeletePrompt(DeletePromptRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/prompts/{InstanceId}/{PromptId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("PromptId", request.PromptId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeletePromptError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Prompt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeletePromptError"/> instance.</returns>
    /// <remarks>
    /// Deletes a prompt.
    /// </remarks>
    public Task<ApiResult<string, DeletePromptError>> DeletePromptAsResult(DeletePromptRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/prompts/{InstanceId}/{PromptId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("PromptId", request.PromptId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeletePromptError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Prompt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribePromptResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribePromptError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the prompt.
    /// </remarks>
    public Task<DescribePromptResponse> DescribePrompt(DescribePromptRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/prompts/{InstanceId}/{PromptId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("PromptId", request.PromptId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribePromptResponse>(),
            DescribePromptError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Prompt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribePromptResponse"/> of <see cref="DescribePromptError"/> instance.</returns>
    /// <remarks>
    /// Describes the prompt.
    /// </remarks>
    public Task<ApiResult<DescribePromptResponse, DescribePromptError>> DescribePromptAsResult(DescribePromptRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/prompts/{InstanceId}/{PromptId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("PromptId", request.PromptId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribePromptResponse>(),
            DescribePromptError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Prompt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdatePromptResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePromptError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a prompt.
    /// </remarks>
    public Task<UpdatePromptResponse> UpdatePrompt(UpdatePromptRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/prompts/{InstanceId}/{PromptId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("PromptId", request.PromptId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePromptResponse>(),
            UpdatePromptError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Prompt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdatePromptResponse"/> of <see cref="UpdatePromptError"/> instance.</returns>
    /// <remarks>
    /// Updates a prompt.
    /// </remarks>
    public Task<ApiResult<UpdatePromptResponse, UpdatePromptError>> UpdatePromptAsResult(UpdatePromptRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/prompts/{InstanceId}/{PromptId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("PromptId", request.PromptId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePromptResponse>(),
            UpdatePromptError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
