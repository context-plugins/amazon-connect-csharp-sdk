<!-- Generated file — do not edit; regenerated with the SDK. -->

# UseCases — operations

Accessor: `client.UseCases` · Source: `src/AmazonConnect/Api/UseCases.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateUseCase

- **Auth**: `options.Sigv4`
- **Signature**: `CreateUseCase(CreateUseCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `IntegrationAssociationId`
- **Returns**: `CreateUseCaseResponse`
- **Result**: `Task<ApiResult<CreateUseCaseResponse, CreateUseCaseError>> CreateUseCaseAsResult(CreateUseCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateUseCaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUseCaseRequest` | `src/AmazonConnect/Requests/UseCases/CreateUseCaseRequest.cs` |
| `InstanceIntegrationAssociationsUseCasesRequest` | `src/AmazonConnect/Models/InstanceIntegrationAssociationsUseCasesRequest.cs` |
| `CreateUseCaseResponse` | `src/AmazonConnect/Models/CreateUseCaseResponse.cs` |
| `CreateUseCaseError` | `src/AmazonConnect/Errors/CreateUseCaseError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteUseCase

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUseCase(DeleteUseCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `IntegrationAssociationId`, `UseCaseId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteUseCaseError>> DeleteUseCaseAsResult(DeleteUseCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteUseCaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUseCaseRequest` | `src/AmazonConnect/Requests/UseCases/DeleteUseCaseRequest.cs` |
| `DeleteUseCaseError` | `src/AmazonConnect/Errors/DeleteUseCaseError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListUseCases

- **Auth**: `options.Sigv4`
- **Signature**: `ListUseCases(ListUseCasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `IntegrationAssociationId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListUseCasesResponse`
- **Result**: `Task<ApiResult<ListUseCasesResponse, ListUseCasesError>> ListUseCasesAsResult(ListUseCasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListUseCasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUseCasesRequest` | `src/AmazonConnect/Requests/UseCases/ListUseCasesRequest.cs` |
| `ListUseCasesResponse` | `src/AmazonConnect/Models/ListUseCasesResponse.cs` |
| `ListUseCasesError` | `src/AmazonConnect/Errors/ListUseCasesError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

