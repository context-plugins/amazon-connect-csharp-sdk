<!-- Generated file — do not edit; regenerated with the SDK. -->

# UserHierarchyGroups — operations

Accessor: `client.UserHierarchyGroups` · Source: `src/AmazonConnect/Api/UserHierarchyGroups.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateUserHierarchyGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateUserHierarchyGroup(CreateUserHierarchyGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateUserHierarchyGroupResponse`
- **Result**: `Task<ApiResult<CreateUserHierarchyGroupResponse, CreateUserHierarchyGroupError>> CreateUserHierarchyGroupAsResult(CreateUserHierarchyGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateUserHierarchyGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserHierarchyGroupRequest` | `src/AmazonConnect/Requests/UserHierarchyGroups/CreateUserHierarchyGroupRequest.cs` |
| `UserHierarchyGroupsRequest` | `src/AmazonConnect/Models/UserHierarchyGroupsRequest.cs` |
| `CreateUserHierarchyGroupResponse` | `src/AmazonConnect/Models/CreateUserHierarchyGroupResponse.cs` |
| `CreateUserHierarchyGroupError` | `src/AmazonConnect/Errors/CreateUserHierarchyGroupError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteUserHierarchyGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUserHierarchyGroup(DeleteUserHierarchyGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `HierarchyGroupId`, `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteUserHierarchyGroupError>> DeleteUserHierarchyGroupAsResult(DeleteUserHierarchyGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteUserHierarchyGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserHierarchyGroupRequest` | `src/AmazonConnect/Requests/UserHierarchyGroups/DeleteUserHierarchyGroupRequest.cs` |
| `DeleteUserHierarchyGroupError` | `src/AmazonConnect/Errors/DeleteUserHierarchyGroupError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonConnect/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeUserHierarchyGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUserHierarchyGroup(DescribeUserHierarchyGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `HierarchyGroupId`, `InstanceId`
- **Returns**: `DescribeUserHierarchyGroupResponse`
- **Result**: `Task<ApiResult<DescribeUserHierarchyGroupResponse, DescribeUserHierarchyGroupError>> DescribeUserHierarchyGroupAsResult(DescribeUserHierarchyGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeUserHierarchyGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUserHierarchyGroupRequest` | `src/AmazonConnect/Requests/UserHierarchyGroups/DescribeUserHierarchyGroupRequest.cs` |
| `DescribeUserHierarchyGroupResponse` | `src/AmazonConnect/Models/DescribeUserHierarchyGroupResponse.cs` |
| `DescribeUserHierarchyGroupError` | `src/AmazonConnect/Errors/DescribeUserHierarchyGroupError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

