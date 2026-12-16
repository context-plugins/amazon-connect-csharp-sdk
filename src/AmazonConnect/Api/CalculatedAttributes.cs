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
using AmazonConnect.Requests.CalculatedAttributes;

namespace AmazonConnect.Api;

public sealed class CalculatedAttributes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CalculatedAttributes(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Calculated Attribute Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCalculatedAttributeDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCalculatedAttributeDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new calculated attribute definition. After creation, new object data ingested into Customer Profiles will be included in the calculated attribute, which can be retrieved for a profile using the GetCalculatedAttributeForProfile API. Defining a calculated attribute makes it available for all profiles within a domain. Each calculated attribute can only reference one ObjectType and at most, two fields from that ObjectType.
    /// </remarks>
    public Task<CreateCalculatedAttributeDefinitionResponse> CreateCalculatedAttributeDefinition(CreateCalculatedAttributeDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/calculated-attributes/{CalculatedAttributeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("CalculatedAttributeName", request.CalculatedAttributeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCalculatedAttributeDefinitionResponse>(),
            CreateCalculatedAttributeDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Calculated Attribute Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateCalculatedAttributeDefinitionResponse"/> of <see cref="CreateCalculatedAttributeDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Creates a new calculated attribute definition. After creation, new object data ingested into Customer Profiles will be included in the calculated attribute, which can be retrieved for a profile using the GetCalculatedAttributeForProfile API. Defining a calculated attribute makes it available for all profiles within a domain. Each calculated attribute can only reference one ObjectType and at most, two fields from that ObjectType.
    /// </remarks>
    public Task<ApiResult<CreateCalculatedAttributeDefinitionResponse, CreateCalculatedAttributeDefinitionError>> CreateCalculatedAttributeDefinitionAsResult(CreateCalculatedAttributeDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/calculated-attributes/{CalculatedAttributeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("CalculatedAttributeName", request.CalculatedAttributeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCalculatedAttributeDefinitionResponse>(),
            CreateCalculatedAttributeDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Calculated Attribute Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCalculatedAttributeDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an existing calculated attribute definition. Note that deleting a default calculated attribute is possible, however once deleted, you will be unable to undo that action and will need to recreate it on your own using the CreateCalculatedAttributeDefinition API if you want it back.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteCalculatedAttributeDefinition(DeleteCalculatedAttributeDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/calculated-attributes/{CalculatedAttributeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("CalculatedAttributeName", request.CalculatedAttributeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteCalculatedAttributeDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Calculated Attribute Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteCalculatedAttributeDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Deletes an existing calculated attribute definition. Note that deleting a default calculated attribute is possible, however once deleted, you will be unable to undo that action and will need to recreate it on your own using the CreateCalculatedAttributeDefinition API if you want it back.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCalculatedAttributeDefinitionError>> DeleteCalculatedAttributeDefinitionAsResult(DeleteCalculatedAttributeDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/calculated-attributes/{CalculatedAttributeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("CalculatedAttributeName", request.CalculatedAttributeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteCalculatedAttributeDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Calculated Attribute Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCalculatedAttributeDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCalculatedAttributeDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides more information on a calculated attribute definition for Customer Profiles.
    /// </remarks>
    public Task<GetCalculatedAttributeDefinitionResponse> GetCalculatedAttributeDefinition(GetCalculatedAttributeDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/calculated-attributes/{CalculatedAttributeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("CalculatedAttributeName", request.CalculatedAttributeName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCalculatedAttributeDefinitionResponse>(),
            GetCalculatedAttributeDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Calculated Attribute Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCalculatedAttributeDefinitionResponse"/> of <see cref="GetCalculatedAttributeDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Provides more information on a calculated attribute definition for Customer Profiles.
    /// </remarks>
    public Task<ApiResult<GetCalculatedAttributeDefinitionResponse, GetCalculatedAttributeDefinitionError>> GetCalculatedAttributeDefinitionAsResult(GetCalculatedAttributeDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/calculated-attributes/{CalculatedAttributeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("CalculatedAttributeName", request.CalculatedAttributeName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCalculatedAttributeDefinitionResponse>(),
            GetCalculatedAttributeDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Calculated Attribute For Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCalculatedAttributeForProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCalculatedAttributeForProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a calculated attribute for a customer profile.
    /// </remarks>
    public Task<GetCalculatedAttributeForProfileResponse> GetCalculatedAttributeForProfile(GetCalculatedAttributeForProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary(
                "/domains/{DomainName}/profile/{ProfileId}/calculated-attributes/{CalculatedAttributeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ProfileId", request.ProfileId),
                new TemplateParam("CalculatedAttributeName", request.CalculatedAttributeName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCalculatedAttributeForProfileResponse>(),
            GetCalculatedAttributeForProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Calculated Attribute For Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCalculatedAttributeForProfileResponse"/> of <see cref="GetCalculatedAttributeForProfileError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a calculated attribute for a customer profile.
    /// </remarks>
    public Task<ApiResult<GetCalculatedAttributeForProfileResponse, GetCalculatedAttributeForProfileError>> GetCalculatedAttributeForProfileAsResult(GetCalculatedAttributeForProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary(
                "/domains/{DomainName}/profile/{ProfileId}/calculated-attributes/{CalculatedAttributeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ProfileId", request.ProfileId),
                new TemplateParam("CalculatedAttributeName", request.CalculatedAttributeName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCalculatedAttributeForProfileResponse>(),
            GetCalculatedAttributeForProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Calculated Attribute Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCalculatedAttributeDefinitionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCalculatedAttributeDefinitionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists calculated attribute definitions for Customer Profiles
    /// </remarks>
    public Task<ListCalculatedAttributeDefinitionsResponse> ListCalculatedAttributeDefinitions(ListCalculatedAttributeDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/calculated-attributes"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCalculatedAttributeDefinitionsResponse>(),
            ListCalculatedAttributeDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Calculated Attribute Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCalculatedAttributeDefinitionsResponse"/> of <see cref="ListCalculatedAttributeDefinitionsError"/> instance.</returns>
    /// <remarks>
    /// Lists calculated attribute definitions for Customer Profiles
    /// </remarks>
    public Task<ApiResult<ListCalculatedAttributeDefinitionsResponse, ListCalculatedAttributeDefinitionsError>> ListCalculatedAttributeDefinitionsAsResult(ListCalculatedAttributeDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/calculated-attributes"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCalculatedAttributeDefinitionsResponse>(),
            ListCalculatedAttributeDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Calculated Attributes For Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCalculatedAttributesForProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCalculatedAttributesForProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of calculated attributes for a customer profile.
    /// </remarks>
    public Task<ListCalculatedAttributesForProfileResponse> ListCalculatedAttributesForProfile(ListCalculatedAttributesForProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/profile/{ProfileId}/calculated-attributes"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("ProfileId", request.ProfileId)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCalculatedAttributesForProfileResponse>(),
            ListCalculatedAttributesForProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Calculated Attributes For Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCalculatedAttributesForProfileResponse"/> of <see cref="ListCalculatedAttributesForProfileError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a list of calculated attributes for a customer profile.
    /// </remarks>
    public Task<ApiResult<ListCalculatedAttributesForProfileResponse, ListCalculatedAttributesForProfileError>> ListCalculatedAttributesForProfileAsResult(ListCalculatedAttributesForProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/profile/{ProfileId}/calculated-attributes"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("ProfileId", request.ProfileId)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCalculatedAttributesForProfileResponse>(),
            ListCalculatedAttributesForProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Calculated Attribute Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateCalculatedAttributeDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCalculatedAttributeDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing calculated attribute definition. When updating the Conditions, note that increasing the date range of a calculated attribute will not trigger inclusion of historical data greater than the current date range.
    /// </remarks>
    public Task<UpdateCalculatedAttributeDefinitionResponse> UpdateCalculatedAttributeDefinition(UpdateCalculatedAttributeDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/calculated-attributes/{CalculatedAttributeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("CalculatedAttributeName", request.CalculatedAttributeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCalculatedAttributeDefinitionResponse>(),
            UpdateCalculatedAttributeDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Calculated Attribute Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateCalculatedAttributeDefinitionResponse"/> of <see cref="UpdateCalculatedAttributeDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing calculated attribute definition. When updating the Conditions, note that increasing the date range of a calculated attribute will not trigger inclusion of historical data greater than the current date range.
    /// </remarks>
    public Task<ApiResult<UpdateCalculatedAttributeDefinitionResponse, UpdateCalculatedAttributeDefinitionError>> UpdateCalculatedAttributeDefinitionAsResult(UpdateCalculatedAttributeDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/calculated-attributes/{CalculatedAttributeName}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("CalculatedAttributeName", request.CalculatedAttributeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCalculatedAttributeDefinitionResponse>(),
            UpdateCalculatedAttributeDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
