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
using AmazonConnect.Requests.EvaluationForms;

namespace AmazonConnect.Api;

public sealed class EvaluationForms
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EvaluationForms(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Evaluation Form
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateEvaluationFormResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateEvaluationFormError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an evaluation form in the specified Connect Customer instance. The form can be used to define questions related to agent performance, and create sections to organize such questions. Question and section identifiers cannot be duplicated within the same evaluation form.
    /// </remarks>
    public Task<CreateEvaluationFormResponse> CreateEvaluationForm(CreateEvaluationFormRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluation-forms/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEvaluationFormResponse>(),
            CreateEvaluationFormError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Evaluation Form
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateEvaluationFormResponse"/> of <see cref="CreateEvaluationFormError"/> instance.</returns>
    /// <remarks>
    /// Creates an evaluation form in the specified Connect Customer instance. The form can be used to define questions related to agent performance, and create sections to organize such questions. Question and section identifiers cannot be duplicated within the same evaluation form.
    /// </remarks>
    public Task<ApiResult<CreateEvaluationFormResponse, CreateEvaluationFormError>> CreateEvaluationFormAsResult(CreateEvaluationFormRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/evaluation-forms/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEvaluationFormResponse>(),
            CreateEvaluationFormError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Evaluation Form
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEvaluationFormError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an evaluation form in the specified Connect Customer instance. If the version property is provided, only the specified version of the evaluation form is deleted. If no version is provided, then the full form (all versions) is deleted.
    /// </remarks>
    public Task<string> DeleteEvaluationForm(DeleteEvaluationFormRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluation-forms/{InstanceId}/{EvaluationFormId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationFormId", request.EvaluationFormId),
            ],
            [new Param("version", request.Version)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteEvaluationFormError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Evaluation Form
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteEvaluationFormError"/> instance.</returns>
    /// <remarks>
    /// Deletes an evaluation form in the specified Connect Customer instance. If the version property is provided, only the specified version of the evaluation form is deleted. If no version is provided, then the full form (all versions) is deleted.
    /// </remarks>
    public Task<ApiResult<string, DeleteEvaluationFormError>> DeleteEvaluationFormAsResult(DeleteEvaluationFormRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/evaluation-forms/{InstanceId}/{EvaluationFormId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationFormId", request.EvaluationFormId),
            ],
            [new Param("version", request.Version)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteEvaluationFormError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Evaluation Form
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeEvaluationFormResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeEvaluationFormError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes an evaluation form in the specified Connect Customer instance. If the version property is not provided, the latest version of the evaluation form is described.
    /// </remarks>
    public Task<DescribeEvaluationFormResponse> DescribeEvaluationForm(DescribeEvaluationFormRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluation-forms/{InstanceId}/{EvaluationFormId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationFormId", request.EvaluationFormId),
            ],
            [new Param("version", request.Version)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeEvaluationFormResponse>(),
            DescribeEvaluationFormError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Evaluation Form
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeEvaluationFormResponse"/> of <see cref="DescribeEvaluationFormError"/> instance.</returns>
    /// <remarks>
    /// Describes an evaluation form in the specified Connect Customer instance. If the version property is not provided, the latest version of the evaluation form is described.
    /// </remarks>
    public Task<ApiResult<DescribeEvaluationFormResponse, DescribeEvaluationFormError>> DescribeEvaluationFormAsResult(DescribeEvaluationFormRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/evaluation-forms/{InstanceId}/{EvaluationFormId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationFormId", request.EvaluationFormId),
            ],
            [new Param("version", request.Version)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeEvaluationFormResponse>(),
            DescribeEvaluationFormError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Evaluation Forms
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEvaluationFormsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEvaluationFormsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists evaluation forms in the specified Connect Customer instance.
    /// </remarks>
    public Task<ListEvaluationFormsResponse> ListEvaluationForms(ListEvaluationFormsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluation-forms/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEvaluationFormsResponse>(),
            ListEvaluationFormsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Evaluation Forms
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListEvaluationFormsResponse"/> of <see cref="ListEvaluationFormsError"/> instance.</returns>
    /// <remarks>
    /// Lists evaluation forms in the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<ListEvaluationFormsResponse, ListEvaluationFormsError>> ListEvaluationFormsAsResult(ListEvaluationFormsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/evaluation-forms/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEvaluationFormsResponse>(),
            ListEvaluationFormsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Evaluation Form
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateEvaluationFormResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEvaluationFormError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates details about a specific evaluation form version in the specified Connect Customer instance. Question and section identifiers cannot be duplicated within the same evaluation form. This operation does not support partial updates. Instead it does a full update of evaluation form content.
    /// </remarks>
    public Task<UpdateEvaluationFormResponse> UpdateEvaluationForm(UpdateEvaluationFormRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluation-forms/{InstanceId}/{EvaluationFormId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationFormId", request.EvaluationFormId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEvaluationFormResponse>(),
            UpdateEvaluationFormError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Evaluation Form
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateEvaluationFormResponse"/> of <see cref="UpdateEvaluationFormError"/> instance.</returns>
    /// <remarks>
    /// Updates details about a specific evaluation form version in the specified Connect Customer instance. Question and section identifiers cannot be duplicated within the same evaluation form. This operation does not support partial updates. Instead it does a full update of evaluation form content.
    /// </remarks>
    public Task<ApiResult<UpdateEvaluationFormResponse, UpdateEvaluationFormError>> UpdateEvaluationFormAsResult(UpdateEvaluationFormRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/evaluation-forms/{InstanceId}/{EvaluationFormId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationFormId", request.EvaluationFormId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEvaluationFormResponse>(),
            UpdateEvaluationFormError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
