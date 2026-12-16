<!-- Generated file — do not edit; regenerated with the SDK. -->

# VersionApi — operations

Accessor: `client.VersionApi` · Source: `src/AmazonConnect/Api/VersionApi.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateContactFlowModuleVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateContactFlowModuleVersion(CreateContactFlowModuleVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowModuleId`
- **Returns**: `CreateContactFlowModuleVersionResponse`
- **Result**: `Task<ApiResult<CreateContactFlowModuleVersionResponse, CreateContactFlowModuleVersionError>> CreateContactFlowModuleVersionAsResult(CreateContactFlowModuleVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateContactFlowModuleVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContactFlowModuleVersionRequest` | `src/AmazonConnect/Requests/VersionApi/CreateContactFlowModuleVersionRequest.cs` |
| `ContactFlowModulesVersionRequest` | `src/AmazonConnect/Models/ContactFlowModulesVersionRequest.cs` |
| `CreateContactFlowModuleVersionResponse` | `src/AmazonConnect/Models/CreateContactFlowModuleVersionResponse.cs` |
| `CreateContactFlowModuleVersionError` | `src/AmazonConnect/Errors/CreateContactFlowModuleVersionError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### CreateContactFlowVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateContactFlowVersion(CreateContactFlowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowId`
- **Returns**: `CreateContactFlowVersionResponse`
- **Result**: `Task<ApiResult<CreateContactFlowVersionResponse, CreateContactFlowVersionError>> CreateContactFlowVersionAsResult(CreateContactFlowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateContactFlowVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContactFlowVersionRequest` | `src/AmazonConnect/Requests/VersionApi/CreateContactFlowVersionRequest.cs` |
| `ContactFlowsVersionRequest` | `src/AmazonConnect/Models/ContactFlowsVersionRequest.cs` |
| `CreateContactFlowVersionResponse` | `src/AmazonConnect/Models/CreateContactFlowVersionResponse.cs` |
| `CreateContactFlowVersionError` | `src/AmazonConnect/Errors/CreateContactFlowVersionError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### CreateViewVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateViewVersion(CreateViewVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ViewId`
- **Returns**: `CreateViewVersionResponse`
- **Result**: `Task<ApiResult<CreateViewVersionResponse, CreateViewVersionError>> CreateViewVersionAsResult(CreateViewVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateViewVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateViewVersionRequest` | `src/AmazonConnect/Requests/VersionApi/CreateViewVersionRequest.cs` |
| `ViewsVersionsRequest` | `src/AmazonConnect/Models/ViewsVersionsRequest.cs` |
| `CreateViewVersionResponse` | `src/AmazonConnect/Models/CreateViewVersionResponse.cs` |
| `CreateViewVersionError` | `src/AmazonConnect/Errors/CreateViewVersionError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonConnect/Models/ResourceInUseException.cs` |
| `TooManyRequestsException` | `src/AmazonConnect/Models/TooManyRequestsException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteContactFlowModuleVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteContactFlowModuleVersion(DeleteContactFlowModuleVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowModuleId`, `ContactFlowModuleVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteContactFlowModuleVersionError>> DeleteContactFlowModuleVersionAsResult(DeleteContactFlowModuleVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteContactFlowModuleVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactFlowModuleVersionRequest` | `src/AmazonConnect/Requests/VersionApi/DeleteContactFlowModuleVersionRequest.cs` |
| `DeleteContactFlowModuleVersionError` | `src/AmazonConnect/Errors/DeleteContactFlowModuleVersionError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteContactFlowVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteContactFlowVersion(DeleteContactFlowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowId`, `ContactFlowVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteContactFlowVersionError>> DeleteContactFlowVersionAsResult(DeleteContactFlowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteContactFlowVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactFlowVersionRequest` | `src/AmazonConnect/Requests/VersionApi/DeleteContactFlowVersionRequest.cs` |
| `DeleteContactFlowVersionError` | `src/AmazonConnect/Errors/DeleteContactFlowVersionError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteViewVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteViewVersion(DeleteViewVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ViewId`, `ViewVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteViewVersionError>> DeleteViewVersionAsResult(DeleteViewVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteViewVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteViewVersionRequest` | `src/AmazonConnect/Requests/VersionApi/DeleteViewVersionRequest.cs` |
| `DeleteViewVersionError` | `src/AmazonConnect/Errors/DeleteViewVersionError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonConnect/Models/ResourceInUseException.cs` |
| `TooManyRequestsException` | `src/AmazonConnect/Models/TooManyRequestsException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListContactFlowModuleVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListContactFlowModuleVersions(ListContactFlowModuleVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowModuleId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListContactFlowModuleVersionsResponse`
- **Result**: `Task<ApiResult<ListContactFlowModuleVersionsResponse, ListContactFlowModuleVersionsError>> ListContactFlowModuleVersionsAsResult(ListContactFlowModuleVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListContactFlowModuleVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactFlowModuleVersionsRequest` | `src/AmazonConnect/Requests/VersionApi/ListContactFlowModuleVersionsRequest.cs` |
| `ListContactFlowModuleVersionsResponse` | `src/AmazonConnect/Models/ListContactFlowModuleVersionsResponse.cs` |
| `ListContactFlowModuleVersionsError` | `src/AmazonConnect/Errors/ListContactFlowModuleVersionsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListContactFlowVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListContactFlowVersions(ListContactFlowVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListContactFlowVersionsResponse`
- **Result**: `Task<ApiResult<ListContactFlowVersionsResponse, ListContactFlowVersionsError>> ListContactFlowVersionsAsResult(ListContactFlowVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListContactFlowVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactFlowVersionsRequest` | `src/AmazonConnect/Requests/VersionApi/ListContactFlowVersionsRequest.cs` |
| `ListContactFlowVersionsResponse` | `src/AmazonConnect/Models/ListContactFlowVersionsResponse.cs` |
| `ListContactFlowVersionsError` | `src/AmazonConnect/Errors/ListContactFlowVersionsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListEvaluationFormVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListEvaluationFormVersions(ListEvaluationFormVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EvaluationFormId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListEvaluationFormVersionsResponse`
- **Result**: `Task<ApiResult<ListEvaluationFormVersionsResponse, ListEvaluationFormVersionsError>> ListEvaluationFormVersionsAsResult(ListEvaluationFormVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEvaluationFormVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEvaluationFormVersionsRequest` | `src/AmazonConnect/Requests/VersionApi/ListEvaluationFormVersionsRequest.cs` |
| `ListEvaluationFormVersionsResponse` | `src/AmazonConnect/Models/ListEvaluationFormVersionsResponse.cs` |
| `ListEvaluationFormVersionsError` | `src/AmazonConnect/Errors/ListEvaluationFormVersionsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListViewVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListViewVersions(ListViewVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ViewId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListViewVersionsResponse`
- **Result**: `Task<ApiResult<ListViewVersionsResponse, ListViewVersionsError>> ListViewVersionsAsResult(ListViewVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListViewVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListViewVersionsRequest` | `src/AmazonConnect/Requests/VersionApi/ListViewVersionsRequest.cs` |
| `ListViewVersionsResponse` | `src/AmazonConnect/Models/ListViewVersionsResponse.cs` |
| `ListViewVersionsError` | `src/AmazonConnect/Errors/ListViewVersionsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonConnect/Models/TooManyRequestsException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

