<!-- Generated file — do not edit; regenerated with the SDK. -->

# UploadJobs — operations

Accessor: `client.UploadJobs` · Source: `src/AmazonConnect/Api/UploadJobs.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateUploadJob

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateUploadJob(CreateUploadJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `CreateUploadJobResponse`
- **Result**: `Task<ApiResult<CreateUploadJobResponse, CreateUploadJobError>> CreateUploadJobAsResult(CreateUploadJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateUploadJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUploadJobRequest` | `src/AmazonConnect/Requests/UploadJobs/CreateUploadJobRequest.cs` |
| `DomainsUploadJobsRequest` | `src/AmazonConnect/Models/DomainsUploadJobsRequest.cs` |
| `CreateUploadJobResponse` | `src/AmazonConnect/Models/CreateUploadJobResponse.cs` |
| `CreateUploadJobError` | `src/AmazonConnect/Errors/CreateUploadJobError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetUploadJob

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUploadJob(GetUploadJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `JobId`
- **Returns**: `GetUploadJobResponse`
- **Result**: `Task<ApiResult<GetUploadJobResponse, GetUploadJobError>> GetUploadJobAsResult(GetUploadJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetUploadJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUploadJobRequest` | `src/AmazonConnect/Requests/UploadJobs/GetUploadJobRequest.cs` |
| `GetUploadJobResponse` | `src/AmazonConnect/Models/GetUploadJobResponse.cs` |
| `GetUploadJobError` | `src/AmazonConnect/Errors/GetUploadJobError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListUploadJobs

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListUploadJobs(ListUploadJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `max-results` ← `MaxResults`, `next-token` ← `NextToken`
- **Returns**: `ListUploadJobsResponse`
- **Result**: `Task<ApiResult<ListUploadJobsResponse, ListUploadJobsError>> ListUploadJobsAsResult(ListUploadJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListUploadJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUploadJobsRequest` | `src/AmazonConnect/Requests/UploadJobs/ListUploadJobsRequest.cs` |
| `ListUploadJobsResponse` | `src/AmazonConnect/Models/ListUploadJobsResponse.cs` |
| `ListUploadJobsError` | `src/AmazonConnect/Errors/ListUploadJobsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### StartUploadJob

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartUploadJob(StartUploadJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `JobId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartUploadJobError>> StartUploadJobAsResult(StartUploadJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartUploadJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartUploadJobRequest` | `src/AmazonConnect/Requests/UploadJobs/StartUploadJobRequest.cs` |
| `StartUploadJobError` | `src/AmazonConnect/Errors/StartUploadJobError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

