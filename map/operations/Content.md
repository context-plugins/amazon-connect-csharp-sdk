<!-- Generated file — do not edit; regenerated with the SDK. -->

# Content — operations

Accessor: `client.Content` · Source: `src/AmazonConnect/Api/Content.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### UpdateContactFlowContent

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContactFlowContent(UpdateContactFlowContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateContactFlowContentError>> UpdateContactFlowContentAsResult(UpdateContactFlowContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContactFlowContentError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidContactFlowException([NotNullWhen(true)] out InvalidContactFlowException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactFlowContentRequest` | `src/AmazonConnect/Requests/Content/UpdateContactFlowContentRequest.cs` |
| `ContactFlowsContentRequest` | `src/AmazonConnect/Models/ContactFlowsContentRequest.cs` |
| `UpdateContactFlowContentError` | `src/AmazonConnect/Errors/UpdateContactFlowContentError.cs` |
| `InvalidContactFlowException` | `src/AmazonConnect/Models/InvalidContactFlowException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateContactFlowModuleContent

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContactFlowModuleContent(UpdateContactFlowModuleContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowModuleId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateContactFlowModuleContentError>> UpdateContactFlowModuleContentAsResult(UpdateContactFlowModuleContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContactFlowModuleContentError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidContactFlowModuleException([NotNullWhen(true)] out InvalidContactFlowModuleException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactFlowModuleContentRequest` | `src/AmazonConnect/Requests/Content/UpdateContactFlowModuleContentRequest.cs` |
| `ContactFlowModulesContentRequest` | `src/AmazonConnect/Models/ContactFlowModulesContentRequest.cs` |
| `UpdateContactFlowModuleContentError` | `src/AmazonConnect/Errors/UpdateContactFlowModuleContentError.cs` |
| `InvalidContactFlowModuleException` | `src/AmazonConnect/Models/InvalidContactFlowModuleException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateMetricContent

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMetricContent(UpdateMetricContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `MetricId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateMetricContentError>> UpdateMetricContentAsResult(UpdateMetricContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMetricContentError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMetricContentRequest` | `src/AmazonConnect/Requests/Content/UpdateMetricContentRequest.cs` |
| `MetricsDefinitionsContentRequest` | `src/AmazonConnect/Models/MetricsDefinitionsContentRequest.cs` |
| `UpdateMetricContentError` | `src/AmazonConnect/Errors/UpdateMetricContentError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

