<!-- Generated file — do not edit; regenerated with the SDK. -->

# RecommenderFilters — operations

Accessor: `client.RecommenderFilters` · Source: `src/AmazonConnect/Api/RecommenderFilters.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRecommenderFilter

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateRecommenderFilter(CreateRecommenderFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `RecommenderFilterName`
- **Returns**: `CreateRecommenderFilterResponse`
- **Result**: `Task<ApiResult<CreateRecommenderFilterResponse, CreateRecommenderFilterError>> CreateRecommenderFilterAsResult(CreateRecommenderFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRecommenderFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRecommenderFilterRequest` | `src/AmazonConnect/Requests/RecommenderFilters/CreateRecommenderFilterRequest.cs` |
| `DomainsRecommenderFiltersRequest` | `src/AmazonConnect/Models/DomainsRecommenderFiltersRequest.cs` |
| `CreateRecommenderFilterResponse` | `src/AmazonConnect/Models/CreateRecommenderFilterResponse.cs` |
| `CreateRecommenderFilterError` | `src/AmazonConnect/Errors/CreateRecommenderFilterError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DeleteRecommenderFilter

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRecommenderFilter(DeleteRecommenderFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `RecommenderFilterName`
- **Returns**: `DeleteRecommenderFilterResponse`
- **Result**: `Task<ApiResult<DeleteRecommenderFilterResponse, DeleteRecommenderFilterError>> DeleteRecommenderFilterAsResult(DeleteRecommenderFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRecommenderFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRecommenderFilterRequest` | `src/AmazonConnect/Requests/RecommenderFilters/DeleteRecommenderFilterRequest.cs` |
| `DeleteRecommenderFilterResponse` | `src/AmazonConnect/Models/DeleteRecommenderFilterResponse.cs` |
| `DeleteRecommenderFilterError` | `src/AmazonConnect/Errors/DeleteRecommenderFilterError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetRecommenderFilter

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRecommenderFilter(GetRecommenderFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `RecommenderFilterName`
- **Returns**: `GetRecommenderFilterResponse`
- **Result**: `Task<ApiResult<GetRecommenderFilterResponse, GetRecommenderFilterError>> GetRecommenderFilterAsResult(GetRecommenderFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRecommenderFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRecommenderFilterRequest` | `src/AmazonConnect/Requests/RecommenderFilters/GetRecommenderFilterRequest.cs` |
| `GetRecommenderFilterResponse` | `src/AmazonConnect/Models/GetRecommenderFilterResponse.cs` |
| `GetRecommenderFilterError` | `src/AmazonConnect/Errors/GetRecommenderFilterError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListRecommenderFilters

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRecommenderFilters(ListRecommenderFiltersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `max-results` ← `MaxResults`, `next-token` ← `NextToken`
- **Returns**: `ListRecommenderFiltersResponse`
- **Result**: `Task<ApiResult<ListRecommenderFiltersResponse, ListRecommenderFiltersError>> ListRecommenderFiltersAsResult(ListRecommenderFiltersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRecommenderFiltersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRecommenderFiltersRequest` | `src/AmazonConnect/Requests/RecommenderFilters/ListRecommenderFiltersRequest.cs` |
| `ListRecommenderFiltersResponse` | `src/AmazonConnect/Models/ListRecommenderFiltersResponse.cs` |
| `ListRecommenderFiltersError` | `src/AmazonConnect/Errors/ListRecommenderFiltersError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

