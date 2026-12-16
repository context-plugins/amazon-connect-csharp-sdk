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
using AmazonConnect.Requests.ContactEvaluations;

namespace AmazonConnect.Api;

public sealed class ContactEvaluations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ContactEvaluations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Contact Evaluation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteContactEvaluationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a contact evaluation in the specified Connect Customer instance.
    /// </remarks>
    public Task<string> DeleteContactEvaluation(DeleteContactEvaluationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-evaluations/{InstanceId}/{EvaluationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationId", request.EvaluationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteContactEvaluationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Contact Evaluation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteContactEvaluationError"/> instance.</returns>
    /// <remarks>
    /// Deletes a contact evaluation in the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<string, DeleteContactEvaluationError>> DeleteContactEvaluationAsResult(DeleteContactEvaluationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-evaluations/{InstanceId}/{EvaluationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationId", request.EvaluationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteContactEvaluationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Contact Evaluation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeContactEvaluationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeContactEvaluationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a contact evaluation in the specified Connect Customer instance.
    /// </remarks>
    public Task<DescribeContactEvaluationResponse> DescribeContactEvaluation(DescribeContactEvaluationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-evaluations/{InstanceId}/{EvaluationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationId", request.EvaluationId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeContactEvaluationResponse>(),
            DescribeContactEvaluationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Contact Evaluation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeContactEvaluationResponse"/> of <see cref="DescribeContactEvaluationError"/> instance.</returns>
    /// <remarks>
    /// Describes a contact evaluation in the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<DescribeContactEvaluationResponse, DescribeContactEvaluationError>> DescribeContactEvaluationAsResult(DescribeContactEvaluationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-evaluations/{InstanceId}/{EvaluationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationId", request.EvaluationId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeContactEvaluationResponse>(),
            DescribeContactEvaluationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contact Evaluations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListContactEvaluationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListContactEvaluationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists contact evaluations in the specified Connect Customer instance.
    /// </remarks>
    public Task<ListContactEvaluationsResponse> ListContactEvaluations(ListContactEvaluationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-evaluations/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("contactId", request.ContactId), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListContactEvaluationsResponse>(),
            ListContactEvaluationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contact Evaluations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListContactEvaluationsResponse"/> of <see cref="ListContactEvaluationsError"/> instance.</returns>
    /// <remarks>
    /// Lists contact evaluations in the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<ListContactEvaluationsResponse, ListContactEvaluationsError>> ListContactEvaluationsAsResult(ListContactEvaluationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-evaluations/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("contactId", request.ContactId), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListContactEvaluationsResponse>(),
            ListContactEvaluationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Contact Evaluation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartContactEvaluationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartContactEvaluationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts an empty evaluation in the specified Connect Customer instance, using the given evaluation form for the particular contact. The evaluation form version used for the contact evaluation corresponds to the currently activated version. If no version is activated for the evaluation form, the contact evaluation cannot be started.
    /// </remarks>
    public Task<StartContactEvaluationResponse> StartContactEvaluation(StartContactEvaluationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-evaluations/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartContactEvaluationResponse>(),
            StartContactEvaluationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Contact Evaluation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartContactEvaluationResponse"/> of <see cref="StartContactEvaluationError"/> instance.</returns>
    /// <remarks>
    /// Starts an empty evaluation in the specified Connect Customer instance, using the given evaluation form for the particular contact. The evaluation form version used for the contact evaluation corresponds to the currently activated version. If no version is activated for the evaluation form, the contact evaluation cannot be started.
    /// </remarks>
    public Task<ApiResult<StartContactEvaluationResponse, StartContactEvaluationError>> StartContactEvaluationAsResult(StartContactEvaluationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-evaluations/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartContactEvaluationResponse>(),
            StartContactEvaluationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Contact Evaluation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateContactEvaluationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateContactEvaluationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates details about a contact evaluation in the specified Connect Customer instance. A contact evaluation must be in draft state. Answers included in the request are merged with existing answers for the given evaluation. An answer or note can be deleted by passing an empty object ({}) to the question identifier.
    /// </remarks>
    public Task<UpdateContactEvaluationResponse> UpdateContactEvaluation(UpdateContactEvaluationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-evaluations/{InstanceId}/{EvaluationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationId", request.EvaluationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateContactEvaluationResponse>(),
            UpdateContactEvaluationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Contact Evaluation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateContactEvaluationResponse"/> of <see cref="UpdateContactEvaluationError"/> instance.</returns>
    /// <remarks>
    /// Updates details about a contact evaluation in the specified Connect Customer instance. A contact evaluation must be in draft state. Answers included in the request are merged with existing answers for the given evaluation. An answer or note can be deleted by passing an empty object ({}) to the question identifier.
    /// </remarks>
    public Task<ApiResult<UpdateContactEvaluationResponse, UpdateContactEvaluationError>> UpdateContactEvaluationAsResult(UpdateContactEvaluationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-evaluations/{InstanceId}/{EvaluationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationId", request.EvaluationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateContactEvaluationResponse>(),
            UpdateContactEvaluationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
