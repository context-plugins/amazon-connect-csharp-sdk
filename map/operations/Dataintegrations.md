<!-- Generated file — do not edit; regenerated with the SDK. -->

# Dataintegrations — operations

Accessor: `client.Dataintegrations` · Source: `src/AmazonConnect/Api/Dataintegrations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataIntegration

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataIntegration(CreateDataIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDataIntegrationResponse`
- **Result**: `Task<ApiResult<CreateDataIntegrationResponse, CreateDataIntegrationError>> CreateDataIntegrationAsResult(CreateDataIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDataIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetResourceQuotaExceededException([NotNullWhen(true)] out ResourceQuotaExceededException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataIntegrationRequest` | `src/AmazonConnect/Requests/Dataintegrations/CreateDataIntegrationRequest.cs` |
| `DataIntegrationsRequest` | `src/AmazonConnect/Models/DataIntegrationsRequest.cs` |
| `CreateDataIntegrationResponse` | `src/AmazonConnect/Models/CreateDataIntegrationResponse.cs` |
| `CreateDataIntegrationError` | `src/AmazonConnect/Errors/CreateDataIntegrationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `ResourceQuotaExceededException` | `src/AmazonConnect/Models/ResourceQuotaExceededException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### DeleteDataIntegration

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataIntegration(DeleteDataIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataIntegrationIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteDataIntegrationError>> DeleteDataIntegrationAsResult(DeleteDataIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDataIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataIntegrationRequest` | `src/AmazonConnect/Requests/Dataintegrations/DeleteDataIntegrationRequest.cs` |
| `DeleteDataIntegrationError` | `src/AmazonConnect/Errors/DeleteDataIntegrationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### GetDataIntegration

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDataIntegration(GetDataIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `GetDataIntegrationResponse`
- **Result**: `Task<ApiResult<GetDataIntegrationResponse, GetDataIntegrationError>> GetDataIntegrationAsResult(GetDataIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDataIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataIntegrationRequest` | `src/AmazonConnect/Requests/Dataintegrations/GetDataIntegrationRequest.cs` |
| `GetDataIntegrationResponse` | `src/AmazonConnect/Models/GetDataIntegrationResponse.cs` |
| `GetDataIntegrationError` | `src/AmazonConnect/Errors/GetDataIntegrationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### ListDataIntegrations

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDataIntegrations(ListDataIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDataIntegrationsResponse`
- **Result**: `Task<ApiResult<ListDataIntegrationsResponse, ListDataIntegrationsError>> ListDataIntegrationsAsResult(ListDataIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataIntegrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataIntegrationsRequest` | `src/AmazonConnect/Requests/Dataintegrations/ListDataIntegrationsRequest.cs` |
| `ListDataIntegrationsResponse` | `src/AmazonConnect/Models/ListDataIntegrationsResponse.cs` |
| `ListDataIntegrationsError` | `src/AmazonConnect/Errors/ListDataIntegrationsError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### UpdateDataIntegration

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataIntegration(UpdateDataIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateDataIntegrationError>> UpdateDataIntegrationAsResult(UpdateDataIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDataIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDataIntegrationRequest` | `src/AmazonConnect/Requests/Dataintegrations/UpdateDataIntegrationRequest.cs` |
| `DataIntegrationsRequestUpdateDataIntegration` | `src/AmazonConnect/Models/DataIntegrationsRequestUpdateDataIntegration.cs` |
| `UpdateDataIntegrationError` | `src/AmazonConnect/Errors/UpdateDataIntegrationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

