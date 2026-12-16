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
using AmazonConnect.Requests.AttributesApi;

namespace AmazonConnect.Api;

public sealed class AttributesApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AttributesApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Data Table Attribute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDataTableAttributeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDataTableAttributeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds an attribute to an existing data table. Creating a new primary attribute uses the empty value for the specified value type for all existing records. This should not affect uniqueness of published data tables since the existing primary values will already be unique. Creating attributes does not create any values. System managed tables may not allow customers to create new attributes.
    /// </remarks>
    public Task<CreateDataTableAttributeResponse> CreateDataTableAttribute(CreateDataTableAttributeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/attributes"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataTableAttributeResponse>(),
            CreateDataTableAttributeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Data Table Attribute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDataTableAttributeResponse"/> of <see cref="CreateDataTableAttributeError"/> instance.</returns>
    /// <remarks>
    /// Adds an attribute to an existing data table. Creating a new primary attribute uses the empty value for the specified value type for all existing records. This should not affect uniqueness of published data tables since the existing primary values will already be unique. Creating attributes does not create any values. System managed tables may not allow customers to create new attributes.
    /// </remarks>
    public Task<ApiResult<CreateDataTableAttributeResponse, CreateDataTableAttributeError>> CreateDataTableAttributeAsResult(CreateDataTableAttributeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/attributes"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataTableAttributeResponse>(),
            CreateDataTableAttributeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Data Table Attribute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDataTableAttributeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDataTableAttributeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an attribute and all its values from a data table.
    /// </remarks>
    public Task<DeleteDataTableAttributeResponse> DeleteDataTableAttribute(DeleteDataTableAttributeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/attributes/{AttributeName}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
                new TemplateParam("AttributeName", request.AttributeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDataTableAttributeResponse>(),
            DeleteDataTableAttributeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Data Table Attribute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteDataTableAttributeResponse"/> of <see cref="DeleteDataTableAttributeError"/> instance.</returns>
    /// <remarks>
    /// Deletes an attribute and all its values from a data table.
    /// </remarks>
    public Task<ApiResult<DeleteDataTableAttributeResponse, DeleteDataTableAttributeError>> DeleteDataTableAttributeAsResult(DeleteDataTableAttributeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/attributes/{AttributeName}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
                new TemplateParam("AttributeName", request.AttributeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDataTableAttributeResponse>(),
            DeleteDataTableAttributeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Data Table Attribute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDataTableAttributeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDataTableAttributeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns detailed information for a specific data table attribute including its configuration, validation rules, and metadata. "Describe" is a deprecated term but is allowed to maintain consistency with existing operations.
    /// </remarks>
    public Task<DescribeDataTableAttributeResponse> DescribeDataTableAttribute(DescribeDataTableAttributeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/attributes/{AttributeName}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
                new TemplateParam("AttributeName", request.AttributeName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDataTableAttributeResponse>(),
            DescribeDataTableAttributeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Data Table Attribute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDataTableAttributeResponse"/> of <see cref="DescribeDataTableAttributeError"/> instance.</returns>
    /// <remarks>
    /// Returns detailed information for a specific data table attribute including its configuration, validation rules, and metadata. "Describe" is a deprecated term but is allowed to maintain consistency with existing operations.
    /// </remarks>
    public Task<ApiResult<DescribeDataTableAttributeResponse, DescribeDataTableAttributeError>> DescribeDataTableAttributeAsResult(DescribeDataTableAttributeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/attributes/{AttributeName}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
                new TemplateParam("AttributeName", request.AttributeName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDataTableAttributeResponse>(),
            DescribeDataTableAttributeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Instance Attribute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeInstanceAttributeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeInstanceAttributeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Describes the specified instance attribute.
    /// </remarks>
    public Task<DescribeInstanceAttributeResponse> DescribeInstanceAttribute(DescribeInstanceAttributeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/attribute/{AttributeType}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AttributeType", request.AttributeType),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeInstanceAttributeResponse>(),
            DescribeInstanceAttributeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Instance Attribute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeInstanceAttributeResponse"/> of <see cref="DescribeInstanceAttributeError"/> instance.</returns>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Describes the specified instance attribute.
    /// </remarks>
    public Task<ApiResult<DescribeInstanceAttributeResponse, DescribeInstanceAttributeError>> DescribeInstanceAttributeAsResult(DescribeInstanceAttributeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/attribute/{AttributeType}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AttributeType", request.AttributeType),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeInstanceAttributeResponse>(),
            DescribeInstanceAttributeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Table Attributes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataTableAttributesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataTableAttributesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all attributes for a specified data table. A maximum of 100 attributes per data table is allowed. Customers can request an increase by using Amazon Web Services Service Quotas. The response can be filtered by specific attribute IDs for CloudFormation integration.
    /// </remarks>
    public Task<ListDataTableAttributesResponse> ListDataTableAttributes(ListDataTableAttributesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/attributes"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDataTableAttributesResponse>(),
            ListDataTableAttributesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Table Attributes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDataTableAttributesResponse"/> of <see cref="ListDataTableAttributesError"/> instance.</returns>
    /// <remarks>
    /// Returns all attributes for a specified data table. A maximum of 100 attributes per data table is allowed. Customers can request an increase by using Amazon Web Services Service Quotas. The response can be filtered by specific attribute IDs for CloudFormation integration.
    /// </remarks>
    public Task<ApiResult<ListDataTableAttributesResponse, ListDataTableAttributesError>> ListDataTableAttributesAsResult(ListDataTableAttributesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/attributes"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDataTableAttributesResponse>(),
            ListDataTableAttributesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Attributes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListInstanceAttributesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInstanceAttributesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Returns a paginated list of all attribute types for the given instance.
    /// </remarks>
    public Task<ListInstanceAttributesResponse> ListInstanceAttributes(ListInstanceAttributesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/attributes"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListInstanceAttributesResponse>(),
            ListInstanceAttributesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Attributes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListInstanceAttributesResponse"/> of <see cref="ListInstanceAttributesError"/> instance.</returns>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Returns a paginated list of all attribute types for the given instance.
    /// </remarks>
    public Task<ApiResult<ListInstanceAttributesResponse, ListInstanceAttributesError>> ListInstanceAttributesAsResult(ListInstanceAttributesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/attributes"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListInstanceAttributesResponse>(),
            ListInstanceAttributesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Object Type Attributes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListObjectTypeAttributesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListObjectTypeAttributesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch the possible attribute values given the attribute name.
    /// </remarks>
    public Task<ListObjectTypeAttributesResponse> ListObjectTypeAttributes(ListObjectTypeAttributesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/object-types/{ObjectTypeName}/attributes"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListObjectTypeAttributesResponse>(),
            ListObjectTypeAttributesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Object Type Attributes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListObjectTypeAttributesResponse"/> of <see cref="ListObjectTypeAttributesError"/> instance.</returns>
    /// <remarks>
    /// Fetch the possible attribute values given the attribute name.
    /// </remarks>
    public Task<ApiResult<ListObjectTypeAttributesResponse, ListObjectTypeAttributesError>> ListObjectTypeAttributesAsResult(ListObjectTypeAttributesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/object-types/{ObjectTypeName}/attributes"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
            ],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListObjectTypeAttributesResponse>(),
            ListObjectTypeAttributesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Table Attribute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDataTableAttributeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDataTableAttributeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates all properties for an attribute using all properties from CreateDataTableAttribute. There are no other granular update endpoints. It does not act as a patch operation - all properties must be provided. System managed attributes are not mutable by customers. Changing an attribute's validation does not invalidate existing values since validation only runs when values are created or updated.
    /// </remarks>
    public Task<UpdateDataTableAttributeResponse> UpdateDataTableAttribute(UpdateDataTableAttributeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/attributes/{AttributeName}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
                new TemplateParam("AttributeName", request.AttributeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDataTableAttributeResponse>(),
            UpdateDataTableAttributeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Table Attribute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDataTableAttributeResponse"/> of <see cref="UpdateDataTableAttributeError"/> instance.</returns>
    /// <remarks>
    /// Updates all properties for an attribute using all properties from CreateDataTableAttribute. There are no other granular update endpoints. It does not act as a patch operation - all properties must be provided. System managed attributes are not mutable by customers. Changing an attribute's validation does not invalidate existing values since validation only runs when values are created or updated.
    /// </remarks>
    public Task<ApiResult<UpdateDataTableAttributeResponse, UpdateDataTableAttributeError>> UpdateDataTableAttributeAsResult(UpdateDataTableAttributeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/data-tables/{InstanceId}/{DataTableId}/attributes/{AttributeName}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("DataTableId", request.DataTableId),
                new TemplateParam("AttributeName", request.AttributeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDataTableAttributeResponse>(),
            UpdateDataTableAttributeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Attribute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateInstanceAttributeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Updates the value for the specified attribute type.
    /// </remarks>
    public Task<string> UpdateInstanceAttribute(UpdateInstanceAttributeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/attribute/{AttributeType}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AttributeType", request.AttributeType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateInstanceAttributeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Attribute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateInstanceAttributeError"/> instance.</returns>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Updates the value for the specified attribute type.
    /// </remarks>
    public Task<ApiResult<string, UpdateInstanceAttributeError>> UpdateInstanceAttributeAsResult(UpdateInstanceAttributeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/instance/{InstanceId}/attribute/{AttributeType}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AttributeType", request.AttributeType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateInstanceAttributeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
