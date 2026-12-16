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
using AmazonConnect.Requests.AttachedFiles;

namespace AmazonConnect.Api;

public sealed class AttachedFiles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AttachedFiles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Attached File Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetAttachedFileMetadataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetAttachedFileMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows you to retrieve metadata about multiple attached files on an associated resource. Each attached file provided in the input list must be associated with the input AssociatedResourceArn.
    /// </remarks>
    public Task<BatchGetAttachedFileMetadataResponse> BatchGetAttachedFileMetadata(BatchGetAttachedFileMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attached-files/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("associatedResourceArn", request.AssociatedResourceArn)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetAttachedFileMetadataResponse>(),
            BatchGetAttachedFileMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Attached File Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetAttachedFileMetadataResponse"/> of <see cref="BatchGetAttachedFileMetadataError"/> instance.</returns>
    /// <remarks>
    /// Allows you to retrieve metadata about multiple attached files on an associated resource. Each attached file provided in the input list must be associated with the input AssociatedResourceArn.
    /// </remarks>
    public Task<ApiResult<BatchGetAttachedFileMetadataResponse, BatchGetAttachedFileMetadataError>> BatchGetAttachedFileMetadataAsResult(BatchGetAttachedFileMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attached-files/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("associatedResourceArn", request.AssociatedResourceArn)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetAttachedFileMetadataResponse>(),
            BatchGetAttachedFileMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Complete Attached File Upload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompleteAttachedFileUploadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows you to confirm that the attached file has been uploaded using the pre-signed URL provided in the StartAttachedFileUpload API.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CompleteAttachedFileUpload(CompleteAttachedFileUploadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attached-files/{InstanceId}/{FileId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("FileId", request.FileId)],
            [new Param("associatedResourceArn", request.AssociatedResourceArn)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CompleteAttachedFileUploadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Complete Attached File Upload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="CompleteAttachedFileUploadError"/> instance.</returns>
    /// <remarks>
    /// Allows you to confirm that the attached file has been uploaded using the pre-signed URL provided in the StartAttachedFileUpload API.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CompleteAttachedFileUploadError>> CompleteAttachedFileUploadAsResult(CompleteAttachedFileUploadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attached-files/{InstanceId}/{FileId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("FileId", request.FileId)],
            [new Param("associatedResourceArn", request.AssociatedResourceArn)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CompleteAttachedFileUploadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Attached File
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAttachedFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an attached file along with the underlying S3 Object. The attached file is permanently deleted if S3 bucket versioning is not enabled.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteAttachedFile(DeleteAttachedFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attached-files/{InstanceId}/{FileId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("FileId", request.FileId)],
            [new Param("associatedResourceArn", request.AssociatedResourceArn)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAttachedFileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Attached File
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteAttachedFileError"/> instance.</returns>
    /// <remarks>
    /// Deletes an attached file along with the underlying S3 Object. The attached file is permanently deleted if S3 bucket versioning is not enabled.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAttachedFileError>> DeleteAttachedFileAsResult(DeleteAttachedFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attached-files/{InstanceId}/{FileId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("FileId", request.FileId)],
            [new Param("associatedResourceArn", request.AssociatedResourceArn)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAttachedFileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Attached File
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAttachedFileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAttachedFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides a pre-signed URL for download of an approved attached file. This API also returns metadata about the attached file. It will only return a downloadURL if the status of the attached file is APPROVED.
    /// </remarks>
    public Task<GetAttachedFileResponse> GetAttachedFile(GetAttachedFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attached-files/{InstanceId}/{FileId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("FileId", request.FileId)],
            [
                new Param("associatedResourceArn", request.AssociatedResourceArn),
                new Param("urlExpiryInSeconds", request.UrlExpiryInSeconds),
                new Param("urlContentDisposition", request.UrlContentDisposition),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAttachedFileResponse>(),
            GetAttachedFileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Attached File
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAttachedFileResponse"/> of <see cref="GetAttachedFileError"/> instance.</returns>
    /// <remarks>
    /// Provides a pre-signed URL for download of an approved attached file. This API also returns metadata about the attached file. It will only return a downloadURL if the status of the attached file is APPROVED.
    /// </remarks>
    public Task<ApiResult<GetAttachedFileResponse, GetAttachedFileError>> GetAttachedFileAsResult(GetAttachedFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attached-files/{InstanceId}/{FileId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("FileId", request.FileId)],
            [
                new Param("associatedResourceArn", request.AssociatedResourceArn),
                new Param("urlExpiryInSeconds", request.UrlExpiryInSeconds),
                new Param("urlContentDisposition", request.UrlContentDisposition),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAttachedFileResponse>(),
            GetAttachedFileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Attached File Upload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartAttachedFileUploadResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartAttachedFileUploadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides a pre-signed Amazon S3 URL in response for uploading your content. You may only use this API to upload attachments to a Connect Customer Case, Connect Customer Email, or Connect Customer Task.
    /// </remarks>
    public Task<StartAttachedFileUploadResponse> StartAttachedFileUpload(StartAttachedFileUploadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attached-files/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("associatedResourceArn", request.AssociatedResourceArn)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartAttachedFileUploadResponse>(),
            StartAttachedFileUploadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Attached File Upload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartAttachedFileUploadResponse"/> of <see cref="StartAttachedFileUploadError"/> instance.</returns>
    /// <remarks>
    /// Provides a pre-signed Amazon S3 URL in response for uploading your content. You may only use this API to upload attachments to a Connect Customer Case, Connect Customer Email, or Connect Customer Task.
    /// </remarks>
    public Task<ApiResult<StartAttachedFileUploadResponse, StartAttachedFileUploadError>> StartAttachedFileUploadAsResult(StartAttachedFileUploadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attached-files/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("associatedResourceArn", request.AssociatedResourceArn)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartAttachedFileUploadResponse>(),
            StartAttachedFileUploadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
