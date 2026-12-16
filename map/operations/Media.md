<!-- Generated file — do not edit; regenerated with the SDK. -->

# Media — operations

Accessor: `client.Media` · Source: `src/AmazonConnect/Api/Media.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteWorkspaceMedia

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWorkspaceMedia(DeleteWorkspaceMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `WorkspaceId`, `MediaType`
- **Query params (wire ← C#)**: `mediaType` ← `MediaType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteWorkspaceMediaError>> DeleteWorkspaceMediaAsResult(DeleteWorkspaceMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWorkspaceMediaError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWorkspaceMediaRequest` | `src/AmazonConnect/Requests/Media/DeleteWorkspaceMediaRequest.cs` |
| `MediaType` | `src/AmazonConnect/Models/Enums/MediaType.cs` |
| `DeleteWorkspaceMediaError` | `src/AmazonConnect/Errors/DeleteWorkspaceMediaError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ImportWorkspaceMedia

- **Auth**: `options.Sigv4`
- **Signature**: `ImportWorkspaceMedia(ImportWorkspaceMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `WorkspaceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ImportWorkspaceMediaError>> ImportWorkspaceMediaAsResult(ImportWorkspaceMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ImportWorkspaceMediaError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportWorkspaceMediaRequest` | `src/AmazonConnect/Requests/Media/ImportWorkspaceMediaRequest.cs` |
| `WorkspacesMediaRequest` | `src/AmazonConnect/Models/WorkspacesMediaRequest.cs` |
| `ImportWorkspaceMediaError` | `src/AmazonConnect/Errors/ImportWorkspaceMediaError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListWorkspaceMedia

- **Auth**: `options.Sigv4`
- **Signature**: `ListWorkspaceMedia(ListWorkspaceMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `WorkspaceId`
- **Returns**: `ListWorkspaceMediaResponse`
- **Result**: `Task<ApiResult<ListWorkspaceMediaResponse, ListWorkspaceMediaError>> ListWorkspaceMediaAsResult(ListWorkspaceMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWorkspaceMediaError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWorkspaceMediaRequest` | `src/AmazonConnect/Requests/Media/ListWorkspaceMediaRequest.cs` |
| `ListWorkspaceMediaResponse` | `src/AmazonConnect/Models/ListWorkspaceMediaResponse.cs` |
| `ListWorkspaceMediaError` | `src/AmazonConnect/Errors/ListWorkspaceMediaError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

