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
using AmazonConnect.Requests.Association;

namespace AmazonConnect.Api;

public sealed class Association
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Association(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Analytics Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateAnalyticsDataSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateAnalyticsDataSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates the specified dataset for a Connect Customer instance with the target account. You can associate only one dataset in a single call.
    /// </remarks>
    public Task<AssociateAnalyticsDataSetResponse> AssociateAnalyticsDataSet(AssociateAnalyticsDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analytics-data/instance/{InstanceId}/association"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateAnalyticsDataSetResponse>(),
            AssociateAnalyticsDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Analytics Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociateAnalyticsDataSetResponse"/> of <see cref="AssociateAnalyticsDataSetError"/> instance.</returns>
    /// <remarks>
    /// Associates the specified dataset for a Connect Customer instance with the target account. You can associate only one dataset in a single call.
    /// </remarks>
    public Task<ApiResult<AssociateAnalyticsDataSetResponse, AssociateAnalyticsDataSetError>> AssociateAnalyticsDataSetAsResult(AssociateAnalyticsDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analytics-data/instance/{InstanceId}/association"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateAnalyticsDataSetResponse>(),
            AssociateAnalyticsDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Associate Analytics Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchAssociateAnalyticsDataSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchAssociateAnalyticsDataSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a list of analytics datasets for a given Connect Customer instance to a target account. You can associate multiple datasets in a single call.
    /// </remarks>
    public Task<BatchAssociateAnalyticsDataSetResponse> BatchAssociateAnalyticsDataSet(BatchAssociateAnalyticsDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analytics-data/instance/{InstanceId}/associations"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchAssociateAnalyticsDataSetResponse>(),
            BatchAssociateAnalyticsDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Associate Analytics Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchAssociateAnalyticsDataSetResponse"/> of <see cref="BatchAssociateAnalyticsDataSetError"/> instance.</returns>
    /// <remarks>
    /// Associates a list of analytics datasets for a given Connect Customer instance to a target account. You can associate multiple datasets in a single call.
    /// </remarks>
    public Task<ApiResult<BatchAssociateAnalyticsDataSetResponse, BatchAssociateAnalyticsDataSetError>> BatchAssociateAnalyticsDataSetAsResult(BatchAssociateAnalyticsDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analytics-data/instance/{InstanceId}/associations"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchAssociateAnalyticsDataSetResponse>(),
            BatchAssociateAnalyticsDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Disassociate Analytics Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDisassociateAnalyticsDataSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDisassociateAnalyticsDataSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a list of analytics datasets associated with a given Connect Customer instance. You can disassociate multiple datasets in a single call.
    /// </remarks>
    public Task<BatchDisassociateAnalyticsDataSetResponse> BatchDisassociateAnalyticsDataSet(BatchDisassociateAnalyticsDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analytics-data/instance/{InstanceId}/associations"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDisassociateAnalyticsDataSetResponse>(),
            BatchDisassociateAnalyticsDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Disassociate Analytics Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchDisassociateAnalyticsDataSetResponse"/> of <see cref="BatchDisassociateAnalyticsDataSetError"/> instance.</returns>
    /// <remarks>
    /// Removes a list of analytics datasets associated with a given Connect Customer instance. You can disassociate multiple datasets in a single call.
    /// </remarks>
    public Task<ApiResult<BatchDisassociateAnalyticsDataSetResponse, BatchDisassociateAnalyticsDataSetError>> BatchDisassociateAnalyticsDataSetAsResult(BatchDisassociateAnalyticsDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analytics-data/instance/{InstanceId}/associations"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDisassociateAnalyticsDataSetResponse>(),
            BatchDisassociateAnalyticsDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Data Integration Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDataIntegrationAssociationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDataIntegrationAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates and persists a DataIntegrationAssociation resource.
    /// </remarks>
    public Task<CreateDataIntegrationAssociationResponse> CreateDataIntegrationAssociation(CreateDataIntegrationAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceApplicationsApi(
                "/dataIntegrations/{DataIntegrationIdentifier}/associations"),
            [new TemplateParam("DataIntegrationIdentifier", request.DataIntegrationIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataIntegrationAssociationResponse>(),
            CreateDataIntegrationAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Data Integration Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDataIntegrationAssociationResponse"/> of <see cref="CreateDataIntegrationAssociationError"/> instance.</returns>
    /// <remarks>
    /// Creates and persists a DataIntegrationAssociation resource.
    /// </remarks>
    public Task<ApiResult<CreateDataIntegrationAssociationResponse, CreateDataIntegrationAssociationError>> CreateDataIntegrationAssociationAsResult(CreateDataIntegrationAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceApplicationsApi(
                "/dataIntegrations/{DataIntegrationIdentifier}/associations"),
            [new TemplateParam("DataIntegrationIdentifier", request.DataIntegrationIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataIntegrationAssociationResponse>(),
            CreateDataIntegrationAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Analytics Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateAnalyticsDataSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the dataset ID associated with a given Connect Customer instance.
    /// </remarks>
    public Task<string> DisassociateAnalyticsDataSet(DisassociateAnalyticsDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analytics-data/instance/{InstanceId}/association"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DisassociateAnalyticsDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Analytics Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DisassociateAnalyticsDataSetError"/> instance.</returns>
    /// <remarks>
    /// Removes the dataset ID associated with a given Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<string, DisassociateAnalyticsDataSetError>> DisassociateAnalyticsDataSetAsResult(DisassociateAnalyticsDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analytics-data/instance/{InstanceId}/association"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DisassociateAnalyticsDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Analytics Data Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAnalyticsDataAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAnalyticsDataAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the association status of requested dataset ID for a given Connect Customer instance.
    /// </remarks>
    public Task<ListAnalyticsDataAssociationsResponse> ListAnalyticsDataAssociations(ListAnalyticsDataAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analytics-data/instance/{InstanceId}/association"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("DataSetId", request.DataSetId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAnalyticsDataAssociationsResponse>(),
            ListAnalyticsDataAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Analytics Data Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAnalyticsDataAssociationsResponse"/> of <see cref="ListAnalyticsDataAssociationsError"/> instance.</returns>
    /// <remarks>
    /// Lists the association status of requested dataset ID for a given Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<ListAnalyticsDataAssociationsResponse, ListAnalyticsDataAssociationsError>> ListAnalyticsDataAssociationsAsResult(ListAnalyticsDataAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analytics-data/instance/{InstanceId}/association"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("DataSetId", request.DataSetId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAnalyticsDataAssociationsResponse>(),
            ListAnalyticsDataAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Application Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListApplicationAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListApplicationAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of application associations for an application.
    /// </remarks>
    public Task<ListApplicationAssociationsResponse> ListApplicationAssociations(ListApplicationAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceApplicationsApi("/applications/{ApplicationId}/associations"),
            [new TemplateParam("ApplicationId", request.ApplicationId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListApplicationAssociationsResponse>(),
            ListApplicationAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Application Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListApplicationAssociationsResponse"/> of <see cref="ListApplicationAssociationsError"/> instance.</returns>
    /// <remarks>
    /// Returns a paginated list of application associations for an application.
    /// </remarks>
    public Task<ApiResult<ListApplicationAssociationsResponse, ListApplicationAssociationsError>> ListApplicationAssociationsAsResult(ListApplicationAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceApplicationsApi("/applications/{ApplicationId}/associations"),
            [new TemplateParam("ApplicationId", request.ApplicationId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListApplicationAssociationsResponse>(),
            ListApplicationAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Integration Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataIntegrationAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataIntegrationAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of DataIntegration associations in the account. You cannot create a DataIntegration association for a DataIntegration that has been previously associated. Use a different DataIntegration, or recreate the DataIntegration using the CreateDataIntegration API.
    /// </remarks>
    public Task<ListDataIntegrationAssociationsResponse> ListDataIntegrationAssociations(ListDataIntegrationAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceApplicationsApi(
                "/dataIntegrations/{DataIntegrationIdentifier}/associations"),
            [new TemplateParam("DataIntegrationIdentifier", request.DataIntegrationIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataIntegrationAssociationsResponse>(),
            ListDataIntegrationAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Integration Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDataIntegrationAssociationsResponse"/> of <see cref="ListDataIntegrationAssociationsError"/> instance.</returns>
    /// <remarks>
    /// Returns a paginated list of DataIntegration associations in the account. You cannot create a DataIntegration association for a DataIntegration that has been previously associated. Use a different DataIntegration, or recreate the DataIntegration using the CreateDataIntegration API.
    /// </remarks>
    public Task<ApiResult<ListDataIntegrationAssociationsResponse, ListDataIntegrationAssociationsError>> ListDataIntegrationAssociationsAsResult(ListDataIntegrationAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceApplicationsApi(
                "/dataIntegrations/{DataIntegrationIdentifier}/associations"),
            [new TemplateParam("DataIntegrationIdentifier", request.DataIntegrationIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataIntegrationAssociationsResponse>(),
            ListDataIntegrationAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Event Integration Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEventIntegrationAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEventIntegrationAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of event integration associations in the account.
    /// </remarks>
    public Task<ListEventIntegrationAssociationsResponse> ListEventIntegrationAssociations(ListEventIntegrationAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceApplicationsApi(
                "/eventIntegrations/{EventIntegrationName}/associations"),
            [new TemplateParam("EventIntegrationName", request.EventIntegrationName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEventIntegrationAssociationsResponse>(),
            ListEventIntegrationAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Event Integration Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListEventIntegrationAssociationsResponse"/> of <see cref="ListEventIntegrationAssociationsError"/> instance.</returns>
    /// <remarks>
    /// Returns a paginated list of event integration associations in the account.
    /// </remarks>
    public Task<ApiResult<ListEventIntegrationAssociationsResponse, ListEventIntegrationAssociationsError>> ListEventIntegrationAssociationsAsResult(ListEventIntegrationAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceApplicationsApi(
                "/eventIntegrations/{EventIntegrationName}/associations"),
            [new TemplateParam("EventIntegrationName", request.EventIntegrationName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEventIntegrationAssociationsResponse>(),
            ListEventIntegrationAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Integration Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDataIntegrationAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates and persists a DataIntegrationAssociation resource. Updating a DataIntegrationAssociation with ExecutionConfiguration will rerun the on-demand job.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateDataIntegrationAssociation(UpdateDataIntegrationAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceApplicationsApi(
                "/dataIntegrations/{DataIntegrationIdentifier}/associations/{DataIntegrationAssociationIdentifier}"),
            [
                new TemplateParam("DataIntegrationIdentifier", request.DataIntegrationIdentifier),
                new TemplateParam("DataIntegrationAssociationIdentifier", request.DataIntegrationAssociationIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateDataIntegrationAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Integration Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateDataIntegrationAssociationError"/> instance.</returns>
    /// <remarks>
    /// Updates and persists a DataIntegrationAssociation resource. Updating a DataIntegrationAssociation with ExecutionConfiguration will rerun the on-demand job.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateDataIntegrationAssociationError>> UpdateDataIntegrationAssociationAsResult(UpdateDataIntegrationAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceApplicationsApi(
                "/dataIntegrations/{DataIntegrationIdentifier}/associations/{DataIntegrationAssociationIdentifier}"),
            [
                new TemplateParam("DataIntegrationIdentifier", request.DataIntegrationIdentifier),
                new TemplateParam("DataIntegrationAssociationIdentifier", request.DataIntegrationAssociationIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateDataIntegrationAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
