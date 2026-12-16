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
using AmazonConnect.Requests.ContactFlows;

namespace AmazonConnect.Api;

public sealed class ContactFlows
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ContactFlows(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Phone Number Contact Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociatePhoneNumberContactFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a flow with a phone number claimed to your Connect Customer instance. If the number is claimed to a traffic distribution group, and you are calling this API using an instance in the Amazon Web Services Region where the traffic distribution group was created, you can use either a full phone number ARN or UUID value for the PhoneNumberId URI request parameter. However, if the number is claimed to a traffic distribution group and you are calling this API using an instance in the alternate Amazon Web Services Region associated with the traffic distribution group, you must provide a full phone number ARN. If a UUID is provided in this scenario, you will receive a ResourceNotFoundException.
    /// </remarks>
    public Task<string> AssociatePhoneNumberContactFlow(AssociatePhoneNumberContactFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/phone-number/{PhoneNumberId}/contact-flow"),
            [new TemplateParam("PhoneNumberId", request.PhoneNumberId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociatePhoneNumberContactFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Phone Number Contact Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="AssociatePhoneNumberContactFlowError"/> instance.</returns>
    /// <remarks>
    /// Associates a flow with a phone number claimed to your Connect Customer instance. If the number is claimed to a traffic distribution group, and you are calling this API using an instance in the Amazon Web Services Region where the traffic distribution group was created, you can use either a full phone number ARN or UUID value for the PhoneNumberId URI request parameter. However, if the number is claimed to a traffic distribution group and you are calling this API using an instance in the alternate Amazon Web Services Region associated with the traffic distribution group, you must provide a full phone number ARN. If a UUID is provided in this scenario, you will receive a ResourceNotFoundException.
    /// </remarks>
    public Task<ApiResult<string, AssociatePhoneNumberContactFlowError>> AssociatePhoneNumberContactFlowAsResult(AssociatePhoneNumberContactFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/phone-number/{PhoneNumberId}/contact-flow"),
            [new TemplateParam("PhoneNumberId", request.PhoneNumberId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociatePhoneNumberContactFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Contact Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateContactFlowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateContactFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a flow for the specified Connect Customer instance. You can also create and update flows using the Connect Customer Flow language.
    /// </remarks>
    public Task<CreateContactFlowResponse> CreateContactFlow(CreateContactFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flows/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateContactFlowResponse>(),
            CreateContactFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Contact Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateContactFlowResponse"/> of <see cref="CreateContactFlowError"/> instance.</returns>
    /// <remarks>
    /// Creates a flow for the specified Connect Customer instance. You can also create and update flows using the Connect Customer Flow language.
    /// </remarks>
    public Task<ApiResult<CreateContactFlowResponse, CreateContactFlowError>> CreateContactFlowAsResult(CreateContactFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flows/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateContactFlowResponse>(),
            CreateContactFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Contact Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteContactFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a flow for the specified Connect Customer instance.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteContactFlow(DeleteContactFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteContactFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Contact Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteContactFlowError"/> instance.</returns>
    /// <remarks>
    /// Deletes a flow for the specified Connect Customer instance.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteContactFlowError>> DeleteContactFlowAsResult(DeleteContactFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteContactFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Contact Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeContactFlowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeContactFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the specified flow. You can also create and update flows using the Connect Customer Flow language. Use the $SAVED alias in the request to describe the SAVED content of a Flow. For example, arn:aws:.../contact-flow/{id}:$SAVED. After a flow is published, $SAVED needs to be supplied to view saved content that has not been published. Use arn:aws:.../contact-flow/{id}:{version} to retrieve the content of a specific flow version. In the response, Status indicates the flow status as either SAVED or PUBLISHED. The PUBLISHED status will initiate validation on the content. SAVED does not initiate validation of the content. SAVED | PUBLISHED
    /// </remarks>
    public Task<DescribeContactFlowResponse> DescribeContactFlow(DescribeContactFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeContactFlowResponse>(),
            DescribeContactFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Contact Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeContactFlowResponse"/> of <see cref="DescribeContactFlowError"/> instance.</returns>
    /// <remarks>
    /// Describes the specified flow. You can also create and update flows using the Connect Customer Flow language. Use the $SAVED alias in the request to describe the SAVED content of a Flow. For example, arn:aws:.../contact-flow/{id}:$SAVED. After a flow is published, $SAVED needs to be supplied to view saved content that has not been published. Use arn:aws:.../contact-flow/{id}:{version} to retrieve the content of a specific flow version. In the response, Status indicates the flow status as either SAVED or PUBLISHED. The PUBLISHED status will initiate validation on the content. SAVED does not initiate validation of the content. SAVED | PUBLISHED
    /// </remarks>
    public Task<ApiResult<DescribeContactFlowResponse, DescribeContactFlowError>> DescribeContactFlowAsResult(DescribeContactFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeContactFlowResponse>(),
            DescribeContactFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Phone Number Contact Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociatePhoneNumberContactFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the flow association from a phone number claimed to your Connect Customer instance. If the number is claimed to a traffic distribution group, and you are calling this API using an instance in the Amazon Web Services Region where the traffic distribution group was created, you can use either a full phone number ARN or UUID value for the PhoneNumberId URI request parameter. However, if the number is claimed to a traffic distribution group and you are calling this API using an instance in the alternate Amazon Web Services Region associated with the traffic distribution group, you must provide a full phone number ARN. If a UUID is provided in this scenario, you will receive a ResourceNotFoundException.
    /// </remarks>
    public Task<string> DisassociatePhoneNumberContactFlow(DisassociatePhoneNumberContactFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/phone-number/{PhoneNumberId}/contact-flow"),
            [new TemplateParam("PhoneNumberId", request.PhoneNumberId)],
            [new Param("instanceId", request.InstanceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DisassociatePhoneNumberContactFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Phone Number Contact Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DisassociatePhoneNumberContactFlowError"/> instance.</returns>
    /// <remarks>
    /// Removes the flow association from a phone number claimed to your Connect Customer instance. If the number is claimed to a traffic distribution group, and you are calling this API using an instance in the Amazon Web Services Region where the traffic distribution group was created, you can use either a full phone number ARN or UUID value for the PhoneNumberId URI request parameter. However, if the number is claimed to a traffic distribution group and you are calling this API using an instance in the alternate Amazon Web Services Region associated with the traffic distribution group, you must provide a full phone number ARN. If a UUID is provided in this scenario, you will receive a ResourceNotFoundException.
    /// </remarks>
    public Task<ApiResult<string, DisassociatePhoneNumberContactFlowError>> DisassociatePhoneNumberContactFlowAsResult(DisassociatePhoneNumberContactFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/phone-number/{PhoneNumberId}/contact-flow"),
            [new TemplateParam("PhoneNumberId", request.PhoneNumberId)],
            [new Param("instanceId", request.InstanceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DisassociatePhoneNumberContactFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contact Flows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListContactFlowsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListContactFlowsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides information about the flows for the specified Connect Customer instance. You can also create and update flows using the Connect Customer Flow language. For more information about flows, see Flows in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ListContactFlowsResponse> ListContactFlows(ListContactFlowsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flows-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("contactFlowTypes", request.ContactFlowTypes),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListContactFlowsResponse>(),
            ListContactFlowsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contact Flows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListContactFlowsResponse"/> of <see cref="ListContactFlowsError"/> instance.</returns>
    /// <remarks>
    /// Provides information about the flows for the specified Connect Customer instance. You can also create and update flows using the Connect Customer Flow language. For more information about flows, see Flows in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ApiResult<ListContactFlowsResponse, ListContactFlowsError>> ListContactFlowsAsResult(ListContactFlowsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/contact-flows-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("contactFlowTypes", request.ContactFlowTypes),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListContactFlowsResponse>(),
            ListContactFlowsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
