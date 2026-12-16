<!-- Generated file — do not edit; regenerated with the SDK. -->

# ObjectTypes — operations

Accessor: `client.ObjectTypes` · Source: `src/AmazonConnect/Api/ObjectTypes.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteProfileObjectType

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProfileObjectType(DeleteProfileObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `ObjectTypeName`
- **Returns**: `DeleteProfileObjectTypeResponse`
- **Result**: `Task<ApiResult<DeleteProfileObjectTypeResponse, DeleteProfileObjectTypeError>> DeleteProfileObjectTypeAsResult(DeleteProfileObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteProfileObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProfileObjectTypeRequest` | `src/AmazonConnect/Requests/ObjectTypes/DeleteProfileObjectTypeRequest.cs` |
| `DeleteProfileObjectTypeResponse` | `src/AmazonConnect/Models/DeleteProfileObjectTypeResponse.cs` |
| `DeleteProfileObjectTypeError` | `src/AmazonConnect/Errors/DeleteProfileObjectTypeError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetProfileObjectType

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetProfileObjectType(GetProfileObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `ObjectTypeName`
- **Returns**: `GetProfileObjectTypeResponse`
- **Result**: `Task<ApiResult<GetProfileObjectTypeResponse, GetProfileObjectTypeError>> GetProfileObjectTypeAsResult(GetProfileObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetProfileObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProfileObjectTypeRequest` | `src/AmazonConnect/Requests/ObjectTypes/GetProfileObjectTypeRequest.cs` |
| `GetProfileObjectTypeResponse` | `src/AmazonConnect/Models/GetProfileObjectTypeResponse.cs` |
| `GetProfileObjectTypeError` | `src/AmazonConnect/Errors/GetProfileObjectTypeError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListProfileObjectTypes

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListProfileObjectTypes(ListProfileObjectTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ListProfileObjectTypesResponse`
- **Result**: `Task<ApiResult<ListProfileObjectTypesResponse, ListProfileObjectTypesError>> ListProfileObjectTypesAsResult(ListProfileObjectTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProfileObjectTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProfileObjectTypesRequest` | `src/AmazonConnect/Requests/ObjectTypes/ListProfileObjectTypesRequest.cs` |
| `ListProfileObjectTypesResponse` | `src/AmazonConnect/Models/ListProfileObjectTypesResponse.cs` |
| `ListProfileObjectTypesError` | `src/AmazonConnect/Errors/ListProfileObjectTypesError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### PutProfileObjectType

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `PutProfileObjectType(PutProfileObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `ObjectTypeName`
- **Returns**: `PutProfileObjectTypeResponse`
- **Result**: `Task<ApiResult<PutProfileObjectTypeResponse, PutProfileObjectTypeError>> PutProfileObjectTypeAsResult(PutProfileObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutProfileObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutProfileObjectTypeRequest` | `src/AmazonConnect/Requests/ObjectTypes/PutProfileObjectTypeRequest.cs` |
| `DomainsObjectTypesRequest` | `src/AmazonConnect/Models/DomainsObjectTypesRequest.cs` |
| `PutProfileObjectTypeResponse` | `src/AmazonConnect/Models/PutProfileObjectTypeResponse.cs` |
| `PutProfileObjectTypeError` | `src/AmazonConnect/Errors/PutProfileObjectTypeError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

