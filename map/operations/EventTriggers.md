<!-- Generated file — do not edit; regenerated with the SDK. -->

# EventTriggers — operations

Accessor: `client.EventTriggers` · Source: `src/AmazonConnect/Api/EventTriggers.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEventTrigger

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateEventTrigger(CreateEventTriggerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `EventTriggerName`
- **Returns**: `CreateEventTriggerResponse`
- **Result**: `Task<ApiResult<CreateEventTriggerResponse, CreateEventTriggerError>> CreateEventTriggerAsResult(CreateEventTriggerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateEventTriggerError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEventTriggerRequest` | `src/AmazonConnect/Requests/EventTriggers/CreateEventTriggerRequest.cs` |
| `DomainsEventTriggersRequest` | `src/AmazonConnect/Models/DomainsEventTriggersRequest.cs` |
| `CreateEventTriggerResponse` | `src/AmazonConnect/Models/CreateEventTriggerResponse.cs` |
| `CreateEventTriggerError` | `src/AmazonConnect/Errors/CreateEventTriggerError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DeleteEventTrigger

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEventTrigger(DeleteEventTriggerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `EventTriggerName`
- **Returns**: `DeleteEventTriggerResponse`
- **Result**: `Task<ApiResult<DeleteEventTriggerResponse, DeleteEventTriggerError>> DeleteEventTriggerAsResult(DeleteEventTriggerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteEventTriggerError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEventTriggerRequest` | `src/AmazonConnect/Requests/EventTriggers/DeleteEventTriggerRequest.cs` |
| `DeleteEventTriggerResponse` | `src/AmazonConnect/Models/DeleteEventTriggerResponse.cs` |
| `DeleteEventTriggerError` | `src/AmazonConnect/Errors/DeleteEventTriggerError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetEventTrigger

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetEventTrigger(GetEventTriggerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `EventTriggerName`
- **Returns**: `GetEventTriggerResponse`
- **Result**: `Task<ApiResult<GetEventTriggerResponse, GetEventTriggerError>> GetEventTriggerAsResult(GetEventTriggerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEventTriggerError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEventTriggerRequest` | `src/AmazonConnect/Requests/EventTriggers/GetEventTriggerRequest.cs` |
| `GetEventTriggerResponse` | `src/AmazonConnect/Models/GetEventTriggerResponse.cs` |
| `GetEventTriggerError` | `src/AmazonConnect/Errors/GetEventTriggerError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListEventTriggers

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListEventTriggers(ListEventTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ListEventTriggersResponse`
- **Result**: `Task<ApiResult<ListEventTriggersResponse, ListEventTriggersError>> ListEventTriggersAsResult(ListEventTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEventTriggersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventTriggersRequest` | `src/AmazonConnect/Requests/EventTriggers/ListEventTriggersRequest.cs` |
| `ListEventTriggersResponse` | `src/AmazonConnect/Models/ListEventTriggersResponse.cs` |
| `ListEventTriggersError` | `src/AmazonConnect/Errors/ListEventTriggersError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### UpdateEventTrigger

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEventTrigger(UpdateEventTriggerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `EventTriggerName`
- **Returns**: `UpdateEventTriggerResponse`
- **Result**: `Task<ApiResult<UpdateEventTriggerResponse, UpdateEventTriggerError>> UpdateEventTriggerAsResult(UpdateEventTriggerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateEventTriggerError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEventTriggerRequest` | `src/AmazonConnect/Requests/EventTriggers/UpdateEventTriggerRequest.cs` |
| `DomainsEventTriggersRequestUpdateEventTrigger` | `src/AmazonConnect/Models/DomainsEventTriggersRequestUpdateEventTrigger.cs` |
| `UpdateEventTriggerResponse` | `src/AmazonConnect/Models/UpdateEventTriggerResponse.cs` |
| `UpdateEventTriggerError` | `src/AmazonConnect/Errors/UpdateEventTriggerError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

