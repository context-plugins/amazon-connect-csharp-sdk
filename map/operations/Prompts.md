<!-- Generated file — do not edit; regenerated with the SDK. -->

# Prompts — operations

Accessor: `client.Prompts` · Source: `src/AmazonConnect/Api/Prompts.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePrompt

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePrompt(CreatePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreatePromptResponse`
- **Result**: `Task<ApiResult<CreatePromptResponse, CreatePromptError>> CreatePromptAsResult(CreatePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePromptError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePromptRequest` | `src/AmazonConnect/Requests/Prompts/CreatePromptRequest.cs` |
| `PromptsRequest` | `src/AmazonConnect/Models/PromptsRequest.cs` |
| `CreatePromptResponse` | `src/AmazonConnect/Models/CreatePromptResponse.cs` |
| `CreatePromptError` | `src/AmazonConnect/Errors/CreatePromptError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeletePrompt

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePrompt(DeletePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `PromptId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeletePromptError>> DeletePromptAsResult(DeletePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePromptError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePromptRequest` | `src/AmazonConnect/Requests/Prompts/DeletePromptRequest.cs` |
| `DeletePromptError` | `src/AmazonConnect/Errors/DeletePromptError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribePrompt

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePrompt(DescribePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `PromptId`
- **Returns**: `DescribePromptResponse`
- **Result**: `Task<ApiResult<DescribePromptResponse, DescribePromptError>> DescribePromptAsResult(DescribePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePromptError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePromptRequest` | `src/AmazonConnect/Requests/Prompts/DescribePromptRequest.cs` |
| `DescribePromptResponse` | `src/AmazonConnect/Models/DescribePromptResponse.cs` |
| `DescribePromptError` | `src/AmazonConnect/Errors/DescribePromptError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdatePrompt

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePrompt(UpdatePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `PromptId`
- **Returns**: `UpdatePromptResponse`
- **Result**: `Task<ApiResult<UpdatePromptResponse, UpdatePromptError>> UpdatePromptAsResult(UpdatePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePromptError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePromptRequest` | `src/AmazonConnect/Requests/Prompts/UpdatePromptRequest.cs` |
| `PromptsRequestUpdatePrompt` | `src/AmazonConnect/Models/PromptsRequestUpdatePrompt.cs` |
| `UpdatePromptResponse` | `src/AmazonConnect/Models/UpdatePromptResponse.cs` |
| `UpdatePromptError` | `src/AmazonConnect/Errors/UpdatePromptError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

