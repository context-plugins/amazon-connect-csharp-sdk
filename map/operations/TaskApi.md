<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskApi — operations

Accessor: `client.TaskApi` · Source: `src/AmazonConnect/Api/TaskApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTaskTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTaskTemplate(CreateTaskTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateTaskTemplateResponse`
- **Result**: `Task<ApiResult<CreateTaskTemplateResponse, CreateTaskTemplateError>> CreateTaskTemplateAsResult(CreateTaskTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTaskTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTaskTemplateRequest` | `src/AmazonConnect/Requests/TaskApi/CreateTaskTemplateRequest.cs` |
| `InstanceTaskTemplateRequest` | `src/AmazonConnect/Models/InstanceTaskTemplateRequest.cs` |
| `CreateTaskTemplateResponse` | `src/AmazonConnect/Models/CreateTaskTemplateResponse.cs` |
| `CreateTaskTemplateError` | `src/AmazonConnect/Errors/CreateTaskTemplateError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteTaskTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTaskTemplate(DeleteTaskTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `TaskTemplateId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteTaskTemplateError>> DeleteTaskTemplateAsResult(DeleteTaskTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteTaskTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTaskTemplateRequest` | `src/AmazonConnect/Requests/TaskApi/DeleteTaskTemplateRequest.cs` |
| `DeleteTaskTemplateError` | `src/AmazonConnect/Errors/DeleteTaskTemplateError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetTaskTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `GetTaskTemplate(GetTaskTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `TaskTemplateId`
- **Query params (wire ← C#)**: `snapshotVersion` ← `SnapshotVersion`
- **Returns**: `GetTaskTemplateResponse`
- **Result**: `Task<ApiResult<GetTaskTemplateResponse, GetTaskTemplateError>> GetTaskTemplateAsResult(GetTaskTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTaskTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTaskTemplateRequest` | `src/AmazonConnect/Requests/TaskApi/GetTaskTemplateRequest.cs` |
| `GetTaskTemplateResponse` | `src/AmazonConnect/Models/GetTaskTemplateResponse.cs` |
| `GetTaskTemplateError` | `src/AmazonConnect/Errors/GetTaskTemplateError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListTaskTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `ListTaskTemplates(ListTaskTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `status` ← `Status`, `name` ← `Name`
- **Returns**: `ListTaskTemplatesResponse`
- **Result**: `Task<ApiResult<ListTaskTemplatesResponse, ListTaskTemplatesError>> ListTaskTemplatesAsResult(ListTaskTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTaskTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTaskTemplatesRequest` | `src/AmazonConnect/Requests/TaskApi/ListTaskTemplatesRequest.cs` |
| `StatusListTaskTemplates` | `src/AmazonConnect/Models/Enums/StatusListTaskTemplates.cs` |
| `ListTaskTemplatesResponse` | `src/AmazonConnect/Models/ListTaskTemplatesResponse.cs` |
| `ListTaskTemplatesError` | `src/AmazonConnect/Errors/ListTaskTemplatesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateTaskTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTaskTemplate(UpdateTaskTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskTemplateId`, `InstanceId`
- **Returns**: `UpdateTaskTemplateResponse`
- **Result**: `Task<ApiResult<UpdateTaskTemplateResponse, UpdateTaskTemplateError>> UpdateTaskTemplateAsResult(UpdateTaskTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateTaskTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTaskTemplateRequest` | `src/AmazonConnect/Requests/TaskApi/UpdateTaskTemplateRequest.cs` |
| `InstanceTaskTemplateRequestUpdateTaskTemplate` | `src/AmazonConnect/Models/InstanceTaskTemplateRequestUpdateTaskTemplate.cs` |
| `UpdateTaskTemplateResponse` | `src/AmazonConnect/Models/UpdateTaskTemplateResponse.cs` |
| `UpdateTaskTemplateError` | `src/AmazonConnect/Errors/UpdateTaskTemplateError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

