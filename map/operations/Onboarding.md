<!-- Generated file — do not edit; regenerated with the SDK. -->

# Onboarding — operations

Accessor: `client.Onboarding` · Source: `src/AmazonConnect/Api/Onboarding.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteInstanceOnboardingJob

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInstanceOnboardingJob(DeleteInstanceOnboardingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteInstanceOnboardingJobError>> DeleteInstanceOnboardingJobAsResult(DeleteInstanceOnboardingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteInstanceOnboardingJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetInvalidStateException([NotNullWhen(true)] out InvalidStateException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInstanceOnboardingJobRequest` | `src/AmazonConnect/Requests/Onboarding/DeleteInstanceOnboardingJobRequest.cs` |
| `DeleteInstanceOnboardingJobError` | `src/AmazonConnect/Errors/DeleteInstanceOnboardingJobError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `InvalidStateException` | `src/AmazonConnect/Models/InvalidStateException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### DeleteInstanceOnboardingJob1

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInstanceOnboardingJob1(DeleteInstanceOnboardingJob1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteInstanceOnboardingJob1Error>> DeleteInstanceOnboardingJob1AsResult(DeleteInstanceOnboardingJob1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteInstanceOnboardingJob1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetInvalidStateException([NotNullWhen(true)] out InvalidStateException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInstanceOnboardingJob1Request` | `src/AmazonConnect/Requests/Onboarding/DeleteInstanceOnboardingJob1Request.cs` |
| `DeleteInstanceOnboardingJob1Error` | `src/AmazonConnect/Errors/DeleteInstanceOnboardingJob1Error.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `InvalidStateException` | `src/AmazonConnect/Models/InvalidStateException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### GetInstanceOnboardingJobStatus

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetInstanceOnboardingJobStatus(GetInstanceOnboardingJobStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Returns**: `GetInstanceOnboardingJobStatusResponse`
- **Result**: `Task<ApiResult<GetInstanceOnboardingJobStatusResponse, GetInstanceOnboardingJobStatusError>> GetInstanceOnboardingJobStatusAsResult(GetInstanceOnboardingJobStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInstanceOnboardingJobStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInstanceOnboardingJobStatusRequest` | `src/AmazonConnect/Requests/Onboarding/GetInstanceOnboardingJobStatusRequest.cs` |
| `GetInstanceOnboardingJobStatusResponse` | `src/AmazonConnect/Models/GetInstanceOnboardingJobStatusResponse.cs` |
| `GetInstanceOnboardingJobStatusError` | `src/AmazonConnect/Errors/GetInstanceOnboardingJobStatusError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### GetInstanceOnboardingJobStatus1

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetInstanceOnboardingJobStatus1(GetInstanceOnboardingJobStatus1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Returns**: `GetInstanceOnboardingJobStatusResponse`
- **Result**: `Task<ApiResult<GetInstanceOnboardingJobStatusResponse, GetInstanceOnboardingJobStatus1Error>> GetInstanceOnboardingJobStatus1AsResult(GetInstanceOnboardingJobStatus1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInstanceOnboardingJobStatus1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInstanceOnboardingJobStatus1Request` | `src/AmazonConnect/Requests/Onboarding/GetInstanceOnboardingJobStatus1Request.cs` |
| `GetInstanceOnboardingJobStatusResponse` | `src/AmazonConnect/Models/GetInstanceOnboardingJobStatusResponse.cs` |
| `GetInstanceOnboardingJobStatus1Error` | `src/AmazonConnect/Errors/GetInstanceOnboardingJobStatus1Error.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### StartInstanceOnboardingJob

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartInstanceOnboardingJob(StartInstanceOnboardingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Returns**: `StartInstanceOnboardingJobResponse`
- **Result**: `Task<ApiResult<StartInstanceOnboardingJobResponse, StartInstanceOnboardingJobError>> StartInstanceOnboardingJobAsResult(StartInstanceOnboardingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartInstanceOnboardingJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartInstanceOnboardingJobRequest` | `src/AmazonConnect/Requests/Onboarding/StartInstanceOnboardingJobRequest.cs` |
| `ConnectInstanceOnboardingRequest` | `src/AmazonConnect/Models/ConnectInstanceOnboardingRequest.cs` |
| `StartInstanceOnboardingJobResponse` | `src/AmazonConnect/Models/StartInstanceOnboardingJobResponse.cs` |
| `StartInstanceOnboardingJobError` | `src/AmazonConnect/Errors/StartInstanceOnboardingJobError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### StartInstanceOnboardingJob1

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartInstanceOnboardingJob1(StartInstanceOnboardingJob1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Returns**: `StartInstanceOnboardingJobResponse`
- **Result**: `Task<ApiResult<StartInstanceOnboardingJobResponse, StartInstanceOnboardingJob1Error>> StartInstanceOnboardingJob1AsResult(StartInstanceOnboardingJob1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartInstanceOnboardingJob1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartInstanceOnboardingJob1Request` | `src/AmazonConnect/Requests/Onboarding/StartInstanceOnboardingJob1Request.cs` |
| `V2ConnectInstanceOnboardingRequest` | `src/AmazonConnect/Models/V2ConnectInstanceOnboardingRequest.cs` |
| `StartInstanceOnboardingJobResponse` | `src/AmazonConnect/Models/StartInstanceOnboardingJobResponse.cs` |
| `StartInstanceOnboardingJob1Error` | `src/AmazonConnect/Errors/StartInstanceOnboardingJob1Error.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

