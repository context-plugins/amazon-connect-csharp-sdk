<!-- Generated file — do not edit; regenerated with the SDK. -->

# DomainObjectTypes — operations

Accessor: `client.DomainObjectTypes` · Source: `src/AmazonConnect/Api/DomainObjectTypes.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteDomainObjectType

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDomainObjectType(DeleteDomainObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `ObjectTypeName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteDomainObjectTypeError>> DeleteDomainObjectTypeAsResult(DeleteDomainObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDomainObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDomainObjectTypeRequest` | `src/AmazonConnect/Requests/DomainObjectTypes/DeleteDomainObjectTypeRequest.cs` |
| `DeleteDomainObjectTypeError` | `src/AmazonConnect/Errors/DeleteDomainObjectTypeError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetDomainObjectType

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDomainObjectType(GetDomainObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `ObjectTypeName`
- **Returns**: `GetDomainObjectTypeResponse`
- **Result**: `Task<ApiResult<GetDomainObjectTypeResponse, GetDomainObjectTypeError>> GetDomainObjectTypeAsResult(GetDomainObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDomainObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDomainObjectTypeRequest` | `src/AmazonConnect/Requests/DomainObjectTypes/GetDomainObjectTypeRequest.cs` |
| `GetDomainObjectTypeResponse` | `src/AmazonConnect/Models/GetDomainObjectTypeResponse.cs` |
| `GetDomainObjectTypeError` | `src/AmazonConnect/Errors/GetDomainObjectTypeError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListDomainObjectTypes

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainObjectTypes(ListDomainObjectTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `max-results` ← `MaxResults`, `next-token` ← `NextToken`
- **Returns**: `ListDomainObjectTypesResponse`
- **Result**: `Task<ApiResult<ListDomainObjectTypesResponse, ListDomainObjectTypesError>> ListDomainObjectTypesAsResult(ListDomainObjectTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainObjectTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainObjectTypesRequest` | `src/AmazonConnect/Requests/DomainObjectTypes/ListDomainObjectTypesRequest.cs` |
| `ListDomainObjectTypesResponse` | `src/AmazonConnect/Models/ListDomainObjectTypesResponse.cs` |
| `ListDomainObjectTypesError` | `src/AmazonConnect/Errors/ListDomainObjectTypesError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### PutDomainObjectType

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `PutDomainObjectType(PutDomainObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `ObjectTypeName`
- **Returns**: `PutDomainObjectTypeResponse`
- **Result**: `Task<ApiResult<PutDomainObjectTypeResponse, PutDomainObjectTypeError>> PutDomainObjectTypeAsResult(PutDomainObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutDomainObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDomainObjectTypeRequest` | `src/AmazonConnect/Requests/DomainObjectTypes/PutDomainObjectTypeRequest.cs` |
| `DomainsDomainObjectTypesRequest` | `src/AmazonConnect/Models/DomainsDomainObjectTypesRequest.cs` |
| `PutDomainObjectTypeResponse` | `src/AmazonConnect/Models/PutDomainObjectTypeResponse.cs` |
| `PutDomainObjectTypeError` | `src/AmazonConnect/Errors/PutDomainObjectTypeError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

