<!-- Generated file — do not edit; regenerated with the SDK. -->

# Users — operations

Accessor: `client.Users` · Source: `src/AmazonConnect/Api/Users.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateTrafficDistributionGroupUser

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateTrafficDistributionGroupUser(AssociateTrafficDistributionGroupUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrafficDistributionGroupId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateTrafficDistributionGroupUserError>> AssociateTrafficDistributionGroupUserAsResult(AssociateTrafficDistributionGroupUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateTrafficDistributionGroupUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateTrafficDistributionGroupUserRequest` | `src/AmazonConnect/Requests/Users/AssociateTrafficDistributionGroupUserRequest.cs` |
| `TrafficDistributionGroupUserRequest` | `src/AmazonConnect/Models/TrafficDistributionGroupUserRequest.cs` |
| `AssociateTrafficDistributionGroupUserError` | `src/AmazonConnect/Errors/AssociateTrafficDistributionGroupUserError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### CreateUser

- **Auth**: `options.Sigv4`
- **Signature**: `CreateUser(CreateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateUserResponse`
- **Result**: `Task<ApiResult<CreateUserResponse, CreateUserError>> CreateUserAsResult(CreateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserRequest` | `src/AmazonConnect/Requests/Users/CreateUserRequest.cs` |
| `UsersRequest` | `src/AmazonConnect/Models/UsersRequest.cs` |
| `CreateUserResponse` | `src/AmazonConnect/Models/CreateUserResponse.cs` |
| `CreateUserError` | `src/AmazonConnect/Errors/CreateUserError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteUser

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUser(DeleteUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `UserId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteUserError>> DeleteUserAsResult(DeleteUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserRequest` | `src/AmazonConnect/Requests/Users/DeleteUserRequest.cs` |
| `DeleteUserError` | `src/AmazonConnect/Errors/DeleteUserError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeUser

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUser(DescribeUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `InstanceId`
- **Returns**: `DescribeUserResponse`
- **Result**: `Task<ApiResult<DescribeUserResponse, DescribeUserError>> DescribeUserAsResult(DescribeUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUserRequest` | `src/AmazonConnect/Requests/Users/DescribeUserRequest.cs` |
| `DescribeUserResponse` | `src/AmazonConnect/Models/DescribeUserResponse.cs` |
| `DescribeUserError` | `src/AmazonConnect/Errors/DescribeUserError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateTrafficDistributionGroupUser

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateTrafficDistributionGroupUser(DisassociateTrafficDistributionGroupUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrafficDistributionGroupId`, `UserId`, `InstanceId`
- **Query params (wire ← C#)**: `UserId` ← `UserId`, `InstanceId` ← `InstanceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateTrafficDistributionGroupUserError>> DisassociateTrafficDistributionGroupUserAsResult(DisassociateTrafficDistributionGroupUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateTrafficDistributionGroupUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateTrafficDistributionGroupUserRequest` | `src/AmazonConnect/Requests/Users/DisassociateTrafficDistributionGroupUserRequest.cs` |
| `DisassociateTrafficDistributionGroupUserError` | `src/AmazonConnect/Errors/DisassociateTrafficDistributionGroupUserError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetFederationToken2

- **Auth**: `options.Sigv4`
- **Signature**: `GetFederationToken2(GetFederationToken2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `GetFederationTokenResponse`
- **Result**: `Task<ApiResult<GetFederationTokenResponse, GetFederationToken2Error>> GetFederationToken2AsResult(GetFederationToken2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFederationToken2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFederationToken2Request` | `src/AmazonConnect/Requests/Users/GetFederationToken2Request.cs` |
| `GetFederationTokenResponse` | `src/AmazonConnect/Models/GetFederationTokenResponse.cs` |
| `GetFederationToken2Error` | `src/AmazonConnect/Errors/GetFederationToken2Error.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListTrafficDistributionGroupUsers

- **Auth**: `options.Sigv4`
- **Signature**: `ListTrafficDistributionGroupUsers(ListTrafficDistributionGroupUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrafficDistributionGroupId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListTrafficDistributionGroupUsersResponse`
- **Result**: `Task<ApiResult<ListTrafficDistributionGroupUsersResponse, ListTrafficDistributionGroupUsersError>> ListTrafficDistributionGroupUsersAsResult(ListTrafficDistributionGroupUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTrafficDistributionGroupUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTrafficDistributionGroupUsersRequest` | `src/AmazonConnect/Requests/Users/ListTrafficDistributionGroupUsersRequest.cs` |
| `ListTrafficDistributionGroupUsersResponse` | `src/AmazonConnect/Models/ListTrafficDistributionGroupUsersResponse.cs` |
| `ListTrafficDistributionGroupUsersError` | `src/AmazonConnect/Errors/ListTrafficDistributionGroupUsersError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListUsers2

- **Auth**: `options.Sigv4`
- **Signature**: `ListUsers2(ListUsers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListUsersResponse`
- **Result**: `Task<ApiResult<ListUsersResponse, ListUsers2Error>> ListUsers2AsResult(ListUsers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListUsers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUsers2Request` | `src/AmazonConnect/Requests/Users/ListUsers2Request.cs` |
| `ListUsersResponse` | `src/AmazonConnect/Models/ListUsersResponse.cs` |
| `ListUsers2Error` | `src/AmazonConnect/Errors/ListUsers2Error.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### PutUserStatus

- **Auth**: `options.Sigv4`
- **Signature**: `PutUserStatus(PutUserStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `InstanceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PutUserStatusError>> PutUserStatusAsResult(PutUserStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutUserStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutUserStatusRequest` | `src/AmazonConnect/Requests/Users/PutUserStatusRequest.cs` |
| `UsersStatusRequest` | `src/AmazonConnect/Models/UsersStatusRequest.cs` |
| `PutUserStatusError` | `src/AmazonConnect/Errors/PutUserStatusError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateUserIdentityInfo

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserIdentityInfo(UpdateUserIdentityInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateUserIdentityInfoError>> UpdateUserIdentityInfoAsResult(UpdateUserIdentityInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateUserIdentityInfoError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserIdentityInfoRequest` | `src/AmazonConnect/Requests/Users/UpdateUserIdentityInfoRequest.cs` |
| `UsersIdentityInfoRequest` | `src/AmazonConnect/Models/UsersIdentityInfoRequest.cs` |
| `UpdateUserIdentityInfoError` | `src/AmazonConnect/Errors/UpdateUserIdentityInfoError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateUserRoutingProfile2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserRoutingProfile2(UpdateUserRoutingProfile2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateUserRoutingProfile2Error>> UpdateUserRoutingProfile2AsResult(UpdateUserRoutingProfile2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateUserRoutingProfile2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserRoutingProfile2Request` | `src/AmazonConnect/Requests/Users/UpdateUserRoutingProfile2Request.cs` |
| `UsersRoutingProfileRequest` | `src/AmazonConnect/Models/UsersRoutingProfileRequest.cs` |
| `UpdateUserRoutingProfile2Error` | `src/AmazonConnect/Errors/UpdateUserRoutingProfile2Error.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

