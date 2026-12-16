<!-- Generated file — do not edit; regenerated with the SDK. -->

# FraudsterRegistrationJobApi — operations

Accessor: `client.FraudsterRegistrationJobApi` · Source: `src/AmazonConnect/Api/FraudsterRegistrationJobApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeFraudsterRegistrationJob

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFraudsterRegistrationJob(DescribeFraudsterRegistrationJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeFraudsterRegistrationJobError>> DescribeFraudsterRegistrationJobAsResult(DescribeFraudsterRegistrationJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFraudsterRegistrationJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFraudsterRegistrationJobOperationRequest` | `src/AmazonConnect/Requests/FraudsterRegistrationJobApi/DescribeFraudsterRegistrationJobOperationRequest.cs` |
| `XAmzTargetAmazonConnectServiceFraudsterRegistrationJobApi` | `src/AmazonConnect/Models/Enums/XAmzTargetAmazonConnectServiceFraudsterRegistrationJobApi.cs` |
| `DescribeFraudsterRegistrationJobError` | `src/AmazonConnect/Errors/DescribeFraudsterRegistrationJobError.cs` |

### ListFraudsterRegistrationJobs

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListFraudsterRegistrationJobs(ListFraudsterRegistrationJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListFraudsterRegistrationJobsError>> ListFraudsterRegistrationJobsAsResult(ListFraudsterRegistrationJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFraudsterRegistrationJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFraudsterRegistrationJobsOperationRequest` | `src/AmazonConnect/Requests/FraudsterRegistrationJobApi/ListFraudsterRegistrationJobsOperationRequest.cs` |
| `XAmzTargetListFraudsterRegistrationJobs` | `src/AmazonConnect/Models/Enums/XAmzTargetListFraudsterRegistrationJobs.cs` |
| `ListFraudsterRegistrationJobsError` | `src/AmazonConnect/Errors/ListFraudsterRegistrationJobsError.cs` |

### StartFraudsterRegistrationJob

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartFraudsterRegistrationJob(StartFraudsterRegistrationJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartFraudsterRegistrationJobError>> StartFraudsterRegistrationJobAsResult(StartFraudsterRegistrationJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartFraudsterRegistrationJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartFraudsterRegistrationJobOperationRequest` | `src/AmazonConnect/Requests/FraudsterRegistrationJobApi/StartFraudsterRegistrationJobOperationRequest.cs` |
| `XAmzTargetStartFraudsterRegistrationJob` | `src/AmazonConnect/Models/Enums/XAmzTargetStartFraudsterRegistrationJob.cs` |
| `StartFraudsterRegistrationJobError` | `src/AmazonConnect/Errors/StartFraudsterRegistrationJobError.cs` |

