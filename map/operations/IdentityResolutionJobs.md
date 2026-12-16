<!-- Generated file — do not edit; regenerated with the SDK. -->

# IdentityResolutionJobs — operations

Accessor: `client.IdentityResolutionJobs` · Source: `src/AmazonConnect/Api/IdentityResolutionJobs.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAutoMergingPreview

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAutoMergingPreview(GetAutoMergingPreviewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `GetAutoMergingPreviewResponse`
- **Result**: `Task<ApiResult<GetAutoMergingPreviewResponse, GetAutoMergingPreviewError>> GetAutoMergingPreviewAsResult(GetAutoMergingPreviewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAutoMergingPreviewError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAutoMergingPreviewRequest` | `src/AmazonConnect/Requests/IdentityResolutionJobs/GetAutoMergingPreviewRequest.cs` |
| `DomainsIdentityResolutionJobsAutoMergingPreviewRequest` | `src/AmazonConnect/Models/DomainsIdentityResolutionJobsAutoMergingPreviewRequest.cs` |
| `GetAutoMergingPreviewResponse` | `src/AmazonConnect/Models/GetAutoMergingPreviewResponse.cs` |
| `GetAutoMergingPreviewError` | `src/AmazonConnect/Errors/GetAutoMergingPreviewError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetIdentityResolutionJob

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetIdentityResolutionJob(GetIdentityResolutionJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `JobId`
- **Returns**: `GetIdentityResolutionJobResponse`
- **Result**: `Task<ApiResult<GetIdentityResolutionJobResponse, GetIdentityResolutionJobError>> GetIdentityResolutionJobAsResult(GetIdentityResolutionJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIdentityResolutionJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdentityResolutionJobRequest` | `src/AmazonConnect/Requests/IdentityResolutionJobs/GetIdentityResolutionJobRequest.cs` |
| `GetIdentityResolutionJobResponse` | `src/AmazonConnect/Models/GetIdentityResolutionJobResponse.cs` |
| `GetIdentityResolutionJobError` | `src/AmazonConnect/Errors/GetIdentityResolutionJobError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListIdentityResolutionJobs

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListIdentityResolutionJobs(ListIdentityResolutionJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ListIdentityResolutionJobsResponse`
- **Result**: `Task<ApiResult<ListIdentityResolutionJobsResponse, ListIdentityResolutionJobsError>> ListIdentityResolutionJobsAsResult(ListIdentityResolutionJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIdentityResolutionJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIdentityResolutionJobsRequest` | `src/AmazonConnect/Requests/IdentityResolutionJobs/ListIdentityResolutionJobsRequest.cs` |
| `ListIdentityResolutionJobsResponse` | `src/AmazonConnect/Models/ListIdentityResolutionJobsResponse.cs` |
| `ListIdentityResolutionJobsError` | `src/AmazonConnect/Errors/ListIdentityResolutionJobsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

