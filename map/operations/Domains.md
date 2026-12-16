<!-- Generated file — do not edit; regenerated with the SDK. -->

# Domains — operations

Accessor: `client.Domains` · Source: `src/AmazonConnect/Api/Domains.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListDomains2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDomains2(ListDomains2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ProfileListDomainsResponse`
- **Result**: `Task<ApiResult<ProfileListDomainsResponse, ListDomains2Error>> ListDomains2AsResult(ListDomains2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomains2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomains2Request` | `src/AmazonConnect/Requests/Domains/ListDomains2Request.cs` |
| `ProfileListDomainsResponse` | `src/AmazonConnect/Models/ProfileListDomainsResponse.cs` |
| `ListDomains2Error` | `src/AmazonConnect/Errors/ListDomains2Error.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListDomainsAmazonConnectServiceDomainsApi

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainsAmazonConnectServiceDomainsApi(ListDomainsAmazonConnectServiceDomainsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDomainsAmazonConnectServiceDomainsApiError>> ListDomainsAmazonConnectServiceDomainsApiAsResult(ListDomainsAmazonConnectServiceDomainsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainsAmazonConnectServiceDomainsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainsAmazonConnectServiceDomainsApiRequest` | `src/AmazonConnect/Requests/Domains/ListDomainsAmazonConnectServiceDomainsApiRequest.cs` |
| `XAmzTargetListDomains` | `src/AmazonConnect/Models/Enums/XAmzTargetListDomains.cs` |
| `ListDomainsAmazonConnectServiceDomainsApiError` | `src/AmazonConnect/Errors/ListDomainsAmazonConnectServiceDomainsApiError.cs` |

