<!-- Generated file — do not edit; regenerated with the SDK. -->

# RecommenderSchemas — operations

Accessor: `client.RecommenderSchemas` · Source: `src/AmazonConnect/Api/RecommenderSchemas.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRecommenderSchema

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateRecommenderSchema(CreateRecommenderSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `RecommenderSchemaName`
- **Returns**: `CreateRecommenderSchemaResponse`
- **Error**: `ApiException<CreateRecommenderSchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRecommenderSchemaRequest` | `src/AmazonConnect/Requests/RecommenderSchemas/CreateRecommenderSchemaRequest.cs` |
| `DomainsRecommenderSchemasRequest` | `src/AmazonConnect/Models/DomainsRecommenderSchemasRequest.cs` |
| `CreateRecommenderSchemaResponse` | `src/AmazonConnect/Models/CreateRecommenderSchemaResponse.cs` |
| `CreateRecommenderSchemaError` | `src/AmazonConnect/Errors/CreateRecommenderSchemaError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DeleteRecommenderSchema

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRecommenderSchema(DeleteRecommenderSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `RecommenderSchemaName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteRecommenderSchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRecommenderSchemaRequest` | `src/AmazonConnect/Requests/RecommenderSchemas/DeleteRecommenderSchemaRequest.cs` |
| `DeleteRecommenderSchemaError` | `src/AmazonConnect/Errors/DeleteRecommenderSchemaError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetRecommenderSchema

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRecommenderSchema(GetRecommenderSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `RecommenderSchemaName`
- **Returns**: `GetRecommenderSchemaResponse`
- **Error**: `ApiException<GetRecommenderSchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRecommenderSchemaRequest` | `src/AmazonConnect/Requests/RecommenderSchemas/GetRecommenderSchemaRequest.cs` |
| `GetRecommenderSchemaResponse` | `src/AmazonConnect/Models/GetRecommenderSchemaResponse.cs` |
| `GetRecommenderSchemaError` | `src/AmazonConnect/Errors/GetRecommenderSchemaError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListRecommenderSchemas

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRecommenderSchemas(ListRecommenderSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `max-results` ← `MaxResults`, `next-token` ← `NextToken`
- **Returns**: `ListRecommenderSchemasResponse`
- **Error**: `ApiException<ListRecommenderSchemasError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRecommenderSchemasRequest` | `src/AmazonConnect/Requests/RecommenderSchemas/ListRecommenderSchemasRequest.cs` |
| `ListRecommenderSchemasResponse` | `src/AmazonConnect/Models/ListRecommenderSchemasResponse.cs` |
| `ListRecommenderSchemasError` | `src/AmazonConnect/Errors/ListRecommenderSchemasError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

