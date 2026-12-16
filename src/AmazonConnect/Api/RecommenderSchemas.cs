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
using AmazonConnect.Requests.RecommenderSchemas;

namespace AmazonConnect.Api;

public sealed class RecommenderSchemas
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RecommenderSchemas(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Recommender Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRecommenderSchemaResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRecommenderSchemaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a recommender schema. A recommender schema defines the set of data columns available for training recommenders and filters under a domain.
    /// </remarks>
    public Task<CreateRecommenderSchemaResponse> CreateRecommenderSchema(CreateRecommenderSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommender-schemas/{RecommenderSchemaName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderSchemaName", request.RecommenderSchemaName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRecommenderSchemaResponse>(),
            CreateRecommenderSchemaError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Recommender Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRecommenderSchemaResponse"/> of <see cref="CreateRecommenderSchemaError"/> instance.</returns>
    /// <remarks>
    /// Creates a recommender schema. A recommender schema defines the set of data columns available for training recommenders and filters under a domain.
    /// </remarks>
    public Task<ApiResult<CreateRecommenderSchemaResponse, CreateRecommenderSchemaError>> CreateRecommenderSchemaAsResult(CreateRecommenderSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/recommender-schemas/{RecommenderSchemaName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderSchemaName", request.RecommenderSchemaName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRecommenderSchemaResponse>(),
            CreateRecommenderSchemaError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Recommender Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRecommenderSchemaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a recommender schema from a domain.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteRecommenderSchema(DeleteRecommenderSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommender-schemas/{RecommenderSchemaName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderSchemaName", request.RecommenderSchemaName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteRecommenderSchemaError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Recommender Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteRecommenderSchemaError"/> instance.</returns>
    /// <remarks>
    /// Deletes a recommender schema from a domain.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteRecommenderSchemaError>> DeleteRecommenderSchemaAsResult(DeleteRecommenderSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/recommender-schemas/{RecommenderSchemaName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderSchemaName", request.RecommenderSchemaName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteRecommenderSchemaError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Recommender Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRecommenderSchemaResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRecommenderSchemaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a specific recommender schema in a domain.
    /// </remarks>
    public Task<GetRecommenderSchemaResponse> GetRecommenderSchema(GetRecommenderSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommender-schemas/{RecommenderSchemaName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderSchemaName", request.RecommenderSchemaName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRecommenderSchemaResponse>(),
            GetRecommenderSchemaError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Recommender Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetRecommenderSchemaResponse"/> of <see cref="GetRecommenderSchemaError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a specific recommender schema in a domain.
    /// </remarks>
    public Task<ApiResult<GetRecommenderSchemaResponse, GetRecommenderSchemaError>> GetRecommenderSchemaAsResult(GetRecommenderSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/recommender-schemas/{RecommenderSchemaName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("RecommenderSchemaName", request.RecommenderSchemaName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRecommenderSchemaResponse>(),
            GetRecommenderSchemaError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Recommender Schemas
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRecommenderSchemasResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRecommenderSchemasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of recommender schemas in the specified domain.
    /// </remarks>
    public Task<ListRecommenderSchemasResponse> ListRecommenderSchemas(ListRecommenderSchemasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommender-schemas"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRecommenderSchemasResponse>(),
            ListRecommenderSchemasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Recommender Schemas
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRecommenderSchemasResponse"/> of <see cref="ListRecommenderSchemasError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of recommender schemas in the specified domain.
    /// </remarks>
    public Task<ApiResult<ListRecommenderSchemasResponse, ListRecommenderSchemasError>> ListRecommenderSchemasAsResult(ListRecommenderSchemasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/recommender-schemas"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRecommenderSchemasResponse>(),
            ListRecommenderSchemasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
