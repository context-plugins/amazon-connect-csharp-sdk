<!-- Generated file — do not edit; regenerated with the SDK. -->

# Layouts — operations

Accessor: `client.Layouts` · Source: `src/AmazonConnect/Api/Layouts.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDomainLayout

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateDomainLayout(CreateDomainLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `LayoutDefinitionName`
- **Returns**: `CreateDomainLayoutResponse`
- **Result**: `Task<ApiResult<CreateDomainLayoutResponse, CreateDomainLayoutError>> CreateDomainLayoutAsResult(CreateDomainLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDomainLayoutError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDomainLayoutRequest` | `src/AmazonConnect/Requests/Layouts/CreateDomainLayoutRequest.cs` |
| `DomainsLayoutsRequestCreateDomainLayout` | `src/AmazonConnect/Models/DomainsLayoutsRequestCreateDomainLayout.cs` |
| `CreateDomainLayoutResponse` | `src/AmazonConnect/Models/CreateDomainLayoutResponse.cs` |
| `CreateDomainLayoutError` | `src/AmazonConnect/Errors/CreateDomainLayoutError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### CreateLayout

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateLayout(CreateLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Returns**: `CreateLayoutResponse`
- **Result**: `Task<ApiResult<CreateLayoutResponse, CreateLayoutError>> CreateLayoutAsResult(CreateLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLayoutError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesServiceQuotaExceededException([NotNullWhen(true)] out CasesServiceQuotaExceededException? value)` [402] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLayoutRequest` | `src/AmazonConnect/Requests/Layouts/CreateLayoutRequest.cs` |
| `DomainsLayoutsRequest` | `src/AmazonConnect/Models/DomainsLayoutsRequest.cs` |
| `CreateLayoutResponse` | `src/AmazonConnect/Models/CreateLayoutResponse.cs` |
| `CreateLayoutError` | `src/AmazonConnect/Errors/CreateLayoutError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesServiceQuotaExceededException` | `src/AmazonConnect/Models/CasesServiceQuotaExceededException.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### DeleteDomainLayout

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDomainLayout(DeleteDomainLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `LayoutDefinitionName`
- **Returns**: `DeleteDomainLayoutResponse`
- **Result**: `Task<ApiResult<DeleteDomainLayoutResponse, DeleteDomainLayoutError>> DeleteDomainLayoutAsResult(DeleteDomainLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDomainLayoutError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDomainLayoutRequest` | `src/AmazonConnect/Requests/Layouts/DeleteDomainLayoutRequest.cs` |
| `DeleteDomainLayoutResponse` | `src/AmazonConnect/Models/DeleteDomainLayoutResponse.cs` |
| `DeleteDomainLayoutError` | `src/AmazonConnect/Errors/DeleteDomainLayoutError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DeleteLayout

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLayout(DeleteLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`, `LayoutId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLayoutError>> DeleteLayoutAsResult(DeleteLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLayoutError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLayoutRequest` | `src/AmazonConnect/Requests/Layouts/DeleteLayoutRequest.cs` |
| `DeleteLayoutError` | `src/AmazonConnect/Errors/DeleteLayoutError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### GetDomainLayout

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDomainLayout(GetDomainLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `LayoutDefinitionName`
- **Returns**: `GetDomainLayoutResponse`
- **Result**: `Task<ApiResult<GetDomainLayoutResponse, GetDomainLayoutError>> GetDomainLayoutAsResult(GetDomainLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDomainLayoutError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDomainLayoutRequest` | `src/AmazonConnect/Requests/Layouts/GetDomainLayoutRequest.cs` |
| `GetDomainLayoutResponse` | `src/AmazonConnect/Models/GetDomainLayoutResponse.cs` |
| `GetDomainLayoutError` | `src/AmazonConnect/Errors/GetDomainLayoutError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetLayout

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetLayout(GetLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`, `LayoutId`
- **Returns**: `GetLayoutResponse`
- **Result**: `Task<ApiResult<GetLayoutResponse, GetLayoutError>> GetLayoutAsResult(GetLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLayoutError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLayoutRequest` | `src/AmazonConnect/Requests/Layouts/GetLayoutRequest.cs` |
| `GetLayoutResponse` | `src/AmazonConnect/Models/GetLayoutResponse.cs` |
| `GetLayoutError` | `src/AmazonConnect/Errors/GetLayoutError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### ListDomainLayouts

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainLayouts(ListDomainLayoutsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ListDomainLayoutsResponse`
- **Result**: `Task<ApiResult<ListDomainLayoutsResponse, ListDomainLayoutsError>> ListDomainLayoutsAsResult(ListDomainLayoutsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainLayoutsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainLayoutsRequest` | `src/AmazonConnect/Requests/Layouts/ListDomainLayoutsRequest.cs` |
| `ListDomainLayoutsResponse` | `src/AmazonConnect/Models/ListDomainLayoutsResponse.cs` |
| `ListDomainLayoutsError` | `src/AmazonConnect/Errors/ListDomainLayoutsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### UpdateDomainLayout

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDomainLayout(UpdateDomainLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `LayoutDefinitionName`
- **Returns**: `UpdateDomainLayoutResponse`
- **Result**: `Task<ApiResult<UpdateDomainLayoutResponse, UpdateDomainLayoutError>> UpdateDomainLayoutAsResult(UpdateDomainLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDomainLayoutError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDomainLayoutRequest` | `src/AmazonConnect/Requests/Layouts/UpdateDomainLayoutRequest.cs` |
| `DomainsLayoutsRequestUpdateDomainLayout` | `src/AmazonConnect/Models/DomainsLayoutsRequestUpdateDomainLayout.cs` |
| `UpdateDomainLayoutResponse` | `src/AmazonConnect/Models/UpdateDomainLayoutResponse.cs` |
| `UpdateDomainLayoutError` | `src/AmazonConnect/Errors/UpdateDomainLayoutError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### UpdateLayout

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLayout(UpdateLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`, `LayoutId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateLayoutError>> UpdateLayoutAsResult(UpdateLayoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLayoutError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesServiceQuotaExceededException([NotNullWhen(true)] out CasesServiceQuotaExceededException? value)` [402] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLayoutRequest` | `src/AmazonConnect/Requests/Layouts/UpdateLayoutRequest.cs` |
| `DomainsLayoutsRequestUpdateLayout` | `src/AmazonConnect/Models/DomainsLayoutsRequestUpdateLayout.cs` |
| `UpdateLayoutError` | `src/AmazonConnect/Errors/UpdateLayoutError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesServiceQuotaExceededException` | `src/AmazonConnect/Models/CasesServiceQuotaExceededException.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

