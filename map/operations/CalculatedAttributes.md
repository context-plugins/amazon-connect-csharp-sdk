<!-- Generated file — do not edit; regenerated with the SDK. -->

# CalculatedAttributes — operations

Accessor: `client.CalculatedAttributes` · Source: `src/AmazonConnect/Api/CalculatedAttributes.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCalculatedAttributeDefinition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateCalculatedAttributeDefinition(CreateCalculatedAttributeDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `CalculatedAttributeName`
- **Returns**: `CreateCalculatedAttributeDefinitionResponse`
- **Result**: `Task<ApiResult<CreateCalculatedAttributeDefinitionResponse, CreateCalculatedAttributeDefinitionError>> CreateCalculatedAttributeDefinitionAsResult(CreateCalculatedAttributeDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCalculatedAttributeDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCalculatedAttributeDefinitionRequest` | `src/AmazonConnect/Requests/CalculatedAttributes/CreateCalculatedAttributeDefinitionRequest.cs` |
| `DomainsCalculatedAttributesRequest` | `src/AmazonConnect/Models/DomainsCalculatedAttributesRequest.cs` |
| `CreateCalculatedAttributeDefinitionResponse` | `src/AmazonConnect/Models/CreateCalculatedAttributeDefinitionResponse.cs` |
| `CreateCalculatedAttributeDefinitionError` | `src/AmazonConnect/Errors/CreateCalculatedAttributeDefinitionError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DeleteCalculatedAttributeDefinition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCalculatedAttributeDefinition(DeleteCalculatedAttributeDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `CalculatedAttributeName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCalculatedAttributeDefinitionError>> DeleteCalculatedAttributeDefinitionAsResult(DeleteCalculatedAttributeDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCalculatedAttributeDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCalculatedAttributeDefinitionRequest` | `src/AmazonConnect/Requests/CalculatedAttributes/DeleteCalculatedAttributeDefinitionRequest.cs` |
| `DeleteCalculatedAttributeDefinitionError` | `src/AmazonConnect/Errors/DeleteCalculatedAttributeDefinitionError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetCalculatedAttributeDefinition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCalculatedAttributeDefinition(GetCalculatedAttributeDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `CalculatedAttributeName`
- **Returns**: `GetCalculatedAttributeDefinitionResponse`
- **Result**: `Task<ApiResult<GetCalculatedAttributeDefinitionResponse, GetCalculatedAttributeDefinitionError>> GetCalculatedAttributeDefinitionAsResult(GetCalculatedAttributeDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCalculatedAttributeDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCalculatedAttributeDefinitionRequest` | `src/AmazonConnect/Requests/CalculatedAttributes/GetCalculatedAttributeDefinitionRequest.cs` |
| `GetCalculatedAttributeDefinitionResponse` | `src/AmazonConnect/Models/GetCalculatedAttributeDefinitionResponse.cs` |
| `GetCalculatedAttributeDefinitionError` | `src/AmazonConnect/Errors/GetCalculatedAttributeDefinitionError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetCalculatedAttributeForProfile

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCalculatedAttributeForProfile(GetCalculatedAttributeForProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `ProfileId`, `CalculatedAttributeName`
- **Returns**: `GetCalculatedAttributeForProfileResponse`
- **Result**: `Task<ApiResult<GetCalculatedAttributeForProfileResponse, GetCalculatedAttributeForProfileError>> GetCalculatedAttributeForProfileAsResult(GetCalculatedAttributeForProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCalculatedAttributeForProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCalculatedAttributeForProfileRequest` | `src/AmazonConnect/Requests/CalculatedAttributes/GetCalculatedAttributeForProfileRequest.cs` |
| `GetCalculatedAttributeForProfileResponse` | `src/AmazonConnect/Models/GetCalculatedAttributeForProfileResponse.cs` |
| `GetCalculatedAttributeForProfileError` | `src/AmazonConnect/Errors/GetCalculatedAttributeForProfileError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListCalculatedAttributeDefinitions

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListCalculatedAttributeDefinitions(ListCalculatedAttributeDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ListCalculatedAttributeDefinitionsResponse`
- **Result**: `Task<ApiResult<ListCalculatedAttributeDefinitionsResponse, ListCalculatedAttributeDefinitionsError>> ListCalculatedAttributeDefinitionsAsResult(ListCalculatedAttributeDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCalculatedAttributeDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCalculatedAttributeDefinitionsRequest` | `src/AmazonConnect/Requests/CalculatedAttributes/ListCalculatedAttributeDefinitionsRequest.cs` |
| `ListCalculatedAttributeDefinitionsResponse` | `src/AmazonConnect/Models/ListCalculatedAttributeDefinitionsResponse.cs` |
| `ListCalculatedAttributeDefinitionsError` | `src/AmazonConnect/Errors/ListCalculatedAttributeDefinitionsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListCalculatedAttributesForProfile

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListCalculatedAttributesForProfile(ListCalculatedAttributesForProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `ProfileId`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ListCalculatedAttributesForProfileResponse`
- **Result**: `Task<ApiResult<ListCalculatedAttributesForProfileResponse, ListCalculatedAttributesForProfileError>> ListCalculatedAttributesForProfileAsResult(ListCalculatedAttributesForProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCalculatedAttributesForProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCalculatedAttributesForProfileRequest` | `src/AmazonConnect/Requests/CalculatedAttributes/ListCalculatedAttributesForProfileRequest.cs` |
| `ListCalculatedAttributesForProfileResponse` | `src/AmazonConnect/Models/ListCalculatedAttributesForProfileResponse.cs` |
| `ListCalculatedAttributesForProfileError` | `src/AmazonConnect/Errors/ListCalculatedAttributesForProfileError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### UpdateCalculatedAttributeDefinition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCalculatedAttributeDefinition(UpdateCalculatedAttributeDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `CalculatedAttributeName`
- **Returns**: `UpdateCalculatedAttributeDefinitionResponse`
- **Result**: `Task<ApiResult<UpdateCalculatedAttributeDefinitionResponse, UpdateCalculatedAttributeDefinitionError>> UpdateCalculatedAttributeDefinitionAsResult(UpdateCalculatedAttributeDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCalculatedAttributeDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCalculatedAttributeDefinitionRequest` | `src/AmazonConnect/Requests/CalculatedAttributes/UpdateCalculatedAttributeDefinitionRequest.cs` |
| `DomainsCalculatedAttributesRequestUpdateCalculatedAttributeDefinition` | `src/AmazonConnect/Models/DomainsCalculatedAttributesRequestUpdateCalculatedAttributeDefinition.cs` |
| `UpdateCalculatedAttributeDefinitionResponse` | `src/AmazonConnect/Models/UpdateCalculatedAttributeDefinitionResponse.cs` |
| `UpdateCalculatedAttributeDefinitionError` | `src/AmazonConnect/Errors/UpdateCalculatedAttributeDefinitionError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

