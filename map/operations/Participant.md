<!-- Generated file — do not edit; regenerated with the SDK. -->

# Participant — operations

Accessor: `client.Participant` · Source: `src/AmazonConnect/Api/Participant.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelParticipantAuthentication

- **Server group**: `DefaultAmazonConnectServiceParticipantApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CancelParticipantAuthentication(CancelParticipantAuthenticationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzBearer`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CancelParticipantAuthenticationError>> CancelParticipantAuthenticationAsResult(CancelParticipantAuthenticationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelParticipantAuthenticationError>` — **Case A (typed)**
- **Error accessors**: `TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value)` [400] · `TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value)` [403] · `TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value)` [429] · `TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelParticipantAuthenticationRequest` | `src/AmazonConnect/Requests/Participant/CancelParticipantAuthenticationRequest.cs` |
| `ParticipantCancelAuthenticationRequest` | `src/AmazonConnect/Models/ParticipantCancelAuthenticationRequest.cs` |
| `CancelParticipantAuthenticationError` | `src/AmazonConnect/Errors/CancelParticipantAuthenticationError.cs` |
| `ParticipantConnectValidationException` | `src/AmazonConnect/Models/ParticipantConnectValidationException.cs` |
| `ParticipantConnectAccessDeniedException` | `src/AmazonConnect/Models/ParticipantConnectAccessDeniedException.cs` |
| `ParticipantConnectThrottlingException` | `src/AmazonConnect/Models/ParticipantConnectThrottlingException.cs` |
| `ParticipantConnectInternalServerException` | `src/AmazonConnect/Models/ParticipantConnectInternalServerException.cs` |

### CompleteAttachmentUpload

- **Server group**: `DefaultAmazonConnectServiceParticipantApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CompleteAttachmentUpload(CompleteAttachmentUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzBearer`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CompleteAttachmentUploadError>> CompleteAttachmentUploadAsResult(CompleteAttachmentUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CompleteAttachmentUploadError>` — **Case A (typed)**
- **Error accessors**: `TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value)` [400] · `TryGetParticipantConnectServiceQuotaExceededException([NotNullWhen(true)] out ParticipantConnectServiceQuotaExceededException? value)` [402] · `TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value)` [403] · `TryGetParticipantConnectConflictException([NotNullWhen(true)] out ParticipantConnectConflictException? value)` [409] · `TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value)` [429] · `TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompleteAttachmentUploadRequest` | `src/AmazonConnect/Requests/Participant/CompleteAttachmentUploadRequest.cs` |
| `ParticipantCompleteAttachmentUploadRequest` | `src/AmazonConnect/Models/ParticipantCompleteAttachmentUploadRequest.cs` |
| `CompleteAttachmentUploadError` | `src/AmazonConnect/Errors/CompleteAttachmentUploadError.cs` |
| `ParticipantConnectValidationException` | `src/AmazonConnect/Models/ParticipantConnectValidationException.cs` |
| `ParticipantConnectServiceQuotaExceededException` | `src/AmazonConnect/Models/ParticipantConnectServiceQuotaExceededException.cs` |
| `ParticipantConnectAccessDeniedException` | `src/AmazonConnect/Models/ParticipantConnectAccessDeniedException.cs` |
| `ParticipantConnectConflictException` | `src/AmazonConnect/Models/ParticipantConnectConflictException.cs` |
| `ParticipantConnectThrottlingException` | `src/AmazonConnect/Models/ParticipantConnectThrottlingException.cs` |
| `ParticipantConnectInternalServerException` | `src/AmazonConnect/Models/ParticipantConnectInternalServerException.cs` |

### CreateParticipantConnection

- **Server group**: `DefaultAmazonConnectServiceParticipantApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateParticipantConnection(CreateParticipantConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzBearer`
- **Returns**: `CreateParticipantConnectionResponse`
- **Result**: `Task<ApiResult<CreateParticipantConnectionResponse, CreateParticipantConnectionError>> CreateParticipantConnectionAsResult(CreateParticipantConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateParticipantConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value)` [400] · `TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value)` [403] · `TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value)` [429] · `TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateParticipantConnectionRequest` | `src/AmazonConnect/Requests/Participant/CreateParticipantConnectionRequest.cs` |
| `ParticipantConnectionRequest` | `src/AmazonConnect/Models/ParticipantConnectionRequest.cs` |
| `CreateParticipantConnectionResponse` | `src/AmazonConnect/Models/CreateParticipantConnectionResponse.cs` |
| `CreateParticipantConnectionError` | `src/AmazonConnect/Errors/CreateParticipantConnectionError.cs` |
| `ParticipantConnectValidationException` | `src/AmazonConnect/Models/ParticipantConnectValidationException.cs` |
| `ParticipantConnectAccessDeniedException` | `src/AmazonConnect/Models/ParticipantConnectAccessDeniedException.cs` |
| `ParticipantConnectThrottlingException` | `src/AmazonConnect/Models/ParticipantConnectThrottlingException.cs` |
| `ParticipantConnectInternalServerException` | `src/AmazonConnect/Models/ParticipantConnectInternalServerException.cs` |

### DescribeView

- **Server group**: `DefaultAmazonConnectServiceParticipantApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeView(DescribeViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ViewToken`, `XAmzBearer`
- **Returns**: `DescribeViewResponse`
- **Result**: `Task<ApiResult<DescribeViewResponse, DescribeViewError>> DescribeViewAsResult(DescribeViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeViewError>` — **Case A (typed)**
- **Error accessors**: `TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value)` [400] · `TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value)` [403] · `TryGetParticipantConnectResourceNotFoundException([NotNullWhen(true)] out ParticipantConnectResourceNotFoundException? value)` [404] · `TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value)` [429] · `TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeViewRequest` | `src/AmazonConnect/Requests/Participant/DescribeViewRequest.cs` |
| `DescribeViewResponse` | `src/AmazonConnect/Models/DescribeViewResponse.cs` |
| `DescribeViewError` | `src/AmazonConnect/Errors/DescribeViewError.cs` |
| `ParticipantConnectValidationException` | `src/AmazonConnect/Models/ParticipantConnectValidationException.cs` |
| `ParticipantConnectAccessDeniedException` | `src/AmazonConnect/Models/ParticipantConnectAccessDeniedException.cs` |
| `ParticipantConnectResourceNotFoundException` | `src/AmazonConnect/Models/ParticipantConnectResourceNotFoundException.cs` |
| `ParticipantConnectThrottlingException` | `src/AmazonConnect/Models/ParticipantConnectThrottlingException.cs` |
| `ParticipantConnectInternalServerException` | `src/AmazonConnect/Models/ParticipantConnectInternalServerException.cs` |

### DisconnectParticipant

- **Server group**: `DefaultAmazonConnectServiceParticipantApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DisconnectParticipant(DisconnectParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzBearer`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisconnectParticipantError>> DisconnectParticipantAsResult(DisconnectParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisconnectParticipantError>` — **Case A (typed)**
- **Error accessors**: `TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value)` [400] · `TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value)` [403] · `TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value)` [429] · `TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisconnectParticipantRequest` | `src/AmazonConnect/Requests/Participant/DisconnectParticipantRequest.cs` |
| `ParticipantDisconnectRequest` | `src/AmazonConnect/Models/ParticipantDisconnectRequest.cs` |
| `DisconnectParticipantError` | `src/AmazonConnect/Errors/DisconnectParticipantError.cs` |
| `ParticipantConnectValidationException` | `src/AmazonConnect/Models/ParticipantConnectValidationException.cs` |
| `ParticipantConnectAccessDeniedException` | `src/AmazonConnect/Models/ParticipantConnectAccessDeniedException.cs` |
| `ParticipantConnectThrottlingException` | `src/AmazonConnect/Models/ParticipantConnectThrottlingException.cs` |
| `ParticipantConnectInternalServerException` | `src/AmazonConnect/Models/ParticipantConnectInternalServerException.cs` |

### GetAttachment

- **Server group**: `DefaultAmazonConnectServiceParticipantApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAttachment(GetAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzBearer`
- **Returns**: `GetAttachmentResponse`
- **Result**: `Task<ApiResult<GetAttachmentResponse, GetAttachmentError>> GetAttachmentAsResult(GetAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value)` [400] · `TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value)` [403] · `TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value)` [429] · `TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAttachmentRequest` | `src/AmazonConnect/Requests/Participant/GetAttachmentRequest.cs` |
| `ParticipantAttachmentRequest` | `src/AmazonConnect/Models/ParticipantAttachmentRequest.cs` |
| `GetAttachmentResponse` | `src/AmazonConnect/Models/GetAttachmentResponse.cs` |
| `GetAttachmentError` | `src/AmazonConnect/Errors/GetAttachmentError.cs` |
| `ParticipantConnectValidationException` | `src/AmazonConnect/Models/ParticipantConnectValidationException.cs` |
| `ParticipantConnectAccessDeniedException` | `src/AmazonConnect/Models/ParticipantConnectAccessDeniedException.cs` |
| `ParticipantConnectThrottlingException` | `src/AmazonConnect/Models/ParticipantConnectThrottlingException.cs` |
| `ParticipantConnectInternalServerException` | `src/AmazonConnect/Models/ParticipantConnectInternalServerException.cs` |

### GetAuthenticationUrl

- **Server group**: `DefaultAmazonConnectServiceParticipantApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAuthenticationUrl(GetAuthenticationUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzBearer`
- **Returns**: `GetAuthenticationUrlResponse`
- **Result**: `Task<ApiResult<GetAuthenticationUrlResponse, GetAuthenticationUrlError>> GetAuthenticationUrlAsResult(GetAuthenticationUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAuthenticationUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value)` [400] · `TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value)` [403] · `TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value)` [429] · `TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAuthenticationUrlRequest` | `src/AmazonConnect/Requests/Participant/GetAuthenticationUrlRequest.cs` |
| `ParticipantAuthenticationUrlRequest` | `src/AmazonConnect/Models/ParticipantAuthenticationUrlRequest.cs` |
| `GetAuthenticationUrlResponse` | `src/AmazonConnect/Models/GetAuthenticationUrlResponse.cs` |
| `GetAuthenticationUrlError` | `src/AmazonConnect/Errors/GetAuthenticationUrlError.cs` |
| `ParticipantConnectValidationException` | `src/AmazonConnect/Models/ParticipantConnectValidationException.cs` |
| `ParticipantConnectAccessDeniedException` | `src/AmazonConnect/Models/ParticipantConnectAccessDeniedException.cs` |
| `ParticipantConnectThrottlingException` | `src/AmazonConnect/Models/ParticipantConnectThrottlingException.cs` |
| `ParticipantConnectInternalServerException` | `src/AmazonConnect/Models/ParticipantConnectInternalServerException.cs` |

### GetTranscript

- **Server group**: `DefaultAmazonConnectServiceParticipantApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetTranscript(GetTranscriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzBearer`
- **Returns**: `GetTranscriptResponse`
- **Result**: `Task<ApiResult<GetTranscriptResponse, GetTranscriptError>> GetTranscriptAsResult(GetTranscriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTranscriptError>` — **Case A (typed)**
- **Error accessors**: `TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value)` [400] · `TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value)` [403] · `TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value)` [429] · `TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTranscriptRequest` | `src/AmazonConnect/Requests/Participant/GetTranscriptRequest.cs` |
| `ParticipantTranscriptRequest` | `src/AmazonConnect/Models/ParticipantTranscriptRequest.cs` |
| `GetTranscriptResponse` | `src/AmazonConnect/Models/GetTranscriptResponse.cs` |
| `GetTranscriptError` | `src/AmazonConnect/Errors/GetTranscriptError.cs` |
| `ParticipantConnectValidationException` | `src/AmazonConnect/Models/ParticipantConnectValidationException.cs` |
| `ParticipantConnectAccessDeniedException` | `src/AmazonConnect/Models/ParticipantConnectAccessDeniedException.cs` |
| `ParticipantConnectThrottlingException` | `src/AmazonConnect/Models/ParticipantConnectThrottlingException.cs` |
| `ParticipantConnectInternalServerException` | `src/AmazonConnect/Models/ParticipantConnectInternalServerException.cs` |

### SendEvent

- **Server group**: `DefaultAmazonConnectServiceParticipantApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SendEvent(SendEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzBearer`
- **Returns**: `SendEventResponse`
- **Result**: `Task<ApiResult<SendEventResponse, SendEventError>> SendEventAsResult(SendEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value)` [400] · `TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value)` [403] · `TryGetParticipantConnectConflictException([NotNullWhen(true)] out ParticipantConnectConflictException? value)` [409] · `TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value)` [429] · `TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendEventRequest` | `src/AmazonConnect/Requests/Participant/SendEventRequest.cs` |
| `ParticipantEventRequest` | `src/AmazonConnect/Models/ParticipantEventRequest.cs` |
| `SendEventResponse` | `src/AmazonConnect/Models/SendEventResponse.cs` |
| `SendEventError` | `src/AmazonConnect/Errors/SendEventError.cs` |
| `ParticipantConnectValidationException` | `src/AmazonConnect/Models/ParticipantConnectValidationException.cs` |
| `ParticipantConnectAccessDeniedException` | `src/AmazonConnect/Models/ParticipantConnectAccessDeniedException.cs` |
| `ParticipantConnectConflictException` | `src/AmazonConnect/Models/ParticipantConnectConflictException.cs` |
| `ParticipantConnectThrottlingException` | `src/AmazonConnect/Models/ParticipantConnectThrottlingException.cs` |
| `ParticipantConnectInternalServerException` | `src/AmazonConnect/Models/ParticipantConnectInternalServerException.cs` |

### SendMessage

- **Server group**: `DefaultAmazonConnectServiceParticipantApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SendMessage(SendMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzBearer`
- **Returns**: `SendMessageResponse`
- **Result**: `Task<ApiResult<SendMessageResponse, SendMessageError>> SendMessageAsResult(SendMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value)` [400] · `TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value)` [403] · `TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value)` [429] · `TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendMessageRequest` | `src/AmazonConnect/Requests/Participant/SendMessageRequest.cs` |
| `ParticipantMessageRequest` | `src/AmazonConnect/Models/ParticipantMessageRequest.cs` |
| `SendMessageResponse` | `src/AmazonConnect/Models/SendMessageResponse.cs` |
| `SendMessageError` | `src/AmazonConnect/Errors/SendMessageError.cs` |
| `ParticipantConnectValidationException` | `src/AmazonConnect/Models/ParticipantConnectValidationException.cs` |
| `ParticipantConnectAccessDeniedException` | `src/AmazonConnect/Models/ParticipantConnectAccessDeniedException.cs` |
| `ParticipantConnectThrottlingException` | `src/AmazonConnect/Models/ParticipantConnectThrottlingException.cs` |
| `ParticipantConnectInternalServerException` | `src/AmazonConnect/Models/ParticipantConnectInternalServerException.cs` |

### StartAttachmentUpload

- **Server group**: `DefaultAmazonConnectServiceParticipantApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartAttachmentUpload(StartAttachmentUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzBearer`
- **Returns**: `StartAttachmentUploadResponse`
- **Result**: `Task<ApiResult<StartAttachmentUploadResponse, StartAttachmentUploadError>> StartAttachmentUploadAsResult(StartAttachmentUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartAttachmentUploadError>` — **Case A (typed)**
- **Error accessors**: `TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value)` [400] · `TryGetParticipantConnectServiceQuotaExceededException([NotNullWhen(true)] out ParticipantConnectServiceQuotaExceededException? value)` [402] · `TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value)` [403] · `TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value)` [429] · `TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAttachmentUploadRequest` | `src/AmazonConnect/Requests/Participant/StartAttachmentUploadRequest.cs` |
| `ParticipantStartAttachmentUploadRequest` | `src/AmazonConnect/Models/ParticipantStartAttachmentUploadRequest.cs` |
| `StartAttachmentUploadResponse` | `src/AmazonConnect/Models/StartAttachmentUploadResponse.cs` |
| `StartAttachmentUploadError` | `src/AmazonConnect/Errors/StartAttachmentUploadError.cs` |
| `ParticipantConnectValidationException` | `src/AmazonConnect/Models/ParticipantConnectValidationException.cs` |
| `ParticipantConnectServiceQuotaExceededException` | `src/AmazonConnect/Models/ParticipantConnectServiceQuotaExceededException.cs` |
| `ParticipantConnectAccessDeniedException` | `src/AmazonConnect/Models/ParticipantConnectAccessDeniedException.cs` |
| `ParticipantConnectThrottlingException` | `src/AmazonConnect/Models/ParticipantConnectThrottlingException.cs` |
| `ParticipantConnectInternalServerException` | `src/AmazonConnect/Models/ParticipantConnectInternalServerException.cs` |

