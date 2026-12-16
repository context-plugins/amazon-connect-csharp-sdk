<!-- Generated file — do not edit; regenerated with the SDK. -->

# IntegrationAssociations — operations

Accessor: `client.IntegrationAssociations` · Source: `src/AmazonConnect/Api/IntegrationAssociations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIntegrationAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIntegrationAssociation(CreateIntegrationAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateIntegrationAssociationResponse`
- **Result**: `Task<ApiResult<CreateIntegrationAssociationResponse, CreateIntegrationAssociationError>> CreateIntegrationAssociationAsResult(CreateIntegrationAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateIntegrationAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIntegrationAssociationRequest` | `src/AmazonConnect/Requests/IntegrationAssociations/CreateIntegrationAssociationRequest.cs` |
| `InstanceIntegrationAssociationsRequest` | `src/AmazonConnect/Models/InstanceIntegrationAssociationsRequest.cs` |
| `CreateIntegrationAssociationResponse` | `src/AmazonConnect/Models/CreateIntegrationAssociationResponse.cs` |
| `CreateIntegrationAssociationError` | `src/AmazonConnect/Errors/CreateIntegrationAssociationError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteIntegrationAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIntegrationAssociation(DeleteIntegrationAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `IntegrationAssociationId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteIntegrationAssociationError>> DeleteIntegrationAssociationAsResult(DeleteIntegrationAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteIntegrationAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIntegrationAssociationRequest` | `src/AmazonConnect/Requests/IntegrationAssociations/DeleteIntegrationAssociationRequest.cs` |
| `DeleteIntegrationAssociationError` | `src/AmazonConnect/Errors/DeleteIntegrationAssociationError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListIntegrationAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListIntegrationAssociations(ListIntegrationAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `integrationType` ← `IntegrationType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `integrationArn` ← `IntegrationArn`
- **Returns**: `ListIntegrationAssociationsResponse`
- **Result**: `Task<ApiResult<ListIntegrationAssociationsResponse, ListIntegrationAssociationsError>> ListIntegrationAssociationsAsResult(ListIntegrationAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIntegrationAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIntegrationAssociationsRequest` | `src/AmazonConnect/Requests/IntegrationAssociations/ListIntegrationAssociationsRequest.cs` |
| `IntegrationTypeListIntegrationAssociations` | `src/AmazonConnect/Models/Enums/IntegrationTypeListIntegrationAssociations.cs` |
| `ListIntegrationAssociationsResponse` | `src/AmazonConnect/Models/ListIntegrationAssociationsResponse.cs` |
| `ListIntegrationAssociationsError` | `src/AmazonConnect/Errors/ListIntegrationAssociationsError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

