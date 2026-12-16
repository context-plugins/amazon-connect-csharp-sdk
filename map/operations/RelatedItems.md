<!-- Generated file — do not edit; regenerated with the SDK. -->

# RelatedItems — operations

Accessor: `client.RelatedItems` · Source: `src/AmazonConnect/Api/RelatedItems.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRelatedItem

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateRelatedItem(CreateRelatedItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`, `CaseId`
- **Returns**: `CreateRelatedItemResponse`
- **Result**: `Task<ApiResult<CreateRelatedItemResponse, CreateRelatedItemError>> CreateRelatedItemAsResult(CreateRelatedItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRelatedItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesServiceQuotaExceededException([NotNullWhen(true)] out CasesServiceQuotaExceededException? value)` [402] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRelatedItemRequest` | `src/AmazonConnect/Requests/RelatedItems/CreateRelatedItemRequest.cs` |
| `DomainsCasesRelatedItemsRequest` | `src/AmazonConnect/Models/DomainsCasesRelatedItemsRequest.cs` |
| `CreateRelatedItemResponse` | `src/AmazonConnect/Models/CreateRelatedItemResponse.cs` |
| `CreateRelatedItemError` | `src/AmazonConnect/Errors/CreateRelatedItemError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesServiceQuotaExceededException` | `src/AmazonConnect/Models/CasesServiceQuotaExceededException.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### DeleteRelatedItem

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRelatedItem(DeleteRelatedItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`, `CaseId`, `RelatedItemId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteRelatedItemError>> DeleteRelatedItemAsResult(DeleteRelatedItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRelatedItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRelatedItemRequest` | `src/AmazonConnect/Requests/RelatedItems/DeleteRelatedItemRequest.cs` |
| `DeleteRelatedItemError` | `src/AmazonConnect/Errors/DeleteRelatedItemError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### UpdateRelatedItem

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRelatedItem(UpdateRelatedItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`, `CaseId`, `RelatedItemId`
- **Returns**: `UpdateRelatedItemResponse`
- **Result**: `Task<ApiResult<UpdateRelatedItemResponse, UpdateRelatedItemError>> UpdateRelatedItemAsResult(UpdateRelatedItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRelatedItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesServiceQuotaExceededException([NotNullWhen(true)] out CasesServiceQuotaExceededException? value)` [402] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRelatedItemRequest` | `src/AmazonConnect/Requests/RelatedItems/UpdateRelatedItemRequest.cs` |
| `DomainsCasesRelatedItemsRelatedItemIdRequest` | `src/AmazonConnect/Models/DomainsCasesRelatedItemsRelatedItemIdRequest.cs` |
| `UpdateRelatedItemResponse` | `src/AmazonConnect/Models/UpdateRelatedItemResponse.cs` |
| `UpdateRelatedItemError` | `src/AmazonConnect/Errors/UpdateRelatedItemError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesServiceQuotaExceededException` | `src/AmazonConnect/Models/CasesServiceQuotaExceededException.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

