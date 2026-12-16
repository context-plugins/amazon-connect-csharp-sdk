<!-- Generated file — do not edit; regenerated with the SDK. -->

# Alias — operations

Accessor: `client.Alias` · Source: `src/AmazonConnect/Api/Alias.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateContactFlowAlias

- **Auth**: `options.Sigv4`
- **Signature**: `CreateContactFlowAlias(CreateContactFlowAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowId`
- **Returns**: `CreateContactFlowAliasResponse`
- **Result**: `Task<ApiResult<CreateContactFlowAliasResponse, CreateContactFlowAliasError>> CreateContactFlowAliasAsResult(CreateContactFlowAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateContactFlowAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContactFlowAliasRequest` | `src/AmazonConnect/Requests/Alias/CreateContactFlowAliasRequest.cs` |
| `ContactFlowsAliasRequest` | `src/AmazonConnect/Models/ContactFlowsAliasRequest.cs` |
| `CreateContactFlowAliasResponse` | `src/AmazonConnect/Models/CreateContactFlowAliasResponse.cs` |
| `CreateContactFlowAliasError` | `src/AmazonConnect/Errors/CreateContactFlowAliasError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### CreateContactFlowModuleAlias

- **Auth**: `options.Sigv4`
- **Signature**: `CreateContactFlowModuleAlias(CreateContactFlowModuleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowModuleId`
- **Returns**: `CreateContactFlowModuleAliasResponse`
- **Result**: `Task<ApiResult<CreateContactFlowModuleAliasResponse, CreateContactFlowModuleAliasError>> CreateContactFlowModuleAliasAsResult(CreateContactFlowModuleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateContactFlowModuleAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContactFlowModuleAliasRequest` | `src/AmazonConnect/Requests/Alias/CreateContactFlowModuleAliasRequest.cs` |
| `ContactFlowModulesAliasRequest` | `src/AmazonConnect/Models/ContactFlowModulesAliasRequest.cs` |
| `CreateContactFlowModuleAliasResponse` | `src/AmazonConnect/Models/CreateContactFlowModuleAliasResponse.cs` |
| `CreateContactFlowModuleAliasError` | `src/AmazonConnect/Errors/CreateContactFlowModuleAliasError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteContactFlowAlias

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteContactFlowAlias(DeleteContactFlowAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowId`, `AliasId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteContactFlowAliasError>> DeleteContactFlowAliasAsResult(DeleteContactFlowAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteContactFlowAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactFlowAliasRequest` | `src/AmazonConnect/Requests/Alias/DeleteContactFlowAliasRequest.cs` |
| `DeleteContactFlowAliasError` | `src/AmazonConnect/Errors/DeleteContactFlowAliasError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteContactFlowModuleAlias

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteContactFlowModuleAlias(DeleteContactFlowModuleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowModuleId`, `AliasId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteContactFlowModuleAliasError>> DeleteContactFlowModuleAliasAsResult(DeleteContactFlowModuleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteContactFlowModuleAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactFlowModuleAliasRequest` | `src/AmazonConnect/Requests/Alias/DeleteContactFlowModuleAliasRequest.cs` |
| `DeleteContactFlowModuleAliasError` | `src/AmazonConnect/Errors/DeleteContactFlowModuleAliasError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeContactFlowAlias

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContactFlowAlias(DescribeContactFlowAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowId`, `AliasId`
- **Returns**: `DescribeContactFlowAliasResponse`
- **Result**: `Task<ApiResult<DescribeContactFlowAliasResponse, DescribeContactFlowAliasError>> DescribeContactFlowAliasAsResult(DescribeContactFlowAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeContactFlowAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContactFlowAliasRequest` | `src/AmazonConnect/Requests/Alias/DescribeContactFlowAliasRequest.cs` |
| `DescribeContactFlowAliasResponse` | `src/AmazonConnect/Models/DescribeContactFlowAliasResponse.cs` |
| `DescribeContactFlowAliasError` | `src/AmazonConnect/Errors/DescribeContactFlowAliasError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeContactFlowModuleAlias

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContactFlowModuleAlias(DescribeContactFlowModuleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowModuleId`, `AliasId`
- **Returns**: `DescribeContactFlowModuleAliasResponse`
- **Result**: `Task<ApiResult<DescribeContactFlowModuleAliasResponse, DescribeContactFlowModuleAliasError>> DescribeContactFlowModuleAliasAsResult(DescribeContactFlowModuleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeContactFlowModuleAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContactFlowModuleAliasRequest` | `src/AmazonConnect/Requests/Alias/DescribeContactFlowModuleAliasRequest.cs` |
| `DescribeContactFlowModuleAliasResponse` | `src/AmazonConnect/Models/DescribeContactFlowModuleAliasResponse.cs` |
| `DescribeContactFlowModuleAliasError` | `src/AmazonConnect/Errors/DescribeContactFlowModuleAliasError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateContactFlowAlias

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContactFlowAlias(UpdateContactFlowAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowId`, `AliasId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateContactFlowAliasError>> UpdateContactFlowAliasAsResult(UpdateContactFlowAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContactFlowAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConditionalOperationFailedException([NotNullWhen(true)] out ConditionalOperationFailedException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactFlowAliasRequest` | `src/AmazonConnect/Requests/Alias/UpdateContactFlowAliasRequest.cs` |
| `ContactFlowsAliasAliasIdRequest` | `src/AmazonConnect/Models/ContactFlowsAliasAliasIdRequest.cs` |
| `UpdateContactFlowAliasError` | `src/AmazonConnect/Errors/UpdateContactFlowAliasError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConditionalOperationFailedException` | `src/AmazonConnect/Models/ConditionalOperationFailedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateContactFlowModuleAlias

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContactFlowModuleAlias(UpdateContactFlowModuleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowModuleId`, `AliasId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateContactFlowModuleAliasError>> UpdateContactFlowModuleAliasAsResult(UpdateContactFlowModuleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContactFlowModuleAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConditionalOperationFailedException([NotNullWhen(true)] out ConditionalOperationFailedException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactFlowModuleAliasRequest` | `src/AmazonConnect/Requests/Alias/UpdateContactFlowModuleAliasRequest.cs` |
| `ContactFlowModulesAliasAliasIdRequest` | `src/AmazonConnect/Models/ContactFlowModulesAliasAliasIdRequest.cs` |
| `UpdateContactFlowModuleAliasError` | `src/AmazonConnect/Errors/UpdateContactFlowModuleAliasError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConditionalOperationFailedException` | `src/AmazonConnect/Models/ConditionalOperationFailedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

