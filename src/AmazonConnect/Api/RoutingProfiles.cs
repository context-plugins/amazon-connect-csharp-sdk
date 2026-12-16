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
using AmazonConnect.Requests.RoutingProfiles;

namespace AmazonConnect.Api;

public sealed class RoutingProfiles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RoutingProfiles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Routing Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRoutingProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRoutingProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new routing profile.
    /// </remarks>
    public Task<CreateRoutingProfileResponse> CreateRoutingProfile(CreateRoutingProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-profiles/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRoutingProfileResponse>(),
            CreateRoutingProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Routing Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRoutingProfileResponse"/> of <see cref="CreateRoutingProfileError"/> instance.</returns>
    /// <remarks>
    /// Creates a new routing profile.
    /// </remarks>
    public Task<ApiResult<CreateRoutingProfileResponse, CreateRoutingProfileError>> CreateRoutingProfileAsResult(CreateRoutingProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/routing-profiles/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRoutingProfileResponse>(),
            CreateRoutingProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Routing Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRoutingProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a routing profile.
    /// </remarks>
    public Task<string> DeleteRoutingProfile(DeleteRoutingProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteRoutingProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Routing Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteRoutingProfileError"/> instance.</returns>
    /// <remarks>
    /// Deletes a routing profile.
    /// </remarks>
    public Task<ApiResult<string, DeleteRoutingProfileError>> DeleteRoutingProfileAsResult(DeleteRoutingProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteRoutingProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Routing Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeRoutingProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeRoutingProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the specified routing profile. DescribeRoutingProfile does not populate AssociatedQueueIds in its response. The example Response Syntax shown on this page is incorrect; we are working to update it. SearchRoutingProfiles does include AssociatedQueueIds.
    /// </remarks>
    public Task<DescribeRoutingProfileResponse> DescribeRoutingProfile(DescribeRoutingProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeRoutingProfileResponse>(),
            DescribeRoutingProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Routing Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeRoutingProfileResponse"/> of <see cref="DescribeRoutingProfileError"/> instance.</returns>
    /// <remarks>
    /// Describes the specified routing profile. DescribeRoutingProfile does not populate AssociatedQueueIds in its response. The example Response Syntax shown on this page is incorrect; we are working to update it. SearchRoutingProfiles does include AssociatedQueueIds.
    /// </remarks>
    public Task<ApiResult<DescribeRoutingProfileResponse, DescribeRoutingProfileError>> DescribeRoutingProfileAsResult(DescribeRoutingProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeRoutingProfileResponse>(),
            DescribeRoutingProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Routing Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRoutingProfilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRoutingProfiles2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides summary information about the routing profiles for the specified Connect Customer instance. For more information about routing profiles, see Routing Profiles and Create a Routing Profile in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ListRoutingProfilesResponse> ListRoutingProfiles2(ListRoutingProfiles2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-profiles-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRoutingProfilesResponse>(),
            ListRoutingProfiles2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Routing Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRoutingProfilesResponse"/> of <see cref="ListRoutingProfiles2Error"/> instance.</returns>
    /// <remarks>
    /// Provides summary information about the routing profiles for the specified Connect Customer instance. For more information about routing profiles, see Routing Profiles and Create a Routing Profile in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ApiResult<ListRoutingProfilesResponse, ListRoutingProfiles2Error>> ListRoutingProfiles2AsResult(ListRoutingProfiles2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/routing-profiles-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRoutingProfilesResponse>(),
            ListRoutingProfiles2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update User Routing Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateUserRoutingProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Assigns the specified routing profile to the specified user.
    /// </remarks>
    public Task<string> UpdateUserRoutingProfile(UpdateUserRoutingProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users/{InstanceId}/{UserId}/routing-profile"),
            [new TemplateParam("UserId", request.UserId), new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateUserRoutingProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update User Routing Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateUserRoutingProfileError"/> instance.</returns>
    /// <remarks>
    /// Assigns the specified routing profile to the specified user.
    /// </remarks>
    public Task<ApiResult<string, UpdateUserRoutingProfileError>> UpdateUserRoutingProfileAsResult(UpdateUserRoutingProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/users/{InstanceId}/{UserId}/routing-profile"),
            [new TemplateParam("UserId", request.UserId), new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateUserRoutingProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
