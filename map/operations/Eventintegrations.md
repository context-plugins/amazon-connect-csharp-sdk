<!-- Generated file — do not edit; regenerated with the SDK. -->

# Eventintegrations — operations

Accessor: `client.Eventintegrations` · Source: `src/AmazonConnect/Api/Eventintegrations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEventIntegration

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateEventIntegration(CreateEventIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateEventIntegrationResponse`
- **Result**: `Task<ApiResult<CreateEventIntegrationResponse, CreateEventIntegrationError>> CreateEventIntegrationAsResult(CreateEventIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateEventIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetResourceQuotaExceededException([NotNullWhen(true)] out ResourceQuotaExceededException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEventIntegrationRequest` | `src/AmazonConnect/Requests/Eventintegrations/CreateEventIntegrationRequest.cs` |
| `EventIntegrationsRequest` | `src/AmazonConnect/Models/EventIntegrationsRequest.cs` |
| `CreateEventIntegrationResponse` | `src/AmazonConnect/Models/CreateEventIntegrationResponse.cs` |
| `CreateEventIntegrationError` | `src/AmazonConnect/Errors/CreateEventIntegrationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `ResourceQuotaExceededException` | `src/AmazonConnect/Models/ResourceQuotaExceededException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### DeleteEventIntegration

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEventIntegration(DeleteEventIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteEventIntegrationError>> DeleteEventIntegrationAsResult(DeleteEventIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteEventIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEventIntegrationRequest` | `src/AmazonConnect/Requests/Eventintegrations/DeleteEventIntegrationRequest.cs` |
| `DeleteEventIntegrationError` | `src/AmazonConnect/Errors/DeleteEventIntegrationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### GetEventIntegration

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetEventIntegration(GetEventIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `GetEventIntegrationResponse`
- **Result**: `Task<ApiResult<GetEventIntegrationResponse, GetEventIntegrationError>> GetEventIntegrationAsResult(GetEventIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEventIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEventIntegrationRequest` | `src/AmazonConnect/Requests/Eventintegrations/GetEventIntegrationRequest.cs` |
| `GetEventIntegrationResponse` | `src/AmazonConnect/Models/GetEventIntegrationResponse.cs` |
| `GetEventIntegrationError` | `src/AmazonConnect/Errors/GetEventIntegrationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### ListEventIntegrations

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListEventIntegrations(ListEventIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListEventIntegrationsResponse`
- **Result**: `Task<ApiResult<ListEventIntegrationsResponse, ListEventIntegrationsError>> ListEventIntegrationsAsResult(ListEventIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEventIntegrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventIntegrationsRequest` | `src/AmazonConnect/Requests/Eventintegrations/ListEventIntegrationsRequest.cs` |
| `ListEventIntegrationsResponse` | `src/AmazonConnect/Models/ListEventIntegrationsResponse.cs` |
| `ListEventIntegrationsError` | `src/AmazonConnect/Errors/ListEventIntegrationsError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### UpdateEventIntegration

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEventIntegration(UpdateEventIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateEventIntegrationError>> UpdateEventIntegrationAsResult(UpdateEventIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateEventIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEventIntegrationRequest` | `src/AmazonConnect/Requests/Eventintegrations/UpdateEventIntegrationRequest.cs` |
| `EventIntegrationsRequestUpdateEventIntegration` | `src/AmazonConnect/Models/EventIntegrationsRequestUpdateEventIntegration.cs` |
| `UpdateEventIntegrationError` | `src/AmazonConnect/Errors/UpdateEventIntegrationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

