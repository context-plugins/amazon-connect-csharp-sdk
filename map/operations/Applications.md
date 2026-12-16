<!-- Generated file — do not edit; regenerated with the SDK. -->

# Applications — operations

Accessor: `client.Applications` · Source: `src/AmazonConnect/Api/Applications.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApplication

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplication(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateApplicationResponse`
- **Result**: `Task<ApiResult<CreateApplicationResponse, CreateApplicationError>> CreateApplicationAsResult(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetResourceQuotaExceededException([NotNullWhen(true)] out ResourceQuotaExceededException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplicationRequest` | `src/AmazonConnect/Requests/Applications/CreateApplicationRequest.cs` |
| `ApplicationsRequest` | `src/AmazonConnect/Models/ApplicationsRequest.cs` |
| `CreateApplicationResponse` | `src/AmazonConnect/Models/CreateApplicationResponse.cs` |
| `CreateApplicationError` | `src/AmazonConnect/Errors/CreateApplicationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `ResourceQuotaExceededException` | `src/AmazonConnect/Models/ResourceQuotaExceededException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### DeleteApplication

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplication(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `force` ← `Force`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteApplicationError>> DeleteApplicationAsResult(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationRequest` | `src/AmazonConnect/Requests/Applications/DeleteApplicationRequest.cs` |
| `DeleteApplicationError` | `src/AmazonConnect/Errors/DeleteApplicationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### GetApplication

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetApplication(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `GetApplicationResponse`
- **Result**: `Task<ApiResult<GetApplicationResponse, GetApplicationError>> GetApplicationAsResult(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplicationRequest` | `src/AmazonConnect/Requests/Applications/GetApplicationRequest.cs` |
| `GetApplicationResponse` | `src/AmazonConnect/Models/GetApplicationResponse.cs` |
| `GetApplicationError` | `src/AmazonConnect/Errors/GetApplicationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### ListApplications

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListApplications(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `applicationType` ← `ApplicationType`
- **Returns**: `ListApplicationsResponse`
- **Result**: `Task<ApiResult<ListApplicationsResponse, ListApplicationsError>> ListApplicationsAsResult(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationsRequest` | `src/AmazonConnect/Requests/Applications/ListApplicationsRequest.cs` |
| `ApplicationTypeListApplications` | `src/AmazonConnect/Models/Enums/ApplicationTypeListApplications.cs` |
| `ListApplicationsResponse` | `src/AmazonConnect/Models/ListApplicationsResponse.cs` |
| `ListApplicationsError` | `src/AmazonConnect/Errors/ListApplicationsError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### UpdateApplication

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApplication(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateApplicationError>> UpdateApplicationAsResult(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApplicationRequest` | `src/AmazonConnect/Requests/Applications/UpdateApplicationRequest.cs` |
| `ApplicationsRequestUpdateApplication` | `src/AmazonConnect/Models/ApplicationsRequestUpdateApplication.cs` |
| `UpdateApplicationError` | `src/AmazonConnect/Errors/UpdateApplicationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

