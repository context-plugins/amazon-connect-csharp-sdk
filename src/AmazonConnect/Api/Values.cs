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
using AmazonConnect.Requests.Values;

namespace AmazonConnect.Api;

public sealed class Values
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Values(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Create Data Table Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchCreateDataTableValueResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchCreateDataTableValueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates values for attributes in a data table. The value may be a default or it may be associated with a primary value. The value must pass all customer defined validation as well as the default validation for the value type. The operation must conform to Batch Operation API Standards. Although the standard specifies that successful and failed entities are listed separately in the response, authorization fails if any primary values or attributes are unauthorized. The combination of primary values and the attribute name serve as the identifier for the individual item request.
    /// </remarks>
    public Task<BatchCreateDataTableValueResponse> BatchCreateDataTableValue(BatchCreateDataTableValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/create"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchCreateDataTableValueResponse>(),
            BatchCreateDataTableValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Create Data Table Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchCreateDataTableValueResponse"/> of <see cref="BatchCreateDataTableValueError"/> instance.</returns>
    /// <remarks>
    /// Creates values for attributes in a data table. The value may be a default or it may be associated with a primary value. The value must pass all customer defined validation as well as the default validation for the value type. The operation must conform to Batch Operation API Standards. Although the standard specifies that successful and failed entities are listed separately in the response, authorization fails if any primary values or attributes are unauthorized. The combination of primary values and the attribute name serve as the identifier for the individual item request.
    /// </remarks>
    public Task<ApiResult<BatchCreateDataTableValueResponse, BatchCreateDataTableValueError>> BatchCreateDataTableValueAsResult(BatchCreateDataTableValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/create"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchCreateDataTableValueResponse>(),
            BatchCreateDataTableValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Delete Data Table Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDeleteDataTableValueResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDeleteDataTableValueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes multiple values from a data table. API users may delete values at any time. When deletion is requested from the admin website, a warning is shown alerting the user of the most recent time the attribute and its values were accessed. System managed values are not deletable by customers.
    /// </remarks>
    public Task<BatchDeleteDataTableValueResponse> BatchDeleteDataTableValue(BatchDeleteDataTableValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/delete"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDeleteDataTableValueResponse>(),
            BatchDeleteDataTableValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Delete Data Table Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchDeleteDataTableValueResponse"/> of <see cref="BatchDeleteDataTableValueError"/> instance.</returns>
    /// <remarks>
    /// Deletes multiple values from a data table. API users may delete values at any time. When deletion is requested from the admin website, a warning is shown alerting the user of the most recent time the attribute and its values were accessed. System managed values are not deletable by customers.
    /// </remarks>
    public Task<ApiResult<BatchDeleteDataTableValueResponse, BatchDeleteDataTableValueError>> BatchDeleteDataTableValueAsResult(BatchDeleteDataTableValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/delete"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDeleteDataTableValueResponse>(),
            BatchDeleteDataTableValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Describe Data Table Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDescribeDataTableValueResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDescribeDataTableValueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves multiple values from a data table without evaluating expressions. Returns the raw stored values along with metadata such as lock versions and modification timestamps. "Describe" is a deprecated term but is allowed to maintain consistency with existing operations.
    /// </remarks>
    public Task<BatchDescribeDataTableValueResponse> BatchDescribeDataTableValue(BatchDescribeDataTableValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/describe"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDescribeDataTableValueResponse>(),
            BatchDescribeDataTableValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Describe Data Table Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchDescribeDataTableValueResponse"/> of <see cref="BatchDescribeDataTableValueError"/> instance.</returns>
    /// <remarks>
    /// Retrieves multiple values from a data table without evaluating expressions. Returns the raw stored values along with metadata such as lock versions and modification timestamps. "Describe" is a deprecated term but is allowed to maintain consistency with existing operations.
    /// </remarks>
    public Task<ApiResult<BatchDescribeDataTableValueResponse, BatchDescribeDataTableValueError>> BatchDescribeDataTableValueAsResult(BatchDescribeDataTableValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/describe"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDescribeDataTableValueResponse>(),
            BatchDescribeDataTableValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Update Data Table Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchUpdateDataTableValueResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchUpdateDataTableValueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates multiple data table values using all properties from BatchCreateDataTableValue. System managed values are not modifiable by customers. The operation requires proper lock versions to prevent concurrent modification conflicts.
    /// </remarks>
    public Task<BatchUpdateDataTableValueResponse> BatchUpdateDataTableValue(BatchUpdateDataTableValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/update"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchUpdateDataTableValueResponse>(),
            BatchUpdateDataTableValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Update Data Table Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchUpdateDataTableValueResponse"/> of <see cref="BatchUpdateDataTableValueError"/> instance.</returns>
    /// <remarks>
    /// Updates multiple data table values using all properties from BatchCreateDataTableValue. System managed values are not modifiable by customers. The operation requires proper lock versions to prevent concurrent modification conflicts.
    /// </remarks>
    public Task<ApiResult<BatchUpdateDataTableValueResponse, BatchUpdateDataTableValueError>> BatchUpdateDataTableValueAsResult(BatchUpdateDataTableValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/update"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchUpdateDataTableValueResponse>(),
            BatchUpdateDataTableValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Evaluate Data Table Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EvaluateDataTableValuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EvaluateDataTableValuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Evaluates values at the time of the request and returns them. It considers the request's timezone or the table's timezone, in that order, when accessing time based tables. When a value is accessed, the accessor's identity and the time of access are saved alongside the value to help identify values that are actively in use. The term "Batch" is not included in the operation name since it does not meet all the criteria for a batch operation as specified in Batch Operations: Amazon Web Services API Standards.
    /// </remarks>
    public Task<EvaluateDataTableValuesResponse> EvaluateDataTableValues(EvaluateDataTableValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/evaluate"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EvaluateDataTableValuesResponse>(),
            EvaluateDataTableValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Evaluate Data Table Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EvaluateDataTableValuesResponse"/> of <see cref="EvaluateDataTableValuesError"/> instance.</returns>
    /// <remarks>
    /// Evaluates values at the time of the request and returns them. It considers the request's timezone or the table's timezone, in that order, when accessing time based tables. When a value is accessed, the accessor's identity and the time of access are saved alongside the value to help identify values that are actively in use. The term "Batch" is not included in the operation name since it does not meet all the criteria for a batch operation as specified in Batch Operations: Amazon Web Services API Standards.
    /// </remarks>
    public Task<ApiResult<EvaluateDataTableValuesResponse, EvaluateDataTableValuesError>> EvaluateDataTableValuesAsResult(EvaluateDataTableValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/evaluate"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EvaluateDataTableValuesResponse>(),
            EvaluateDataTableValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Table Primary Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataTablePrimaryValuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataTablePrimaryValuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all primary value combinations for a given data table. Returns the unique combinations of primary attribute values that identify records in the table. Up to 100 records are returned per request.
    /// </remarks>
    public Task<ListDataTablePrimaryValuesResponse> ListDataTablePrimaryValues(ListDataTablePrimaryValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/list-primary"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDataTablePrimaryValuesResponse>(),
            ListDataTablePrimaryValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Table Primary Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDataTablePrimaryValuesResponse"/> of <see cref="ListDataTablePrimaryValuesError"/> instance.</returns>
    /// <remarks>
    /// Lists all primary value combinations for a given data table. Returns the unique combinations of primary attribute values that identify records in the table. Up to 100 records are returned per request.
    /// </remarks>
    public Task<ApiResult<ListDataTablePrimaryValuesResponse, ListDataTablePrimaryValuesError>> ListDataTablePrimaryValuesAsResult(ListDataTablePrimaryValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/list-primary"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDataTablePrimaryValuesResponse>(),
            ListDataTablePrimaryValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Table Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataTableValuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataTableValuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists values stored in a data table with optional filtering by record IDs or primary attribute values. Returns the raw stored values along with metadata such as lock versions and modification timestamps.
    /// </remarks>
    public Task<ListDataTableValuesResponse> ListDataTableValues(ListDataTableValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/list"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDataTableValuesResponse>(),
            ListDataTableValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Table Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDataTableValuesResponse"/> of <see cref="ListDataTableValuesError"/> instance.</returns>
    /// <remarks>
    /// Lists values stored in a data table with optional filtering by record IDs or primary attribute values. Returns the raw stored values along with metadata such as lock versions and modification timestamps.
    /// </remarks>
    public Task<ApiResult<ListDataTableValuesResponse, ListDataTableValuesError>> ListDataTableValuesAsResult(ListDataTableValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/list"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDataTableValuesResponse>(),
            ListDataTableValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Object Type Attribute Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListObjectTypeAttributeValuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListObjectTypeAttributeValuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The ListObjectTypeAttributeValues API provides access to the most recent distinct values for any specified attribute, making it valuable for real-time data validation and consistency checks within your object types. This API works across domain, supporting both custom and standard object types. The API accepts the object type name, attribute name, and domain name as input parameters and returns values up to the storage limit of approximately 350KB.
    /// </remarks>
    public Task<ListObjectTypeAttributeValuesResponse> ListObjectTypeAttributeValues(ListObjectTypeAttributeValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/object-types/{ObjectTypeName}/attributes/{AttributeName}/values"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
                new TemplateParam("AttributeName", request.AttributeName),
            ],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListObjectTypeAttributeValuesResponse>(),
            ListObjectTypeAttributeValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Object Type Attribute Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListObjectTypeAttributeValuesResponse"/> of <see cref="ListObjectTypeAttributeValuesError"/> instance.</returns>
    /// <remarks>
    /// The ListObjectTypeAttributeValues API provides access to the most recent distinct values for any specified attribute, making it valuable for real-time data validation and consistency checks within your object types. This API works across domain, supporting both custom and standard object types. The API accepts the object type name, attribute name, and domain name as input parameters and returns values up to the storage limit of approximately 350KB.
    /// </remarks>
    public Task<ApiResult<ListObjectTypeAttributeValuesResponse, ListObjectTypeAttributeValuesError>> ListObjectTypeAttributeValuesAsResult(ListObjectTypeAttributeValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/object-types/{ObjectTypeName}/attributes/{AttributeName}/values"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
                new TemplateParam("AttributeName", request.AttributeName),
            ],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListObjectTypeAttributeValuesResponse>(),
            ListObjectTypeAttributeValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Profile Attribute Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileAttributeValuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProfileAttributeValuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch the possible attribute values given the attribute name.
    /// </remarks>
    public Task<ProfileAttributeValuesResponse> ListProfileAttributeValues(ListProfileAttributeValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/profile-attributes/{AttributeName}/values"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("AttributeName", request.AttributeName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileAttributeValuesResponse>(),
            ListProfileAttributeValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Profile Attribute Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ProfileAttributeValuesResponse"/> of <see cref="ListProfileAttributeValuesError"/> instance.</returns>
    /// <remarks>
    /// Fetch the possible attribute values given the attribute name.
    /// </remarks>
    public Task<ApiResult<ProfileAttributeValuesResponse, ListProfileAttributeValuesError>> ListProfileAttributeValuesAsResult(ListProfileAttributeValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/profile-attributes/{AttributeName}/values"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("AttributeName", request.AttributeName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileAttributeValuesResponse>(),
            ListProfileAttributeValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Table Primary Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDataTablePrimaryValuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDataTablePrimaryValuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the primary values for a record. This operation affects all existing values that are currently associated to the record and its primary values. Users that have restrictions on attributes and/or primary values are not authorized to use this endpoint. The combination of new primary values must be unique within the table.
    /// </remarks>
    public Task<UpdateDataTablePrimaryValuesResponse> UpdateDataTablePrimaryValues(UpdateDataTablePrimaryValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/update-primary"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDataTablePrimaryValuesResponse>(),
            UpdateDataTablePrimaryValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Table Primary Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDataTablePrimaryValuesResponse"/> of <see cref="UpdateDataTablePrimaryValuesError"/> instance.</returns>
    /// <remarks>
    /// Updates the primary values for a record. This operation affects all existing values that are currently associated to the record and its primary values. Users that have restrictions on attributes and/or primary values are not authorized to use this endpoint. The combination of new primary values must be unique within the table.
    /// </remarks>
    public Task<ApiResult<UpdateDataTablePrimaryValuesResponse, UpdateDataTablePrimaryValuesError>> UpdateDataTablePrimaryValuesAsResult(UpdateDataTablePrimaryValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/values/update-primary"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDataTablePrimaryValuesResponse>(),
            UpdateDataTablePrimaryValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
