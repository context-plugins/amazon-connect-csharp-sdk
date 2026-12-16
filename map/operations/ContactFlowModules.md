<!-- Generated file — do not edit; regenerated with the SDK. -->

# ContactFlowModules — operations

Accessor: `client.ContactFlowModules` · Source: `src/AmazonConnect/Api/ContactFlowModules.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateContactFlowModule

- **Auth**: `options.Sigv4`
- **Signature**: `CreateContactFlowModule(CreateContactFlowModuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateContactFlowModuleResponse`
- **Result**: `Task<ApiResult<CreateContactFlowModuleResponse, CreateContactFlowModuleError>> CreateContactFlowModuleAsResult(CreateContactFlowModuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateContactFlowModuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidContactFlowModuleException([NotNullWhen(true)] out InvalidContactFlowModuleException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContactFlowModuleRequest` | `src/AmazonConnect/Requests/ContactFlowModules/CreateContactFlowModuleRequest.cs` |
| `ContactFlowModulesRequest` | `src/AmazonConnect/Models/ContactFlowModulesRequest.cs` |
| `CreateContactFlowModuleResponse` | `src/AmazonConnect/Models/CreateContactFlowModuleResponse.cs` |
| `CreateContactFlowModuleError` | `src/AmazonConnect/Errors/CreateContactFlowModuleError.cs` |
| `InvalidContactFlowModuleException` | `src/AmazonConnect/Models/InvalidContactFlowModuleException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteContactFlowModule

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteContactFlowModule(DeleteContactFlowModuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowModuleId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteContactFlowModuleError>> DeleteContactFlowModuleAsResult(DeleteContactFlowModuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteContactFlowModuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactFlowModuleRequest` | `src/AmazonConnect/Requests/ContactFlowModules/DeleteContactFlowModuleRequest.cs` |
| `DeleteContactFlowModuleError` | `src/AmazonConnect/Errors/DeleteContactFlowModuleError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeContactFlowModule

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContactFlowModule(DescribeContactFlowModuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowModuleId`
- **Returns**: `DescribeContactFlowModuleResponse`
- **Result**: `Task<ApiResult<DescribeContactFlowModuleResponse, DescribeContactFlowModuleError>> DescribeContactFlowModuleAsResult(DescribeContactFlowModuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeContactFlowModuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContactFlowModuleRequest` | `src/AmazonConnect/Requests/ContactFlowModules/DescribeContactFlowModuleRequest.cs` |
| `DescribeContactFlowModuleResponse` | `src/AmazonConnect/Models/DescribeContactFlowModuleResponse.cs` |
| `DescribeContactFlowModuleError` | `src/AmazonConnect/Errors/DescribeContactFlowModuleError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

