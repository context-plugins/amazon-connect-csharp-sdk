<!-- Generated file — do not edit; regenerated with the SDK. -->

# RoutingProfiles — operations

Accessor: `client.RoutingProfiles` · Source: `src/AmazonConnect/Api/RoutingProfiles.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRoutingProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRoutingProfile(CreateRoutingProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateRoutingProfileResponse`
- **Result**: `Task<ApiResult<CreateRoutingProfileResponse, CreateRoutingProfileError>> CreateRoutingProfileAsResult(CreateRoutingProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRoutingProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRoutingProfileRequest` | `src/AmazonConnect/Requests/RoutingProfiles/CreateRoutingProfileRequest.cs` |
| `RoutingProfilesRequest` | `src/AmazonConnect/Models/RoutingProfilesRequest.cs` |
| `CreateRoutingProfileResponse` | `src/AmazonConnect/Models/CreateRoutingProfileResponse.cs` |
| `CreateRoutingProfileError` | `src/AmazonConnect/Errors/CreateRoutingProfileError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteRoutingProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRoutingProfile(DeleteRoutingProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `RoutingProfileId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteRoutingProfileError>> DeleteRoutingProfileAsResult(DeleteRoutingProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRoutingProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRoutingProfileRequest` | `src/AmazonConnect/Requests/RoutingProfiles/DeleteRoutingProfileRequest.cs` |
| `DeleteRoutingProfileError` | `src/AmazonConnect/Errors/DeleteRoutingProfileError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonConnect/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeRoutingProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRoutingProfile(DescribeRoutingProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `RoutingProfileId`
- **Returns**: `DescribeRoutingProfileResponse`
- **Result**: `Task<ApiResult<DescribeRoutingProfileResponse, DescribeRoutingProfileError>> DescribeRoutingProfileAsResult(DescribeRoutingProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeRoutingProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRoutingProfileRequest` | `src/AmazonConnect/Requests/RoutingProfiles/DescribeRoutingProfileRequest.cs` |
| `DescribeRoutingProfileResponse` | `src/AmazonConnect/Models/DescribeRoutingProfileResponse.cs` |
| `DescribeRoutingProfileError` | `src/AmazonConnect/Errors/DescribeRoutingProfileError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListRoutingProfiles2

- **Auth**: `options.Sigv4`
- **Signature**: `ListRoutingProfiles2(ListRoutingProfiles2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListRoutingProfilesResponse`
- **Result**: `Task<ApiResult<ListRoutingProfilesResponse, ListRoutingProfiles2Error>> ListRoutingProfiles2AsResult(ListRoutingProfiles2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRoutingProfiles2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRoutingProfiles2Request` | `src/AmazonConnect/Requests/RoutingProfiles/ListRoutingProfiles2Request.cs` |
| `ListRoutingProfilesResponse` | `src/AmazonConnect/Models/ListRoutingProfilesResponse.cs` |
| `ListRoutingProfiles2Error` | `src/AmazonConnect/Errors/ListRoutingProfiles2Error.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateUserRoutingProfile

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserRoutingProfile(UpdateUserRoutingProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateUserRoutingProfileError>> UpdateUserRoutingProfileAsResult(UpdateUserRoutingProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateUserRoutingProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserRoutingProfileRequest` | `src/AmazonConnect/Requests/RoutingProfiles/UpdateUserRoutingProfileRequest.cs` |
| `UsersRoutingProfileRequest` | `src/AmazonConnect/Models/UsersRoutingProfileRequest.cs` |
| `UpdateUserRoutingProfileError` | `src/AmazonConnect/Errors/UpdateUserRoutingProfileError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

