<!-- Generated file — do not edit; regenerated with the SDK. -->

# DomainApi — operations

Accessor: `client.DomainApi` · Source: `src/AmazonConnect/Api/DomainApi.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDomain

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateDomain(CreateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDomainResponse`
- **Result**: `Task<ApiResult<CreateDomainResponse, CreateDomainError>> CreateDomainAsResult(CreateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesServiceQuotaExceededException([NotNullWhen(true)] out CasesServiceQuotaExceededException? value)` [402] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDomainOperationRequest` | `src/AmazonConnect/Requests/DomainApi/CreateDomainOperationRequest.cs` |
| `DomainsRequest` | `src/AmazonConnect/Models/DomainsRequest.cs` |
| `CreateDomainResponse` | `src/AmazonConnect/Models/CreateDomainResponse.cs` |
| `CreateDomainError` | `src/AmazonConnect/Errors/CreateDomainError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesServiceQuotaExceededException` | `src/AmazonConnect/Models/CasesServiceQuotaExceededException.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### CreateDomainAmazonConnectServiceDomainApi

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateDomainAmazonConnectServiceDomainApi(CreateDomainAmazonConnectServiceDomainApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `ProfileCreateDomainResponse`
- **Result**: `Task<ApiResult<ProfileCreateDomainResponse, CreateDomainAmazonConnectServiceDomainApiError>> CreateDomainAmazonConnectServiceDomainApiAsResult(CreateDomainAmazonConnectServiceDomainApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDomainAmazonConnectServiceDomainApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDomainAmazonConnectServiceDomainApiRequest` | `src/AmazonConnect/Requests/DomainApi/CreateDomainAmazonConnectServiceDomainApiRequest.cs` |
| `DomainsRequestCreateDomain` | `src/AmazonConnect/Models/DomainsRequestCreateDomain.cs` |
| `ProfileCreateDomainResponse` | `src/AmazonConnect/Models/ProfileCreateDomainResponse.cs` |
| `CreateDomainAmazonConnectServiceDomainApiError` | `src/AmazonConnect/Errors/CreateDomainAmazonConnectServiceDomainApiError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### CreateDomainAmazonConnectServiceDomainApiVariantAthcqd

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateDomainAmazonConnectServiceDomainApiVariantAthcqd(CreateDomainAmazonConnectServiceDomainApiVariantAthcqdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDomainAmazonConnectServiceDomainApiVariantAthcqdError>> CreateDomainAmazonConnectServiceDomainApiVariantAthcqdAsResult(CreateDomainAmazonConnectServiceDomainApiVariantAthcqdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDomainAmazonConnectServiceDomainApiVariantAthcqdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDomainAmazonConnectServiceDomainApiVariantAthcqdRequest` | `src/AmazonConnect/Requests/DomainApi/CreateDomainAmazonConnectServiceDomainApiVariantAthcqdRequest.cs` |
| `XAmzTarget` | `src/AmazonConnect/Models/Enums/XAmzTarget.cs` |
| `CreateDomainAmazonConnectServiceDomainApiVariantAthcqdError` | `src/AmazonConnect/Errors/CreateDomainAmazonConnectServiceDomainApiVariantAthcqdError.cs` |

### DeleteDomain

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDomain(DeleteDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteDomainError>> DeleteDomainAsResult(DeleteDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDomainOperationRequest` | `src/AmazonConnect/Requests/DomainApi/DeleteDomainOperationRequest.cs` |
| `DeleteDomainError` | `src/AmazonConnect/Errors/DeleteDomainError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### DeleteDomainAmazonConnectServiceDomainApi

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDomainAmazonConnectServiceDomainApi(DeleteDomainAmazonConnectServiceDomainApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `ProfileDeleteDomainResponse`
- **Result**: `Task<ApiResult<ProfileDeleteDomainResponse, DeleteDomainAmazonConnectServiceDomainApiError>> DeleteDomainAmazonConnectServiceDomainApiAsResult(DeleteDomainAmazonConnectServiceDomainApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDomainAmazonConnectServiceDomainApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDomainAmazonConnectServiceDomainApiRequest` | `src/AmazonConnect/Requests/DomainApi/DeleteDomainAmazonConnectServiceDomainApiRequest.cs` |
| `ProfileDeleteDomainResponse` | `src/AmazonConnect/Models/ProfileDeleteDomainResponse.cs` |
| `DeleteDomainAmazonConnectServiceDomainApiError` | `src/AmazonConnect/Errors/DeleteDomainAmazonConnectServiceDomainApiError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DeleteDomainAmazonConnectServiceDomainApiPost

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDomainAmazonConnectServiceDomainApiPost(DeleteDomainAmazonConnectServiceDomainApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDomainAmazonConnectServiceDomainApiPostError>> DeleteDomainAmazonConnectServiceDomainApiPostAsResult(DeleteDomainAmazonConnectServiceDomainApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDomainAmazonConnectServiceDomainApiPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDomainAmazonConnectServiceDomainApiPostRequest` | `src/AmazonConnect/Requests/DomainApi/DeleteDomainAmazonConnectServiceDomainApiPostRequest.cs` |
| `XAmzTargetDeleteDomain` | `src/AmazonConnect/Models/Enums/XAmzTargetDeleteDomain.cs` |
| `DeleteDomainAmazonConnectServiceDomainApiPostError` | `src/AmazonConnect/Errors/DeleteDomainAmazonConnectServiceDomainApiPostError.cs` |

### DescribeDomain

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomain(DescribeDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDomainError>> DescribeDomainAsResult(DescribeDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainOperationRequest` | `src/AmazonConnect/Requests/DomainApi/DescribeDomainOperationRequest.cs` |
| `XAmzTargetDescribeDomain` | `src/AmazonConnect/Models/Enums/XAmzTargetDescribeDomain.cs` |
| `DescribeDomainError` | `src/AmazonConnect/Errors/DescribeDomainError.cs` |

### GetDomain

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDomain(GetDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Returns**: `GetDomainResponse`
- **Result**: `Task<ApiResult<GetDomainResponse, GetDomainError>> GetDomainAsResult(GetDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDomainRequest` | `src/AmazonConnect/Requests/DomainApi/GetDomainRequest.cs` |
| `GetDomainResponse` | `src/AmazonConnect/Models/GetDomainResponse.cs` |
| `GetDomainError` | `src/AmazonConnect/Errors/GetDomainError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### GetDomainAmazonConnectServiceDomainApi

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDomainAmazonConnectServiceDomainApi(GetDomainAmazonConnectServiceDomainApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `ProfileGetDomainResponse`
- **Result**: `Task<ApiResult<ProfileGetDomainResponse, GetDomainAmazonConnectServiceDomainApiError>> GetDomainAmazonConnectServiceDomainApiAsResult(GetDomainAmazonConnectServiceDomainApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDomainAmazonConnectServiceDomainApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDomainAmazonConnectServiceDomainApiRequest` | `src/AmazonConnect/Requests/DomainApi/GetDomainAmazonConnectServiceDomainApiRequest.cs` |
| `ProfileGetDomainResponse` | `src/AmazonConnect/Models/ProfileGetDomainResponse.cs` |
| `GetDomainAmazonConnectServiceDomainApiError` | `src/AmazonConnect/Errors/GetDomainAmazonConnectServiceDomainApiError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListDomains

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDomains(ListDomainsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ProfileListDomainsResponse`
- **Result**: `Task<ApiResult<ProfileListDomainsResponse, ListDomainsError>> ListDomainsAsResult(ListDomainsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainsOperationRequest` | `src/AmazonConnect/Requests/DomainApi/ListDomainsOperationRequest.cs` |
| `ProfileListDomainsResponse` | `src/AmazonConnect/Models/ProfileListDomainsResponse.cs` |
| `ListDomainsError` | `src/AmazonConnect/Errors/ListDomainsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListDomainsAmazonConnectServiceDomainApi

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainsAmazonConnectServiceDomainApi(ListDomainsAmazonConnectServiceDomainApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDomainsAmazonConnectServiceDomainApiError>> ListDomainsAmazonConnectServiceDomainApiAsResult(ListDomainsAmazonConnectServiceDomainApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainsAmazonConnectServiceDomainApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainsAmazonConnectServiceDomainApiRequest` | `src/AmazonConnect/Requests/DomainApi/ListDomainsAmazonConnectServiceDomainApiRequest.cs` |
| `XAmzTargetListDomains` | `src/AmazonConnect/Models/Enums/XAmzTargetListDomains.cs` |
| `ListDomainsAmazonConnectServiceDomainApiError` | `src/AmazonConnect/Errors/ListDomainsAmazonConnectServiceDomainApiError.cs` |

### UpdateDomain

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDomain(UpdateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `UpdateDomainResponse`
- **Result**: `Task<ApiResult<UpdateDomainResponse, UpdateDomainError>> UpdateDomainAsResult(UpdateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDomainOperationRequest` | `src/AmazonConnect/Requests/DomainApi/UpdateDomainOperationRequest.cs` |
| `DomainsRequestUpdateDomain` | `src/AmazonConnect/Models/DomainsRequestUpdateDomain.cs` |
| `UpdateDomainResponse` | `src/AmazonConnect/Models/UpdateDomainResponse.cs` |
| `UpdateDomainError` | `src/AmazonConnect/Errors/UpdateDomainError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### UpdateDomainAmazonConnectServiceDomainApi

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDomainAmazonConnectServiceDomainApi(UpdateDomainAmazonConnectServiceDomainApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateDomainAmazonConnectServiceDomainApiError>> UpdateDomainAmazonConnectServiceDomainApiAsResult(UpdateDomainAmazonConnectServiceDomainApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDomainAmazonConnectServiceDomainApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDomainAmazonConnectServiceDomainApiRequest` | `src/AmazonConnect/Requests/DomainApi/UpdateDomainAmazonConnectServiceDomainApiRequest.cs` |
| `XAmzTargetUpdateDomain` | `src/AmazonConnect/Models/Enums/XAmzTargetUpdateDomain.cs` |
| `UpdateDomainAmazonConnectServiceDomainApiError` | `src/AmazonConnect/Errors/UpdateDomainAmazonConnectServiceDomainApiError.cs` |

