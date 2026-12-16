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
using AmazonConnect.Requests.Integrations;

namespace AmazonConnect.Api;

public sealed class Integrations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Integrations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Connect Instance Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConnectInstanceIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete the integration for the specified Amazon Connect instance.
    /// </remarks>
    public Task<string> DeleteConnectInstanceIntegration(DeleteConnectInstanceIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi(
                "/v2/connect-instance/{connectInstanceId}/integrations/delete"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DeleteConnectInstanceIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Connect Instance Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteConnectInstanceIntegrationError"/> instance.</returns>
    /// <remarks>
    /// Delete the integration for the specified Amazon Connect instance.
    /// </remarks>
    public Task<ApiResult<string, DeleteConnectInstanceIntegrationError>> DeleteConnectInstanceIntegrationAsResult(DeleteConnectInstanceIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi(
                "/v2/connect-instance/{connectInstanceId}/integrations/delete"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DeleteConnectInstanceIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteIntegrationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes an integration from a specific domain.
    /// </remarks>
    public Task<DeleteIntegrationResponse> DeleteIntegration(DeleteIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/integrations/delete"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteIntegrationResponse>(),
            DeleteIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteIntegrationResponse"/> of <see cref="DeleteIntegrationError"/> instance.</returns>
    /// <remarks>
    /// Removes an integration from a specific domain.
    /// </remarks>
    public Task<ApiResult<DeleteIntegrationResponse, DeleteIntegrationError>> DeleteIntegrationAsResult(DeleteIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/integrations/delete"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteIntegrationResponse>(),
            DeleteIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIntegrationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns an integration for a domain.
    /// </remarks>
    public Task<GetIntegrationResponse> GetIntegration(GetIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/integrations"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetIntegrationResponse>(),
            GetIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetIntegrationResponse"/> of <see cref="GetIntegrationError"/> instance.</returns>
    /// <remarks>
    /// Returns an integration for a domain.
    /// </remarks>
    public Task<ApiResult<GetIntegrationResponse, GetIntegrationError>> GetIntegrationAsResult(GetIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/integrations"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetIntegrationResponse>(),
            GetIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Account Integrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAccountIntegrationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAccountIntegrationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all of the integrations associated to a specific URI in the AWS account.
    /// </remarks>
    public Task<ListAccountIntegrationsResponse> ListAccountIntegrations(ListAccountIntegrationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/integrations"),
            [],
            [
                new Param("next-token", request.NextToken),
                new Param("max-results", request.MaxResults),
                new Param("include-hidden", request.IncludeHidden),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAccountIntegrationsResponse>(),
            ListAccountIntegrationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Account Integrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAccountIntegrationsResponse"/> of <see cref="ListAccountIntegrationsError"/> instance.</returns>
    /// <remarks>
    /// Lists all of the integrations associated to a specific URI in the AWS account.
    /// </remarks>
    public Task<ApiResult<ListAccountIntegrationsResponse, ListAccountIntegrationsError>> ListAccountIntegrationsAsResult(ListAccountIntegrationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/integrations"),
            [],
            [
                new Param("next-token", request.NextToken),
                new Param("max-results", request.MaxResults),
                new Param("include-hidden", request.IncludeHidden),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAccountIntegrationsResponse>(),
            ListAccountIntegrationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Connect Instance Integrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConnectInstanceIntegrationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConnectInstanceIntegrationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides summary information about the integration under the specified Connect instance.
    /// </remarks>
    public Task<ListConnectInstanceIntegrationsResponse> ListConnectInstanceIntegrations(ListConnectInstanceIntegrationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/integrations"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConnectInstanceIntegrationsResponse>(),
            ListConnectInstanceIntegrationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Connect Instance Integrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListConnectInstanceIntegrationsResponse"/> of <see cref="ListConnectInstanceIntegrationsError"/> instance.</returns>
    /// <remarks>
    /// Provides summary information about the integration under the specified Connect instance.
    /// </remarks>
    public Task<ApiResult<ListConnectInstanceIntegrationsResponse, ListConnectInstanceIntegrationsError>> ListConnectInstanceIntegrationsAsResult(ListConnectInstanceIntegrationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/integrations"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConnectInstanceIntegrationsResponse>(),
            ListConnectInstanceIntegrationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Integrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIntegrationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIntegrationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all of the integrations in your domain.
    /// </remarks>
    public Task<ListIntegrationsResponse> ListIntegrations(ListIntegrationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/integrations"),
            [new TemplateParam("DomainName", request.DomainName)],
            [
                new Param("next-token", request.NextToken),
                new Param("max-results", request.MaxResults),
                new Param("include-hidden", request.IncludeHidden),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIntegrationsResponse>(),
            ListIntegrationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Integrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListIntegrationsResponse"/> of <see cref="ListIntegrationsError"/> instance.</returns>
    /// <remarks>
    /// Lists all of the integrations in your domain.
    /// </remarks>
    public Task<ApiResult<ListIntegrationsResponse, ListIntegrationsError>> ListIntegrationsAsResult(ListIntegrationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/integrations"),
            [new TemplateParam("DomainName", request.DomainName)],
            [
                new Param("next-token", request.NextToken),
                new Param("max-results", request.MaxResults),
                new Param("include-hidden", request.IncludeHidden),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIntegrationsResponse>(),
            ListIntegrationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Connect Instance Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutConnectInstanceIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Put or update the integration for the specified Amazon Connect instance.
    /// </remarks>
    public Task<string> PutConnectInstanceIntegration(PutConnectInstanceIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/integrations"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            PutConnectInstanceIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Connect Instance Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="PutConnectInstanceIntegrationError"/> instance.</returns>
    /// <remarks>
    /// Put or update the integration for the specified Amazon Connect instance.
    /// </remarks>
    public Task<ApiResult<string, PutConnectInstanceIntegrationError>> PutConnectInstanceIntegrationAsResult(PutConnectInstanceIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/connect-instance/{connectInstanceId}/integrations"),
            [new TemplateParam("connectInstanceId", request.ConnectInstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            PutConnectInstanceIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutIntegrationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds an integration between the service and a third-party service, which includes Amazon AppFlow and Amazon Connect. An integration can belong to only one domain. To add or remove tags on an existing Integration, see TagResource / UntagResource.
    /// </remarks>
    public Task<PutIntegrationResponse> PutIntegration(PutIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/integrations"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutIntegrationResponse>(),
            PutIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PutIntegrationResponse"/> of <see cref="PutIntegrationError"/> instance.</returns>
    /// <remarks>
    /// Adds an integration between the service and a third-party service, which includes Amazon AppFlow and Amazon Connect. An integration can belong to only one domain. To add or remove tags on an existing Integration, see TagResource / UntagResource.
    /// </remarks>
    public Task<ApiResult<PutIntegrationResponse, PutIntegrationError>> PutIntegrationAsResult(PutIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/domains/{DomainName}/integrations"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutIntegrationResponse>(),
            PutIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
