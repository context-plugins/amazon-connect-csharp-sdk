<!-- Generated file — do not edit; regenerated with the SDK. -->

# Profiles — operations

Accessor: `client.Profiles` · Source: `src/AmazonConnect/Api/Profiles.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddProfileKey

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AddProfileKey(AddProfileKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `AddProfileKeyResponse`
- **Result**: `Task<ApiResult<AddProfileKeyResponse, AddProfileKeyError>> AddProfileKeyAsResult(AddProfileKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddProfileKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddProfileKeyRequest` | `src/AmazonConnect/Requests/Profiles/AddProfileKeyRequest.cs` |
| `DomainsProfilesKeysRequest` | `src/AmazonConnect/Models/DomainsProfilesKeysRequest.cs` |
| `AddProfileKeyResponse` | `src/AmazonConnect/Models/AddProfileKeyResponse.cs` |
| `AddProfileKeyError` | `src/AmazonConnect/Errors/AddProfileKeyError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### BatchPutProfileObject

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchPutProfileObject(BatchPutProfileObjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `BatchPutProfileObjectResponse`
- **Result**: `Task<ApiResult<BatchPutProfileObjectResponse, BatchPutProfileObjectError>> BatchPutProfileObjectAsResult(BatchPutProfileObjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchPutProfileObjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchPutProfileObjectRequest` | `src/AmazonConnect/Requests/Profiles/BatchPutProfileObjectRequest.cs` |
| `DomainsProfilesObjectsBatchPutProfileObjectRequest` | `src/AmazonConnect/Models/DomainsProfilesObjectsBatchPutProfileObjectRequest.cs` |
| `BatchPutProfileObjectResponse` | `src/AmazonConnect/Models/BatchPutProfileObjectResponse.cs` |
| `BatchPutProfileObjectError` | `src/AmazonConnect/Errors/BatchPutProfileObjectError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### CreateProfile

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateProfile(CreateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `CreateProfileResponse`
- **Result**: `Task<ApiResult<CreateProfileResponse, CreateProfileError>> CreateProfileAsResult(CreateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProfileRequest` | `src/AmazonConnect/Requests/Profiles/CreateProfileRequest.cs` |
| `DomainsProfilesRequest` | `src/AmazonConnect/Models/DomainsProfilesRequest.cs` |
| `CreateProfileResponse` | `src/AmazonConnect/Models/CreateProfileResponse.cs` |
| `CreateProfileError` | `src/AmazonConnect/Errors/CreateProfileError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DeleteProfile

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProfile(DeleteProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DeleteProfileResponse`
- **Result**: `Task<ApiResult<DeleteProfileResponse, DeleteProfileError>> DeleteProfileAsResult(DeleteProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProfileRequest` | `src/AmazonConnect/Requests/Profiles/DeleteProfileRequest.cs` |
| `CreateProfileResponse` | `src/AmazonConnect/Models/CreateProfileResponse.cs` |
| `DeleteProfileResponse` | `src/AmazonConnect/Models/DeleteProfileResponse.cs` |
| `DeleteProfileError` | `src/AmazonConnect/Errors/DeleteProfileError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DeleteProfileKey

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProfileKey(DeleteProfileKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DeleteProfileKeyResponse`
- **Result**: `Task<ApiResult<DeleteProfileKeyResponse, DeleteProfileKeyError>> DeleteProfileKeyAsResult(DeleteProfileKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteProfileKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProfileKeyRequest` | `src/AmazonConnect/Requests/Profiles/DeleteProfileKeyRequest.cs` |
| `DomainsProfilesKeysDeleteRequest` | `src/AmazonConnect/Models/DomainsProfilesKeysDeleteRequest.cs` |
| `DeleteProfileKeyResponse` | `src/AmazonConnect/Models/DeleteProfileKeyResponse.cs` |
| `DeleteProfileKeyError` | `src/AmazonConnect/Errors/DeleteProfileKeyError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DeleteProfileObject

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProfileObject(DeleteProfileObjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DeleteProfileObjectResponse`
- **Result**: `Task<ApiResult<DeleteProfileObjectResponse, DeleteProfileObjectError>> DeleteProfileObjectAsResult(DeleteProfileObjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteProfileObjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProfileObjectRequest` | `src/AmazonConnect/Requests/Profiles/DeleteProfileObjectRequest.cs` |
| `DomainsProfilesObjectsDeleteRequest` | `src/AmazonConnect/Models/DomainsProfilesObjectsDeleteRequest.cs` |
| `DeleteProfileObjectResponse` | `src/AmazonConnect/Models/DeleteProfileObjectResponse.cs` |
| `DeleteProfileObjectError` | `src/AmazonConnect/Errors/DeleteProfileObjectError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListProfileHistoryRecords

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListProfileHistoryRecords(ListProfileHistoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ListProfileHistoryRecordsResponse`
- **Result**: `Task<ApiResult<ListProfileHistoryRecordsResponse, ListProfileHistoryRecordsError>> ListProfileHistoryRecordsAsResult(ListProfileHistoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProfileHistoryRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProfileHistoryRecordsRequest` | `src/AmazonConnect/Requests/Profiles/ListProfileHistoryRecordsRequest.cs` |
| `DomainsProfilesHistoryRecordsRequest` | `src/AmazonConnect/Models/DomainsProfilesHistoryRecordsRequest.cs` |
| `ListProfileHistoryRecordsResponse` | `src/AmazonConnect/Models/ListProfileHistoryRecordsResponse.cs` |
| `ListProfileHistoryRecordsError` | `src/AmazonConnect/Errors/ListProfileHistoryRecordsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListProfileObjects

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListProfileObjects(ListProfileObjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ListProfileObjectsResponse`
- **Result**: `Task<ApiResult<ListProfileObjectsResponse, ListProfileObjectsError>> ListProfileObjectsAsResult(ListProfileObjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProfileObjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProfileObjectsRequest` | `src/AmazonConnect/Requests/Profiles/ListProfileObjectsRequest.cs` |
| `DomainsProfilesObjectsRequest` | `src/AmazonConnect/Models/DomainsProfilesObjectsRequest.cs` |
| `ListProfileObjectsResponse` | `src/AmazonConnect/Models/ListProfileObjectsResponse.cs` |
| `ListProfileObjectsError` | `src/AmazonConnect/Errors/ListProfileObjectsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListRuleBasedMatches

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRuleBasedMatches(ListRuleBasedMatchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ListRuleBasedMatchesResponse`
- **Result**: `Task<ApiResult<ListRuleBasedMatchesResponse, ListRuleBasedMatchesError>> ListRuleBasedMatchesAsResult(ListRuleBasedMatchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRuleBasedMatchesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRuleBasedMatchesRequest` | `src/AmazonConnect/Requests/Profiles/ListRuleBasedMatchesRequest.cs` |
| `ListRuleBasedMatchesResponse` | `src/AmazonConnect/Models/ListRuleBasedMatchesResponse.cs` |
| `ListRuleBasedMatchesError` | `src/AmazonConnect/Errors/ListRuleBasedMatchesError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### MergeProfiles

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `MergeProfiles(MergeProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `MergeProfilesResponse`
- **Result**: `Task<ApiResult<MergeProfilesResponse, MergeProfilesError>> MergeProfilesAsResult(MergeProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MergeProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MergeProfilesRequest` | `src/AmazonConnect/Requests/Profiles/MergeProfilesRequest.cs` |
| `DomainsProfilesObjectsMergeRequest` | `src/AmazonConnect/Models/DomainsProfilesObjectsMergeRequest.cs` |
| `MergeProfilesResponse` | `src/AmazonConnect/Models/MergeProfilesResponse.cs` |
| `MergeProfilesError` | `src/AmazonConnect/Errors/MergeProfilesError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### PutProfileObject

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `PutProfileObject(PutProfileObjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `PutProfileObjectResponse`
- **Result**: `Task<ApiResult<PutProfileObjectResponse, PutProfileObjectError>> PutProfileObjectAsResult(PutProfileObjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutProfileObjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutProfileObjectRequest` | `src/AmazonConnect/Requests/Profiles/PutProfileObjectRequest.cs` |
| `DomainsProfilesObjectsRequestPutProfileObject` | `src/AmazonConnect/Models/DomainsProfilesObjectsRequestPutProfileObject.cs` |
| `PutProfileObjectResponse` | `src/AmazonConnect/Models/PutProfileObjectResponse.cs` |
| `PutProfileObjectError` | `src/AmazonConnect/Errors/PutProfileObjectError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### SearchProfiles

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SearchProfiles(SearchProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `SearchProfilesResponse`
- **Result**: `Task<ApiResult<SearchProfilesResponse, SearchProfilesError>> SearchProfilesAsResult(SearchProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchProfilesRequest` | `src/AmazonConnect/Requests/Profiles/SearchProfilesRequest.cs` |
| `DomainsProfilesSearchRequest` | `src/AmazonConnect/Models/DomainsProfilesSearchRequest.cs` |
| `SearchProfilesResponse` | `src/AmazonConnect/Models/SearchProfilesResponse.cs` |
| `SearchProfilesError` | `src/AmazonConnect/Errors/SearchProfilesError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### UpdateProfile

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateProfile(UpdateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `UpdateProfileResponse`
- **Result**: `Task<ApiResult<UpdateProfileResponse, UpdateProfileError>> UpdateProfileAsResult(UpdateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProfileRequest` | `src/AmazonConnect/Requests/Profiles/UpdateProfileRequest.cs` |
| `DomainsProfilesRequestUpdateProfile` | `src/AmazonConnect/Models/DomainsProfilesRequestUpdateProfile.cs` |
| `UpdateProfileResponse` | `src/AmazonConnect/Models/UpdateProfileResponse.cs` |
| `UpdateProfileError` | `src/AmazonConnect/Errors/UpdateProfileError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

