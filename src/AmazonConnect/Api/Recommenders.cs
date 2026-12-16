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
using AmazonConnect.Requests.Recommenders;

namespace AmazonConnect.Api;

public sealed class Recommenders
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Recommenders(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Recommender
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRecommenderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRecommenderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a recommender
    /// </remarks>
    public Task<CreateRecommenderResponse> CreateRecommender(CreateRecommenderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommenders/{RecommenderName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderName", request.RecommenderName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRecommenderResponse>(),
            CreateRecommenderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Recommender
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRecommenderResponse"/> of <see cref="CreateRecommenderError"/> instance.</returns>
    /// <remarks>
    /// Creates a recommender
    /// </remarks>
    public Task<ApiResult<CreateRecommenderResponse, CreateRecommenderError>> CreateRecommenderAsResult(CreateRecommenderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/recommenders/{RecommenderName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderName", request.RecommenderName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRecommenderResponse>(),
            CreateRecommenderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Recommender
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRecommenderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a recommender.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteRecommender(DeleteRecommenderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommenders/{RecommenderName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderName", request.RecommenderName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteRecommenderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Recommender
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteRecommenderError"/> instance.</returns>
    /// <remarks>
    /// Deletes a recommender.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteRecommenderError>> DeleteRecommenderAsResult(DeleteRecommenderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/recommenders/{RecommenderName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderName", request.RecommenderName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteRecommenderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Recommender
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRecommenderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRecommenderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a recommender.
    /// </remarks>
    public Task<GetRecommenderResponse> GetRecommender(GetRecommenderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommenders/{RecommenderName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderName", request.RecommenderName),
            ],
            [new Param("training-metrics-count", request.TrainingMetricsCount)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRecommenderResponse>(),
            GetRecommenderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Recommender
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetRecommenderResponse"/> of <see cref="GetRecommenderError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a recommender.
    /// </remarks>
    public Task<ApiResult<GetRecommenderResponse, GetRecommenderError>> GetRecommenderAsResult(GetRecommenderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/recommenders/{RecommenderName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderName", request.RecommenderName),
            ],
            [new Param("training-metrics-count", request.TrainingMetricsCount)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRecommenderResponse>(),
            GetRecommenderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Recommenders
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRecommendersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRecommendersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of recommenders in the specified domain.
    /// </remarks>
    public Task<ListRecommendersResponse> ListRecommenders(ListRecommendersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommenders"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRecommendersResponse>(),
            ListRecommendersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Recommenders
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRecommendersResponse"/> of <see cref="ListRecommendersError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of recommenders in the specified domain.
    /// </remarks>
    public Task<ApiResult<ListRecommendersResponse, ListRecommendersError>> ListRecommendersAsResult(ListRecommendersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/recommenders"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRecommendersResponse>(),
            ListRecommendersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Recommender
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRecommenderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRecommenderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the properties of an existing recommender, allowing you to modify its configuration and description.
    /// </remarks>
    public Task<UpdateRecommenderResponse> UpdateRecommender(UpdateRecommenderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommenders/{RecommenderName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderName", request.RecommenderName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRecommenderResponse>(),
            UpdateRecommenderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Recommender
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateRecommenderResponse"/> of <see cref="UpdateRecommenderError"/> instance.</returns>
    /// <remarks>
    /// Updates the properties of an existing recommender, allowing you to modify its configuration and description.
    /// </remarks>
    public Task<ApiResult<UpdateRecommenderResponse, UpdateRecommenderError>> UpdateRecommenderAsResult(UpdateRecommenderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/recommenders/{RecommenderName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderName", request.RecommenderName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRecommenderResponse>(),
            UpdateRecommenderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
