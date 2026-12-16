<!-- Generated file — do not edit; regenerated with the SDK. -->

# SegmentStreams — operations

Accessor: `client.SegmentStreams` · Source: `src/AmazonConnect/Api/SegmentStreams.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateStreamForSegments

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateStreamForSegments(AssociateStreamForSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateStreamForSegmentsError>> AssociateStreamForSegmentsAsResult(AssociateStreamForSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateStreamForSegmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateStreamForSegmentsRequest` | `src/AmazonConnect/Requests/SegmentStreams/AssociateStreamForSegmentsRequest.cs` |
| `DomainsSegmentStreamsRequest` | `src/AmazonConnect/Models/DomainsSegmentStreamsRequest.cs` |
| `AssociateStreamForSegmentsError` | `src/AmazonConnect/Errors/AssociateStreamForSegmentsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DisassociateStreamForSegments

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateStreamForSegments(DisassociateStreamForSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DisassociateStreamForSegmentsResponse`
- **Result**: `Task<ApiResult<DisassociateStreamForSegmentsResponse, DisassociateStreamForSegmentsError>> DisassociateStreamForSegmentsAsResult(DisassociateStreamForSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateStreamForSegmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateStreamForSegmentsRequest` | `src/AmazonConnect/Requests/SegmentStreams/DisassociateStreamForSegmentsRequest.cs` |
| `DisassociateStreamForSegmentsResponse` | `src/AmazonConnect/Models/DisassociateStreamForSegmentsResponse.cs` |
| `DisassociateStreamForSegmentsError` | `src/AmazonConnect/Errors/DisassociateStreamForSegmentsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetStreamForSegments

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetStreamForSegments(GetStreamForSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `GetStreamForSegmentsResponse`
- **Result**: `Task<ApiResult<GetStreamForSegmentsResponse, GetStreamForSegmentsError>> GetStreamForSegmentsAsResult(GetStreamForSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStreamForSegmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStreamForSegmentsRequest` | `src/AmazonConnect/Requests/SegmentStreams/GetStreamForSegmentsRequest.cs` |
| `GetStreamForSegmentsResponse` | `src/AmazonConnect/Models/GetStreamForSegmentsResponse.cs` |
| `GetStreamForSegmentsError` | `src/AmazonConnect/Errors/GetStreamForSegmentsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

