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
using AmazonConnect.Requests.UserHierarchyGroups;

namespace AmazonConnect.Api;

public sealed class UserHierarchyGroups
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal UserHierarchyGroups(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create User Hierarchy Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateUserHierarchyGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateUserHierarchyGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new user hierarchy group.
    /// </remarks>
    public Task<CreateUserHierarchyGroupResponse> CreateUserHierarchyGroup(CreateUserHierarchyGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/user-hierarchy-groups/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateUserHierarchyGroupResponse>(),
            CreateUserHierarchyGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create User Hierarchy Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateUserHierarchyGroupResponse"/> of <see cref="CreateUserHierarchyGroupError"/> instance.</returns>
    /// <remarks>
    /// Creates a new user hierarchy group.
    /// </remarks>
    public Task<ApiResult<CreateUserHierarchyGroupResponse, CreateUserHierarchyGroupError>> CreateUserHierarchyGroupAsResult(CreateUserHierarchyGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/user-hierarchy-groups/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateUserHierarchyGroupResponse>(),
            CreateUserHierarchyGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete User Hierarchy Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteUserHierarchyGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an existing user hierarchy group. It must not be associated with any agents or have any active child groups.
    /// </remarks>
    public Task<string> DeleteUserHierarchyGroup(DeleteUserHierarchyGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/user-hierarchy-groups/{InstanceId}/{HierarchyGroupId}"),
            [
                new TemplateParam("HierarchyGroupId", request.HierarchyGroupId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteUserHierarchyGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete User Hierarchy Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteUserHierarchyGroupError"/> instance.</returns>
    /// <remarks>
    /// Deletes an existing user hierarchy group. It must not be associated with any agents or have any active child groups.
    /// </remarks>
    public Task<ApiResult<string, DeleteUserHierarchyGroupError>> DeleteUserHierarchyGroupAsResult(DeleteUserHierarchyGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/user-hierarchy-groups/{InstanceId}/{HierarchyGroupId}"),
            [
                new TemplateParam("HierarchyGroupId", request.HierarchyGroupId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteUserHierarchyGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe User Hierarchy Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeUserHierarchyGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeUserHierarchyGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the specified hierarchy group.
    /// </remarks>
    public Task<DescribeUserHierarchyGroupResponse> DescribeUserHierarchyGroup(DescribeUserHierarchyGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/user-hierarchy-groups/{InstanceId}/{HierarchyGroupId}"),
            [
                new TemplateParam("HierarchyGroupId", request.HierarchyGroupId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeUserHierarchyGroupResponse>(),
            DescribeUserHierarchyGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe User Hierarchy Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeUserHierarchyGroupResponse"/> of <see cref="DescribeUserHierarchyGroupError"/> instance.</returns>
    /// <remarks>
    /// Describes the specified hierarchy group.
    /// </remarks>
    public Task<ApiResult<DescribeUserHierarchyGroupResponse, DescribeUserHierarchyGroupError>> DescribeUserHierarchyGroupAsResult(DescribeUserHierarchyGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/user-hierarchy-groups/{InstanceId}/{HierarchyGroupId}"),
            [
                new TemplateParam("HierarchyGroupId", request.HierarchyGroupId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeUserHierarchyGroupResponse>(),
            DescribeUserHierarchyGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
