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
using AmazonConnect.Requests.RelatedItems;

namespace AmazonConnect.Api;

public sealed class RelatedItems
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RelatedItems(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Related Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRelatedItemResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRelatedItemError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a related item (comments, tasks, and contacts) and associates it with a case. There's a quota for the number of fields allowed in a Custom type related item. See Connect Customer Cases quotas. Use cases Following are examples of related items that you may want to associate with a case: Related contacts, such as calls, chats, emails tasks Comments, for agent notes SLAs, to capture target resolution goals Cases, to capture related Connect Customer Cases Files, such as policy documentation or customer-provided attachments Custom related items, which provide flexibility for you to define related items that such as bookings, orders, products, notices, and more Important things to know If you are associating a contact to a case by passing in Contact for a type, you must have DescribeContact permission on the ARN of the contact that you provide in content.contact.contactArn. A Related Item is a resource that is associated with a case. It may or may not have an external identifier linking it to an external resource (for example, a contactArn). All Related Items have their own internal identifier, the relatedItemArn. Examples of related items include comments and contacts. If you pr
    /// </remarks>
    public Task<CreateRelatedItemResponse> CreateRelatedItem(CreateRelatedItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/cases/{caseId}/related-items/"),
            [new TemplateParam("domainId", request.DomainId), new TemplateParam("caseId", request.CaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRelatedItemResponse>(),
            CreateRelatedItemError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Related Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRelatedItemResponse"/> of <see cref="CreateRelatedItemError"/> instance.</returns>
    /// <remarks>
    /// Creates a related item (comments, tasks, and contacts) and associates it with a case. There's a quota for the number of fields allowed in a Custom type related item. See Connect Customer Cases quotas. Use cases Following are examples of related items that you may want to associate with a case: Related contacts, such as calls, chats, emails tasks Comments, for agent notes SLAs, to capture target resolution goals Cases, to capture related Connect Customer Cases Files, such as policy documentation or customer-provided attachments Custom related items, which provide flexibility for you to define related items that such as bookings, orders, products, notices, and more Important things to know If you are associating a contact to a case by passing in Contact for a type, you must have DescribeContact permission on the ARN of the contact that you provide in content.contact.contactArn. A Related Item is a resource that is associated with a case. It may or may not have an external identifier linking it to an external resource (for example, a contactArn). All Related Items have their own internal identifier, the relatedItemArn. Examples of related items include comments and contacts. If you pr
    /// </remarks>
    public Task<ApiResult<CreateRelatedItemResponse, CreateRelatedItemError>> CreateRelatedItemAsResult(CreateRelatedItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/cases/{caseId}/related-items/"),
            [new TemplateParam("domainId", request.DomainId), new TemplateParam("caseId", request.CaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRelatedItemResponse>(),
            CreateRelatedItemError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Related Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRelatedItemError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the related item resource under a case. This API cannot be used on a FILE type related attachment. To delete this type of file, use the DeleteAttachedFile API If the case is the secondary case of a merge that is running, the request fails with a ConflictException. For more information, see StartMergeCases.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteRelatedItem(DeleteRelatedItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi(
                "/domains/{domainId}/cases/{caseId}/related-items/{relatedItemId}"),
            [
                new TemplateParam("domainId", request.DomainId),
                new TemplateParam("caseId", request.CaseId),
                new TemplateParam("relatedItemId", request.RelatedItemId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteRelatedItemError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Related Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteRelatedItemError"/> instance.</returns>
    /// <remarks>
    /// Deletes the related item resource under a case. This API cannot be used on a FILE type related attachment. To delete this type of file, use the DeleteAttachedFile API If the case is the secondary case of a merge that is running, the request fails with a ConflictException. For more information, see StartMergeCases.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteRelatedItemError>> DeleteRelatedItemAsResult(DeleteRelatedItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCaseRulesApi(
                "/domains/{domainId}/cases/{caseId}/related-items/{relatedItemId}"),
            [
                new TemplateParam("domainId", request.DomainId),
                new TemplateParam("caseId", request.CaseId),
                new TemplateParam("relatedItemId", request.RelatedItemId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteRelatedItemError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Related Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRelatedItemResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRelatedItemError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the content of a related item associated with a case. The following related item types are supported: Comment - Update the text content of an existing comment Custom - Update the fields of a custom related item. You can add, modify, and remove fields from a custom related item. There's a quota for the number of fields allowed in a Custom type related item. See Connect Customer Cases quotas. Important things to know When updating a Custom related item, all existing and new fields, and their associated values should be included in the request. Fields not included as part of this request will be removed. If you provide a value for performedBy.userArn, you must also have DescribeUser permission on the ARN of the user that you provide. System case fields cannot be used in a custom related item. If the case is the secondary case of a merge that is running, the request fails with a ConflictException. For more information, see StartMergeCases. Endpoints: See Connect Customer endpoints and quotas.
    /// </remarks>
    public Task<UpdateRelatedItemResponse> UpdateRelatedItem(UpdateRelatedItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi(
                "/domains/{domainId}/cases/{caseId}/related-items/{relatedItemId}"),
            [
                new TemplateParam("domainId", request.DomainId),
                new TemplateParam("caseId", request.CaseId),
                new TemplateParam("relatedItemId", request.RelatedItemId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRelatedItemResponse>(),
            UpdateRelatedItemError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Related Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateRelatedItemResponse"/> of <see cref="UpdateRelatedItemError"/> instance.</returns>
    /// <remarks>
    /// Updates the content of a related item associated with a case. The following related item types are supported: Comment - Update the text content of an existing comment Custom - Update the fields of a custom related item. You can add, modify, and remove fields from a custom related item. There's a quota for the number of fields allowed in a Custom type related item. See Connect Customer Cases quotas. Important things to know When updating a Custom related item, all existing and new fields, and their associated values should be included in the request. Fields not included as part of this request will be removed. If you provide a value for performedBy.userArn, you must also have DescribeUser permission on the ARN of the user that you provide. System case fields cannot be used in a custom related item. If the case is the secondary case of a merge that is running, the request fails with a ConflictException. For more information, see StartMergeCases. Endpoints: See Connect Customer endpoints and quotas.
    /// </remarks>
    public Task<ApiResult<UpdateRelatedItemResponse, UpdateRelatedItemError>> UpdateRelatedItemAsResult(UpdateRelatedItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCaseRulesApi(
                "/domains/{domainId}/cases/{caseId}/related-items/{relatedItemId}"),
            [
                new TemplateParam("domainId", request.DomainId),
                new TemplateParam("caseId", request.CaseId),
                new TemplateParam("relatedItemId", request.RelatedItemId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRelatedItemResponse>(),
            UpdateRelatedItemError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
