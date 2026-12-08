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
using AmazonConnect.Requests.SecurityProfiles;

namespace AmazonConnect.Api;

public sealed class SecurityProfiles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SecurityProfiles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Security Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSecurityProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSecurityProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a security profile. For information about security profiles, see Security Profiles in the Connect Customer Administrator Guide. For a mapping of the API name and user interface name of the security profile permissions, see List of security profile permissions.
    /// </remarks>
    public Task<CreateSecurityProfileResponse> CreateSecurityProfile(CreateSecurityProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/security-profiles/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSecurityProfileResponse>(),
            CreateSecurityProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Security Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSecurityProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a security profile.
    /// </remarks>
    public Task<string> DeleteSecurityProfile(DeleteSecurityProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/security-profiles/{InstanceId}/{SecurityProfileId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("SecurityProfileId", request.SecurityProfileId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteSecurityProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Security Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeSecurityProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeSecurityProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets basic information about the security profile. For information about security profiles, see Security Profiles in the Connect Customer Administrator Guide. For a mapping of the API name and user interface name of the security profile permissions, see List of security profile permissions.
    /// </remarks>
    public Task<DescribeSecurityProfileResponse> DescribeSecurityProfile(DescribeSecurityProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/security-profiles/{InstanceId}/{SecurityProfileId}"),
            [
                new TemplateParam("SecurityProfileId", request.SecurityProfileId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeSecurityProfileResponse>(),
            DescribeSecurityProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Security Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSecurityProfilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSecurityProfiles2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides summary information about the security profiles for the specified Connect Customer instance. For more information about security profiles, see Security Profiles in the Connect Customer Administrator Guide. For a mapping of the API name and user interface name of the security profile permissions, see List of security profile permissions.
    /// </remarks>
    public Task<ListSecurityProfilesResponse> ListSecurityProfiles2(ListSecurityProfiles2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/security-profiles-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSecurityProfilesResponse>(),
            ListSecurityProfiles2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Security Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSecurityProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a security profile. For information about security profiles, see Security Profiles in the Connect Customer Administrator Guide. For a mapping of the API name and user interface name of the security profile permissions, see List of security profile permissions.
    /// </remarks>
    public Task<string> UpdateSecurityProfile(UpdateSecurityProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/security-profiles/{InstanceId}/{SecurityProfileId}"),
            [
                new TemplateParam("SecurityProfileId", request.SecurityProfileId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateSecurityProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update User Security Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateUserSecurityProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Assigns the specified security profiles to the specified user.
    /// </remarks>
    public Task<string> UpdateUserSecurityProfiles(UpdateUserSecurityProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users/{InstanceId}/{UserId}/security-profiles"),
            [new TemplateParam("UserId", request.UserId), new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateUserSecurityProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
