<!-- Generated file — do not edit; regenerated with the SDK. -->

# SpeakerEnrollmentJobApi — operations

Accessor: `client.SpeakerEnrollmentJobApi` · Source: `src/AmazonConnect/Api/SpeakerEnrollmentJobApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeSpeakerEnrollmentJob

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSpeakerEnrollmentJob(DescribeSpeakerEnrollmentJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeSpeakerEnrollmentJobError>> DescribeSpeakerEnrollmentJobAsResult(DescribeSpeakerEnrollmentJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeSpeakerEnrollmentJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSpeakerEnrollmentJobOperationRequest` | `src/AmazonConnect/Requests/SpeakerEnrollmentJobApi/DescribeSpeakerEnrollmentJobOperationRequest.cs` |
| `XAmzTargetAmazonConnectServiceSpeakerEnrollmentJobApi` | `src/AmazonConnect/Models/Enums/XAmzTargetAmazonConnectServiceSpeakerEnrollmentJobApi.cs` |
| `DescribeSpeakerEnrollmentJobError` | `src/AmazonConnect/Errors/DescribeSpeakerEnrollmentJobError.cs` |

### ListSpeakerEnrollmentJobs

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSpeakerEnrollmentJobs(ListSpeakerEnrollmentJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSpeakerEnrollmentJobsError>> ListSpeakerEnrollmentJobsAsResult(ListSpeakerEnrollmentJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSpeakerEnrollmentJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSpeakerEnrollmentJobsOperationRequest` | `src/AmazonConnect/Requests/SpeakerEnrollmentJobApi/ListSpeakerEnrollmentJobsOperationRequest.cs` |
| `XAmzTargetListSpeakerEnrollmentJobs` | `src/AmazonConnect/Models/Enums/XAmzTargetListSpeakerEnrollmentJobs.cs` |
| `ListSpeakerEnrollmentJobsError` | `src/AmazonConnect/Errors/ListSpeakerEnrollmentJobsError.cs` |

### StartSpeakerEnrollmentJob

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartSpeakerEnrollmentJob(StartSpeakerEnrollmentJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartSpeakerEnrollmentJobError>> StartSpeakerEnrollmentJobAsResult(StartSpeakerEnrollmentJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartSpeakerEnrollmentJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartSpeakerEnrollmentJobOperationRequest` | `src/AmazonConnect/Requests/SpeakerEnrollmentJobApi/StartSpeakerEnrollmentJobOperationRequest.cs` |
| `XAmzTargetStartSpeakerEnrollmentJob` | `src/AmazonConnect/Models/Enums/XAmzTargetStartSpeakerEnrollmentJob.cs` |
| `StartSpeakerEnrollmentJobError` | `src/AmazonConnect/Errors/StartSpeakerEnrollmentJobError.cs` |

