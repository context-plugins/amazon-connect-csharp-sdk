<!-- Generated file — do not edit; regenerated with the SDK. -->

# Metadata — operations

Accessor: `client.Metadata` · Source: `src/AmazonConnect/Api/Metadata.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### UpdateContactFlowMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContactFlowMetadata(UpdateContactFlowMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateContactFlowMetadataError>> UpdateContactFlowMetadataAsResult(UpdateContactFlowMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContactFlowMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactFlowMetadataRequest` | `src/AmazonConnect/Requests/Metadata/UpdateContactFlowMetadataRequest.cs` |
| `ContactFlowsMetadataRequest` | `src/AmazonConnect/Models/ContactFlowsMetadataRequest.cs` |
| `UpdateContactFlowMetadataError` | `src/AmazonConnect/Errors/UpdateContactFlowMetadataError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateContactFlowModuleMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContactFlowModuleMetadata(UpdateContactFlowModuleMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowModuleId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateContactFlowModuleMetadataError>> UpdateContactFlowModuleMetadataAsResult(UpdateContactFlowModuleMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContactFlowModuleMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactFlowModuleMetadataRequest` | `src/AmazonConnect/Requests/Metadata/UpdateContactFlowModuleMetadataRequest.cs` |
| `ContactFlowModulesMetadataRequest` | `src/AmazonConnect/Models/ContactFlowModulesMetadataRequest.cs` |
| `UpdateContactFlowModuleMetadataError` | `src/AmazonConnect/Errors/UpdateContactFlowModuleMetadataError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateMetricMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMetricMetadata(UpdateMetricMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `MetricId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateMetricMetadataError>> UpdateMetricMetadataAsResult(UpdateMetricMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMetricMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMetricMetadataRequest` | `src/AmazonConnect/Requests/Metadata/UpdateMetricMetadataRequest.cs` |
| `MetricsDefinitionsMetadataRequest` | `src/AmazonConnect/Models/MetricsDefinitionsMetadataRequest.cs` |
| `UpdateMetricMetadataError` | `src/AmazonConnect/Errors/UpdateMetricMetadataError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdatePhoneNumberMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePhoneNumberMetadata(UpdatePhoneNumberMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumberId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdatePhoneNumberMetadataError>> UpdatePhoneNumberMetadataAsResult(UpdatePhoneNumberMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePhoneNumberMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePhoneNumberMetadataRequest` | `src/AmazonConnect/Requests/Metadata/UpdatePhoneNumberMetadataRequest.cs` |
| `PhoneNumberMetadataRequest` | `src/AmazonConnect/Models/PhoneNumberMetadataRequest.cs` |
| `UpdatePhoneNumberMetadataError` | `src/AmazonConnect/Errors/UpdatePhoneNumberMetadataError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateViewMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateViewMetadata(UpdateViewMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ViewId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateViewMetadataError>> UpdateViewMetadataAsResult(UpdateViewMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateViewMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateViewMetadataRequest` | `src/AmazonConnect/Requests/Metadata/UpdateViewMetadataRequest.cs` |
| `ViewsMetadataRequest` | `src/AmazonConnect/Models/ViewsMetadataRequest.cs` |
| `UpdateViewMetadataError` | `src/AmazonConnect/Errors/UpdateViewMetadataError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `TooManyRequestsException` | `src/AmazonConnect/Models/TooManyRequestsException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateWorkspaceMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWorkspaceMetadata(UpdateWorkspaceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `WorkspaceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateWorkspaceMetadataError>> UpdateWorkspaceMetadataAsResult(UpdateWorkspaceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWorkspaceMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkspaceMetadataRequest` | `src/AmazonConnect/Requests/Metadata/UpdateWorkspaceMetadataRequest.cs` |
| `WorkspacesMetadataRequest` | `src/AmazonConnect/Models/WorkspacesMetadataRequest.cs` |
| `UpdateWorkspaceMetadataError` | `src/AmazonConnect/Errors/UpdateWorkspaceMetadataError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

