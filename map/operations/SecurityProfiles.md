<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecurityProfiles — operations

Accessor: `client.SecurityProfiles` · Source: `src/AmazonConnect/Api/SecurityProfiles.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSecurityProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSecurityProfile(CreateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateSecurityProfileResponse`
- **Result**: `Task<ApiResult<CreateSecurityProfileResponse, CreateSecurityProfileError>> CreateSecurityProfileAsResult(CreateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSecurityProfileRequest` | `src/AmazonConnect/Requests/SecurityProfiles/CreateSecurityProfileRequest.cs` |
| `SecurityProfilesRequest` | `src/AmazonConnect/Models/SecurityProfilesRequest.cs` |
| `CreateSecurityProfileResponse` | `src/AmazonConnect/Models/CreateSecurityProfileResponse.cs` |
| `CreateSecurityProfileError` | `src/AmazonConnect/Errors/CreateSecurityProfileError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteSecurityProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSecurityProfile(DeleteSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `SecurityProfileId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteSecurityProfileError>> DeleteSecurityProfileAsResult(DeleteSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSecurityProfileRequest` | `src/AmazonConnect/Requests/SecurityProfiles/DeleteSecurityProfileRequest.cs` |
| `DeleteSecurityProfileError` | `src/AmazonConnect/Errors/DeleteSecurityProfileError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonConnect/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeSecurityProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSecurityProfile(DescribeSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileId`, `InstanceId`
- **Returns**: `DescribeSecurityProfileResponse`
- **Result**: `Task<ApiResult<DescribeSecurityProfileResponse, DescribeSecurityProfileError>> DescribeSecurityProfileAsResult(DescribeSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSecurityProfileRequest` | `src/AmazonConnect/Requests/SecurityProfiles/DescribeSecurityProfileRequest.cs` |
| `DescribeSecurityProfileResponse` | `src/AmazonConnect/Models/DescribeSecurityProfileResponse.cs` |
| `DescribeSecurityProfileError` | `src/AmazonConnect/Errors/DescribeSecurityProfileError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListSecurityProfiles2

- **Auth**: `options.Sigv4`
- **Signature**: `ListSecurityProfiles2(ListSecurityProfiles2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListSecurityProfilesResponse`
- **Result**: `Task<ApiResult<ListSecurityProfilesResponse, ListSecurityProfiles2Error>> ListSecurityProfiles2AsResult(ListSecurityProfiles2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSecurityProfiles2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityProfiles2Request` | `src/AmazonConnect/Requests/SecurityProfiles/ListSecurityProfiles2Request.cs` |
| `ListSecurityProfilesResponse` | `src/AmazonConnect/Models/ListSecurityProfilesResponse.cs` |
| `ListSecurityProfiles2Error` | `src/AmazonConnect/Errors/ListSecurityProfiles2Error.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateSecurityProfile

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSecurityProfile(UpdateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileId`, `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateSecurityProfileError>> UpdateSecurityProfileAsResult(UpdateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSecurityProfileRequest` | `src/AmazonConnect/Requests/SecurityProfiles/UpdateSecurityProfileRequest.cs` |
| `SecurityProfilesRequestUpdateSecurityProfile` | `src/AmazonConnect/Models/SecurityProfilesRequestUpdateSecurityProfile.cs` |
| `UpdateSecurityProfileError` | `src/AmazonConnect/Errors/UpdateSecurityProfileError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateUserSecurityProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserSecurityProfiles(UpdateUserSecurityProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateUserSecurityProfilesError>> UpdateUserSecurityProfilesAsResult(UpdateUserSecurityProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateUserSecurityProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserSecurityProfilesRequest` | `src/AmazonConnect/Requests/SecurityProfiles/UpdateUserSecurityProfilesRequest.cs` |
| `UsersSecurityProfilesRequest` | `src/AmazonConnect/Models/UsersSecurityProfilesRequest.cs` |
| `UpdateUserSecurityProfilesError` | `src/AmazonConnect/Errors/UpdateUserSecurityProfilesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

