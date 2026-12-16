<!-- Generated file — do not edit; regenerated with the SDK. -->

# ExtractionDefinitions — operations

Accessor: `client.ExtractionDefinitions` · Source: `src/AmazonConnect/Api/ExtractionDefinitions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateExtractionDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `CreateExtractionDefinition(CreateExtractionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateExtractionDefinitionResponse`
- **Result**: `Task<ApiResult<CreateExtractionDefinitionResponse, CreateExtractionDefinitionError>> CreateExtractionDefinitionAsResult(CreateExtractionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateExtractionDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateExtractionDefinitionRequest` | `src/AmazonConnect/Requests/ExtractionDefinitions/CreateExtractionDefinitionRequest.cs` |
| `ExtractionDefinitionsRequest` | `src/AmazonConnect/Models/ExtractionDefinitionsRequest.cs` |
| `CreateExtractionDefinitionResponse` | `src/AmazonConnect/Models/CreateExtractionDefinitionResponse.cs` |
| `CreateExtractionDefinitionError` | `src/AmazonConnect/Errors/CreateExtractionDefinitionError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteExtractionDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteExtractionDefinition(DeleteExtractionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ExtractionDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteExtractionDefinitionError>> DeleteExtractionDefinitionAsResult(DeleteExtractionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteExtractionDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteExtractionDefinitionRequest` | `src/AmazonConnect/Requests/ExtractionDefinitions/DeleteExtractionDefinitionRequest.cs` |
| `DeleteExtractionDefinitionError` | `src/AmazonConnect/Errors/DeleteExtractionDefinitionError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeExtractionDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeExtractionDefinition(DescribeExtractionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ExtractionDefinitionId`
- **Returns**: `DescribeExtractionDefinitionResponse`
- **Result**: `Task<ApiResult<DescribeExtractionDefinitionResponse, DescribeExtractionDefinitionError>> DescribeExtractionDefinitionAsResult(DescribeExtractionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeExtractionDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeExtractionDefinitionRequest` | `src/AmazonConnect/Requests/ExtractionDefinitions/DescribeExtractionDefinitionRequest.cs` |
| `DescribeExtractionDefinitionResponse` | `src/AmazonConnect/Models/DescribeExtractionDefinitionResponse.cs` |
| `DescribeExtractionDefinitionError` | `src/AmazonConnect/Errors/DescribeExtractionDefinitionError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListExtractionDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListExtractionDefinitions(ListExtractionDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListExtractionDefinitionsResponse`
- **Result**: `Task<ApiResult<ListExtractionDefinitionsResponse, ListExtractionDefinitionsError>> ListExtractionDefinitionsAsResult(ListExtractionDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListExtractionDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListExtractionDefinitionsRequest` | `src/AmazonConnect/Requests/ExtractionDefinitions/ListExtractionDefinitionsRequest.cs` |
| `ListExtractionDefinitionsResponse` | `src/AmazonConnect/Models/ListExtractionDefinitionsResponse.cs` |
| `ListExtractionDefinitionsError` | `src/AmazonConnect/Errors/ListExtractionDefinitionsError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateExtractionDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateExtractionDefinition(UpdateExtractionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ExtractionDefinitionId`, `InstanceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateExtractionDefinitionError>> UpdateExtractionDefinitionAsResult(UpdateExtractionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateExtractionDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateExtractionDefinitionRequest` | `src/AmazonConnect/Requests/ExtractionDefinitions/UpdateExtractionDefinitionRequest.cs` |
| `ExtractionDefinitionsRequestUpdateExtractionDefinition` | `src/AmazonConnect/Models/ExtractionDefinitionsRequestUpdateExtractionDefinition.cs` |
| `UpdateExtractionDefinitionError` | `src/AmazonConnect/Errors/UpdateExtractionDefinitionError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

