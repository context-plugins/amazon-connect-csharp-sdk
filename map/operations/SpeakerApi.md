<!-- Generated file — do not edit; regenerated with the SDK. -->

# SpeakerApi — operations

Accessor: `client.SpeakerApi` · Source: `src/AmazonConnect/Api/SpeakerApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteSpeaker

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSpeaker(DeleteSpeakerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteSpeakerError>> DeleteSpeakerAsResult(DeleteSpeakerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSpeakerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSpeakerOperationRequest` | `src/AmazonConnect/Requests/SpeakerApi/DeleteSpeakerOperationRequest.cs` |
| `XAmzTargetAmazonConnectServiceSpeakerApi` | `src/AmazonConnect/Models/Enums/XAmzTargetAmazonConnectServiceSpeakerApi.cs` |
| `DeleteSpeakerError` | `src/AmazonConnect/Errors/DeleteSpeakerError.cs` |

### DescribeSpeaker

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSpeaker(DescribeSpeakerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeSpeakerError>> DescribeSpeakerAsResult(DescribeSpeakerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeSpeakerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSpeakerOperationRequest` | `src/AmazonConnect/Requests/SpeakerApi/DescribeSpeakerOperationRequest.cs` |
| `XAmzTargetDescribeSpeaker` | `src/AmazonConnect/Models/Enums/XAmzTargetDescribeSpeaker.cs` |
| `DescribeSpeakerError` | `src/AmazonConnect/Errors/DescribeSpeakerError.cs` |

### ListSpeakers

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSpeakers(ListSpeakersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSpeakersError>> ListSpeakersAsResult(ListSpeakersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSpeakersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSpeakersOperationRequest` | `src/AmazonConnect/Requests/SpeakerApi/ListSpeakersOperationRequest.cs` |
| `XAmzTargetListSpeakers` | `src/AmazonConnect/Models/Enums/XAmzTargetListSpeakers.cs` |
| `ListSpeakersError` | `src/AmazonConnect/Errors/ListSpeakersError.cs` |

