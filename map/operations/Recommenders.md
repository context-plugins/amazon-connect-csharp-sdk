<!-- Generated file — do not edit; regenerated with the SDK. -->

# Recommenders — operations

Accessor: `client.Recommenders` · Source: `src/AmazonConnect/Api/Recommenders.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRecommender

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateRecommender(CreateRecommenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `RecommenderName`
- **Returns**: `CreateRecommenderResponse`
- **Result**: `Task<ApiResult<CreateRecommenderResponse, CreateRecommenderError>> CreateRecommenderAsResult(CreateRecommenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRecommenderError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRecommenderRequest` | `src/AmazonConnect/Requests/Recommenders/CreateRecommenderRequest.cs` |
| `DomainsRecommendersRequest` | `src/AmazonConnect/Models/DomainsRecommendersRequest.cs` |
| `CreateRecommenderResponse` | `src/AmazonConnect/Models/CreateRecommenderResponse.cs` |
| `CreateRecommenderError` | `src/AmazonConnect/Errors/CreateRecommenderError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DeleteRecommender

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRecommender(DeleteRecommenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `RecommenderName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteRecommenderError>> DeleteRecommenderAsResult(DeleteRecommenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRecommenderError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRecommenderRequest` | `src/AmazonConnect/Requests/Recommenders/DeleteRecommenderRequest.cs` |
| `DeleteRecommenderError` | `src/AmazonConnect/Errors/DeleteRecommenderError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetRecommender

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRecommender(GetRecommenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `RecommenderName`
- **Query params (wire ← C#)**: `training-metrics-count` ← `TrainingMetricsCount`
- **Returns**: `GetRecommenderResponse`
- **Result**: `Task<ApiResult<GetRecommenderResponse, GetRecommenderError>> GetRecommenderAsResult(GetRecommenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRecommenderError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRecommenderRequest` | `src/AmazonConnect/Requests/Recommenders/GetRecommenderRequest.cs` |
| `GetRecommenderResponse` | `src/AmazonConnect/Models/GetRecommenderResponse.cs` |
| `GetRecommenderError` | `src/AmazonConnect/Errors/GetRecommenderError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListRecommenders

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRecommenders(ListRecommendersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `max-results` ← `MaxResults`, `next-token` ← `NextToken`
- **Returns**: `ListRecommendersResponse`
- **Result**: `Task<ApiResult<ListRecommendersResponse, ListRecommendersError>> ListRecommendersAsResult(ListRecommendersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRecommendersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRecommendersRequest` | `src/AmazonConnect/Requests/Recommenders/ListRecommendersRequest.cs` |
| `ListRecommendersResponse` | `src/AmazonConnect/Models/ListRecommendersResponse.cs` |
| `ListRecommendersError` | `src/AmazonConnect/Errors/ListRecommendersError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### UpdateRecommender

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRecommender(UpdateRecommenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `RecommenderName`
- **Returns**: `UpdateRecommenderResponse`
- **Result**: `Task<ApiResult<UpdateRecommenderResponse, UpdateRecommenderError>> UpdateRecommenderAsResult(UpdateRecommenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRecommenderError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRecommenderRequest` | `src/AmazonConnect/Requests/Recommenders/UpdateRecommenderRequest.cs` |
| `DomainsRecommendersRequestUpdateRecommender` | `src/AmazonConnect/Models/DomainsRecommendersRequestUpdateRecommender.cs` |
| `UpdateRecommenderResponse` | `src/AmazonConnect/Models/UpdateRecommenderResponse.cs` |
| `UpdateRecommenderError` | `src/AmazonConnect/Errors/UpdateRecommenderError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

