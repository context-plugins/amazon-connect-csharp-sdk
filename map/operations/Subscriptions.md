<!-- Generated file — do not edit; regenerated with the SDK. -->

# Subscriptions — operations

Accessor: `client.Subscriptions` · Source: `src/AmazonConnect/Api/Subscriptions.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteSegmentSubscription

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSegmentSubscription(DeleteSegmentSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `SegmentDefinitionName`
- **Returns**: `DeleteSegmentSubscriptionResponse`
- **Result**: `Task<ApiResult<DeleteSegmentSubscriptionResponse, DeleteSegmentSubscriptionError>> DeleteSegmentSubscriptionAsResult(DeleteSegmentSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSegmentSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSegmentSubscriptionRequest` | `src/AmazonConnect/Requests/Subscriptions/DeleteSegmentSubscriptionRequest.cs` |
| `DeleteSegmentSubscriptionResponse` | `src/AmazonConnect/Models/DeleteSegmentSubscriptionResponse.cs` |
| `DeleteSegmentSubscriptionError` | `src/AmazonConnect/Errors/DeleteSegmentSubscriptionError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetSegmentSubscription

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSegmentSubscription(GetSegmentSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `SegmentDefinitionName`
- **Returns**: `GetSegmentSubscriptionResponse`
- **Result**: `Task<ApiResult<GetSegmentSubscriptionResponse, GetSegmentSubscriptionError>> GetSegmentSubscriptionAsResult(GetSegmentSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSegmentSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSegmentSubscriptionRequest` | `src/AmazonConnect/Requests/Subscriptions/GetSegmentSubscriptionRequest.cs` |
| `GetSegmentSubscriptionResponse` | `src/AmazonConnect/Models/GetSegmentSubscriptionResponse.cs` |
| `GetSegmentSubscriptionError` | `src/AmazonConnect/Errors/GetSegmentSubscriptionError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### PutSegmentSubscription

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `PutSegmentSubscription(PutSegmentSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `SegmentDefinitionName`
- **Returns**: `PutSegmentSubscriptionResponse`
- **Result**: `Task<ApiResult<PutSegmentSubscriptionResponse, PutSegmentSubscriptionError>> PutSegmentSubscriptionAsResult(PutSegmentSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutSegmentSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutSegmentSubscriptionRequest` | `src/AmazonConnect/Requests/Subscriptions/PutSegmentSubscriptionRequest.cs` |
| `DomainsSegmentDefinitionsSubscriptionsRequest` | `src/AmazonConnect/Models/DomainsSegmentDefinitionsSubscriptionsRequest.cs` |
| `PutSegmentSubscriptionResponse` | `src/AmazonConnect/Models/PutSegmentSubscriptionResponse.cs` |
| `PutSegmentSubscriptionError` | `src/AmazonConnect/Errors/PutSegmentSubscriptionError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

