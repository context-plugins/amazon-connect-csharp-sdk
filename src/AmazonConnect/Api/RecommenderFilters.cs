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
using AmazonConnect.Requests.RecommenderFilters;

namespace AmazonConnect.Api;

public sealed class RecommenderFilters
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RecommenderFilters(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Recommender Filter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRecommenderFilterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRecommenderFilterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a recommender filter. A recommender filter specifies which items to include or exclude from recommendations.
    /// </remarks>
    public Task<CreateRecommenderFilterResponse> CreateRecommenderFilter(CreateRecommenderFilterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommender-filters/{RecommenderFilterName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderFilterName", request.RecommenderFilterName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRecommenderFilterResponse>(),
            CreateRecommenderFilterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Recommender Filter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRecommenderFilterResponse"/> of <see cref="CreateRecommenderFilterError"/> instance.</returns>
    /// <remarks>
    /// Creates a recommender filter. A recommender filter specifies which items to include or exclude from recommendations.
    /// </remarks>
    public Task<ApiResult<CreateRecommenderFilterResponse, CreateRecommenderFilterError>> CreateRecommenderFilterAsResult(CreateRecommenderFilterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/recommender-filters/{RecommenderFilterName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderFilterName", request.RecommenderFilterName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRecommenderFilterResponse>(),
            CreateRecommenderFilterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Recommender Filter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteRecommenderFilterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRecommenderFilterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a recommender filter from a domain.
    /// </remarks>
    public Task<DeleteRecommenderFilterResponse> DeleteRecommenderFilter(DeleteRecommenderFilterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommender-filters/{RecommenderFilterName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderFilterName", request.RecommenderFilterName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRecommenderFilterResponse>(),
            DeleteRecommenderFilterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Recommender Filter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteRecommenderFilterResponse"/> of <see cref="DeleteRecommenderFilterError"/> instance.</returns>
    /// <remarks>
    /// Deletes a recommender filter from a domain.
    /// </remarks>
    public Task<ApiResult<DeleteRecommenderFilterResponse, DeleteRecommenderFilterError>> DeleteRecommenderFilterAsResult(DeleteRecommenderFilterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/recommender-filters/{RecommenderFilterName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderFilterName", request.RecommenderFilterName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRecommenderFilterResponse>(),
            DeleteRecommenderFilterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Recommender Filter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRecommenderFilterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRecommenderFilterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a specific recommender filter in a domain.
    /// </remarks>
    public Task<GetRecommenderFilterResponse> GetRecommenderFilter(GetRecommenderFilterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommender-filters/{RecommenderFilterName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderFilterName", request.RecommenderFilterName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRecommenderFilterResponse>(),
            GetRecommenderFilterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Recommender Filter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetRecommenderFilterResponse"/> of <see cref="GetRecommenderFilterError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a specific recommender filter in a domain.
    /// </remarks>
    public Task<ApiResult<GetRecommenderFilterResponse, GetRecommenderFilterError>> GetRecommenderFilterAsResult(GetRecommenderFilterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/recommender-filters/{RecommenderFilterName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderFilterName", request.RecommenderFilterName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRecommenderFilterResponse>(),
            GetRecommenderFilterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Recommender Filters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRecommenderFiltersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRecommenderFiltersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of recommender filters in the specified domain.
    /// </remarks>
    public Task<ListRecommenderFiltersResponse> ListRecommenderFilters(ListRecommenderFiltersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommender-filters"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRecommenderFiltersResponse>(),
            ListRecommenderFiltersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Recommender Filters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRecommenderFiltersResponse"/> of <see cref="ListRecommenderFiltersError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of recommender filters in the specified domain.
    /// </remarks>
    public Task<ApiResult<ListRecommenderFiltersResponse, ListRecommenderFiltersError>> ListRecommenderFiltersAsResult(ListRecommenderFiltersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/recommender-filters"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRecommenderFiltersResponse>(),
            ListRecommenderFiltersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
