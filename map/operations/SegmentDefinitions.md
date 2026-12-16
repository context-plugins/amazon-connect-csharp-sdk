<!-- Generated file — do not edit; regenerated with the SDK. -->

# SegmentDefinitions — operations

Accessor: `client.SegmentDefinitions` · Source: `src/AmazonConnect/Api/SegmentDefinitions.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSegmentDefinition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateSegmentDefinition(CreateSegmentDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `SegmentDefinitionName`
- **Returns**: `CreateSegmentDefinitionResponse`
- **Result**: `Task<ApiResult<CreateSegmentDefinitionResponse, CreateSegmentDefinitionError>> CreateSegmentDefinitionAsResult(CreateSegmentDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSegmentDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSegmentDefinitionRequest` | `src/AmazonConnect/Requests/SegmentDefinitions/CreateSegmentDefinitionRequest.cs` |
| `DomainsSegmentDefinitionsRequest` | `src/AmazonConnect/Models/DomainsSegmentDefinitionsRequest.cs` |
| `CreateSegmentDefinitionResponse` | `src/AmazonConnect/Models/CreateSegmentDefinitionResponse.cs` |
| `CreateSegmentDefinitionError` | `src/AmazonConnect/Errors/CreateSegmentDefinitionError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DeleteSegmentDefinition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSegmentDefinition(DeleteSegmentDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `SegmentDefinitionName`
- **Returns**: `DeleteSegmentDefinitionResponse`
- **Result**: `Task<ApiResult<DeleteSegmentDefinitionResponse, DeleteSegmentDefinitionError>> DeleteSegmentDefinitionAsResult(DeleteSegmentDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSegmentDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSegmentDefinitionRequest` | `src/AmazonConnect/Requests/SegmentDefinitions/DeleteSegmentDefinitionRequest.cs` |
| `DeleteSegmentDefinitionResponse` | `src/AmazonConnect/Models/DeleteSegmentDefinitionResponse.cs` |
| `DeleteSegmentDefinitionError` | `src/AmazonConnect/Errors/DeleteSegmentDefinitionError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetSegmentDefinition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSegmentDefinition(GetSegmentDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `SegmentDefinitionName`
- **Returns**: `GetSegmentDefinitionResponse`
- **Result**: `Task<ApiResult<GetSegmentDefinitionResponse, GetSegmentDefinitionError>> GetSegmentDefinitionAsResult(GetSegmentDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSegmentDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSegmentDefinitionRequest` | `src/AmazonConnect/Requests/SegmentDefinitions/GetSegmentDefinitionRequest.cs` |
| `GetSegmentDefinitionResponse` | `src/AmazonConnect/Models/GetSegmentDefinitionResponse.cs` |
| `GetSegmentDefinitionError` | `src/AmazonConnect/Errors/GetSegmentDefinitionError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListSegmentDefinitions

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSegmentDefinitions(ListSegmentDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `max-results` ← `MaxResults`, `next-token` ← `NextToken`
- **Returns**: `ListSegmentDefinitionsResponse`
- **Result**: `Task<ApiResult<ListSegmentDefinitionsResponse, ListSegmentDefinitionsError>> ListSegmentDefinitionsAsResult(ListSegmentDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSegmentDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSegmentDefinitionsRequest` | `src/AmazonConnect/Requests/SegmentDefinitions/ListSegmentDefinitionsRequest.cs` |
| `ListSegmentDefinitionsResponse` | `src/AmazonConnect/Models/ListSegmentDefinitionsResponse.cs` |
| `ListSegmentDefinitionsError` | `src/AmazonConnect/Errors/ListSegmentDefinitionsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

