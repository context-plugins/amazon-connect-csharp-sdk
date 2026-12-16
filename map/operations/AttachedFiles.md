<!-- Generated file — do not edit; regenerated with the SDK. -->

# AttachedFiles — operations

Accessor: `client.AttachedFiles` · Source: `src/AmazonConnect/Api/AttachedFiles.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetAttachedFileMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetAttachedFileMetadata(BatchGetAttachedFileMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `AssociatedResourceArn`
- **Query params (wire ← C#)**: `associatedResourceArn` ← `AssociatedResourceArn`
- **Returns**: `BatchGetAttachedFileMetadataResponse`
- **Result**: `Task<ApiResult<BatchGetAttachedFileMetadataResponse, BatchGetAttachedFileMetadataError>> BatchGetAttachedFileMetadataAsResult(BatchGetAttachedFileMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetAttachedFileMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetAttachedFileMetadataRequest` | `src/AmazonConnect/Requests/AttachedFiles/BatchGetAttachedFileMetadataRequest.cs` |
| `AttachedFilesRequest` | `src/AmazonConnect/Models/AttachedFilesRequest.cs` |
| `BatchGetAttachedFileMetadataResponse` | `src/AmazonConnect/Models/BatchGetAttachedFileMetadataResponse.cs` |
| `BatchGetAttachedFileMetadataError` | `src/AmazonConnect/Errors/BatchGetAttachedFileMetadataError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### CompleteAttachedFileUpload

- **Auth**: `options.Sigv4`
- **Signature**: `CompleteAttachedFileUpload(CompleteAttachedFileUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `FileId`, `AssociatedResourceArn`
- **Query params (wire ← C#)**: `associatedResourceArn` ← `AssociatedResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CompleteAttachedFileUploadError>> CompleteAttachedFileUploadAsResult(CompleteAttachedFileUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CompleteAttachedFileUploadError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompleteAttachedFileUploadRequest` | `src/AmazonConnect/Requests/AttachedFiles/CompleteAttachedFileUploadRequest.cs` |
| `CompleteAttachedFileUploadError` | `src/AmazonConnect/Errors/CompleteAttachedFileUploadError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteAttachedFile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAttachedFile(DeleteAttachedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `FileId`, `AssociatedResourceArn`
- **Query params (wire ← C#)**: `associatedResourceArn` ← `AssociatedResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAttachedFileError>> DeleteAttachedFileAsResult(DeleteAttachedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAttachedFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAttachedFileRequest` | `src/AmazonConnect/Requests/AttachedFiles/DeleteAttachedFileRequest.cs` |
| `DeleteAttachedFileError` | `src/AmazonConnect/Errors/DeleteAttachedFileError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetAttachedFile

- **Auth**: `options.Sigv4`
- **Signature**: `GetAttachedFile(GetAttachedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `FileId`, `AssociatedResourceArn`
- **Query params (wire ← C#)**: `associatedResourceArn` ← `AssociatedResourceArn`, `urlExpiryInSeconds` ← `UrlExpiryInSeconds`, `urlContentDisposition` ← `UrlContentDisposition`
- **Returns**: `GetAttachedFileResponse`
- **Result**: `Task<ApiResult<GetAttachedFileResponse, GetAttachedFileError>> GetAttachedFileAsResult(GetAttachedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAttachedFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAttachedFileRequest` | `src/AmazonConnect/Requests/AttachedFiles/GetAttachedFileRequest.cs` |
| `UrlContentDisposition` | `src/AmazonConnect/Models/Enums/UrlContentDisposition.cs` |
| `GetAttachedFileResponse` | `src/AmazonConnect/Models/GetAttachedFileResponse.cs` |
| `GetAttachedFileError` | `src/AmazonConnect/Errors/GetAttachedFileError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartAttachedFileUpload

- **Auth**: `options.Sigv4`
- **Signature**: `StartAttachedFileUpload(StartAttachedFileUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `AssociatedResourceArn`
- **Query params (wire ← C#)**: `associatedResourceArn` ← `AssociatedResourceArn`
- **Returns**: `StartAttachedFileUploadResponse`
- **Result**: `Task<ApiResult<StartAttachedFileUploadResponse, StartAttachedFileUploadError>> StartAttachedFileUploadAsResult(StartAttachedFileUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartAttachedFileUploadError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAttachedFileUploadRequest` | `src/AmazonConnect/Requests/AttachedFiles/StartAttachedFileUploadRequest.cs` |
| `AttachedFilesRequestStartAttachedFileUpload` | `src/AmazonConnect/Models/AttachedFilesRequestStartAttachedFileUpload.cs` |
| `StartAttachedFileUploadResponse` | `src/AmazonConnect/Models/StartAttachedFileUploadResponse.cs` |
| `StartAttachedFileUploadError` | `src/AmazonConnect/Errors/StartAttachedFileUploadError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

