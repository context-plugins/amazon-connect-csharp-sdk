using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonConnect.Core;
using AmazonConnect.Core.Exceptions;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Core.Request;
using AmazonConnect.Core.Response;
using AmazonConnect.Errors;
using AmazonConnect.Models;
using AmazonConnect.Requests.Notifications;

namespace AmazonConnect.Api;

public sealed class Notifications
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Notifications(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Notification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateNotificationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateNotificationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new notification to be delivered to specified recipients. Notifications can include localized content with links, and an optional expiration time. Recipients can be specified as individual user ARNs or instance ARNs to target all users in an instance.
    /// </remarks>
    public Task<CreateNotificationResponse> CreateNotification(CreateNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/notifications/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateNotificationResponse>(),
            CreateNotificationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Notification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateNotificationResponse"/> of <see cref="CreateNotificationError"/> instance.</returns>
    /// <remarks>
    /// Creates a new notification to be delivered to specified recipients. Notifications can include localized content with links, and an optional expiration time. Recipients can be specified as individual user ARNs or instance ARNs to target all users in an instance.
    /// </remarks>
    public Task<ApiResult<CreateNotificationResponse, CreateNotificationError>> CreateNotificationAsResult(CreateNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/notifications/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateNotificationResponse>(),
            CreateNotificationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Notification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteNotificationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a notification. Once deleted, the notification is no longer visible to all users and cannot be managed through the Admin Website or APIs.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteNotification(DeleteNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/notifications/{InstanceId}/{NotificationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("NotificationId", request.NotificationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteNotificationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Notification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteNotificationError"/> instance.</returns>
    /// <remarks>
    /// Deletes a notification. Once deleted, the notification is no longer visible to all users and cannot be managed through the Admin Website or APIs.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteNotificationError>> DeleteNotificationAsResult(DeleteNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/notifications/{InstanceId}/{NotificationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("NotificationId", request.NotificationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteNotificationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Notification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeNotificationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeNotificationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about a specific notification, including its content, priority, recipients, and metadata.
    /// </remarks>
    public Task<DescribeNotificationResponse> DescribeNotification(DescribeNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/notifications/{InstanceId}/{NotificationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("NotificationId", request.NotificationId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeNotificationResponse>(),
            DescribeNotificationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Notification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeNotificationResponse"/> of <see cref="DescribeNotificationError"/> instance.</returns>
    /// <remarks>
    /// Retrieves detailed information about a specific notification, including its content, priority, recipients, and metadata.
    /// </remarks>
    public Task<ApiResult<DescribeNotificationResponse, DescribeNotificationError>> DescribeNotificationAsResult(DescribeNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/notifications/{InstanceId}/{NotificationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("NotificationId", request.NotificationId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeNotificationResponse>(),
            DescribeNotificationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Notifications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNotificationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNotificationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of all notifications in the Amazon Connect instance.
    /// </remarks>
    public Task<ListNotificationsResponse> ListNotifications(ListNotificationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/notifications/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNotificationsResponse>(),
            ListNotificationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Notifications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNotificationsResponse"/> of <see cref="ListNotificationsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of all notifications in the Amazon Connect instance.
    /// </remarks>
    public Task<ApiResult<ListNotificationsResponse, ListNotificationsError>> ListNotificationsAsResult(ListNotificationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/notifications/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNotificationsResponse>(),
            ListNotificationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List User Notifications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListUserNotificationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListUserNotificationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of notifications for a specific user, including the notification status for that user.
    /// </remarks>
    public Task<ListUserNotificationsResponse> ListUserNotifications(ListUserNotificationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users/{InstanceId}/{UserId}/notifications"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("UserId", request.UserId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListUserNotificationsResponse>(),
            ListUserNotificationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List User Notifications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListUserNotificationsResponse"/> of <see cref="ListUserNotificationsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of notifications for a specific user, including the notification status for that user.
    /// </remarks>
    public Task<ApiResult<ListUserNotificationsResponse, ListUserNotificationsError>> ListUserNotificationsAsResult(ListUserNotificationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/users/{InstanceId}/{UserId}/notifications"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("UserId", request.UserId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListUserNotificationsResponse>(),
            ListUserNotificationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Notification Content
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateNotificationContentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the localized content of an existing notification. This operation applies to all users for whom the notification was sent.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateNotificationContent(UpdateNotificationContentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/notifications/{InstanceId}/{NotificationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("NotificationId", request.NotificationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateNotificationContentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Notification Content
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateNotificationContentError"/> instance.</returns>
    /// <remarks>
    /// Updates the localized content of an existing notification. This operation applies to all users for whom the notification was sent.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateNotificationContentError>> UpdateNotificationContentAsResult(UpdateNotificationContentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/notifications/{InstanceId}/{NotificationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("NotificationId", request.NotificationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateNotificationContentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update User Notification Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateUserNotificationStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the status of a notification for a specific user, such as marking it as read or hidden. Users can only update notification status for notifications that have been sent to them. READ status deprioritizes the notification and greys it out, while HIDDEN status removes it from the notification widget.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateUserNotificationStatus(UpdateUserNotificationStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users/{InstanceId}/{UserId}/notifications/{NotificationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("NotificationId", request.NotificationId),
                new TemplateParam("UserId", request.UserId),
            ],
            [],
            [
                new HeaderParam("x-amz-last-modified-time", request.XAmzLastModifiedTime?.ToIso8601()),
                new HeaderParam("x-amz-last-modified-region", request.XAmzLastModifiedRegion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateUserNotificationStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update User Notification Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateUserNotificationStatusError"/> instance.</returns>
    /// <remarks>
    /// Updates the status of a notification for a specific user, such as marking it as read or hidden. Users can only update notification status for notifications that have been sent to them. READ status deprioritizes the notification and greys it out, while HIDDEN status removes it from the notification widget.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateUserNotificationStatusError>> UpdateUserNotificationStatusAsResult(UpdateUserNotificationStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/users/{InstanceId}/{UserId}/notifications/{NotificationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("NotificationId", request.NotificationId),
                new TemplateParam("UserId", request.UserId),
            ],
            [],
            [
                new HeaderParam("x-amz-last-modified-time", request.XAmzLastModifiedTime?.ToIso8601()),
                new HeaderParam("x-amz-last-modified-region", request.XAmzLastModifiedRegion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateUserNotificationStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
