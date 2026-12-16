<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrafficDistributionGroupApi — operations

Accessor: `client.TrafficDistributionGroupApi` · Source: `src/AmazonConnect/Api/TrafficDistributionGroupApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTrafficDistributionGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTrafficDistributionGroup(CreateTrafficDistributionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateTrafficDistributionGroupResponse`
- **Result**: `Task<ApiResult<CreateTrafficDistributionGroupResponse, CreateTrafficDistributionGroupError>> CreateTrafficDistributionGroupAsResult(CreateTrafficDistributionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTrafficDistributionGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTrafficDistributionGroupRequest` | `src/AmazonConnect/Requests/TrafficDistributionGroupApi/CreateTrafficDistributionGroupRequest.cs` |
| `TrafficDistributionGroupRequest` | `src/AmazonConnect/Models/TrafficDistributionGroupRequest.cs` |
| `CreateTrafficDistributionGroupResponse` | `src/AmazonConnect/Models/CreateTrafficDistributionGroupResponse.cs` |
| `CreateTrafficDistributionGroupError` | `src/AmazonConnect/Errors/CreateTrafficDistributionGroupError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteTrafficDistributionGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTrafficDistributionGroup(DeleteTrafficDistributionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrafficDistributionGroupId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteTrafficDistributionGroupError>> DeleteTrafficDistributionGroupAsResult(DeleteTrafficDistributionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteTrafficDistributionGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTrafficDistributionGroupRequest` | `src/AmazonConnect/Requests/TrafficDistributionGroupApi/DeleteTrafficDistributionGroupRequest.cs` |
| `DeleteTrafficDistributionGroupError` | `src/AmazonConnect/Errors/DeleteTrafficDistributionGroupError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceInUseException` | `src/AmazonConnect/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeTrafficDistributionGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTrafficDistributionGroup(DescribeTrafficDistributionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrafficDistributionGroupId`
- **Returns**: `DescribeTrafficDistributionGroupResponse`
- **Result**: `Task<ApiResult<DescribeTrafficDistributionGroupResponse, DescribeTrafficDistributionGroupError>> DescribeTrafficDistributionGroupAsResult(DescribeTrafficDistributionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTrafficDistributionGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTrafficDistributionGroupRequest` | `src/AmazonConnect/Requests/TrafficDistributionGroupApi/DescribeTrafficDistributionGroupRequest.cs` |
| `DescribeTrafficDistributionGroupResponse` | `src/AmazonConnect/Models/DescribeTrafficDistributionGroupResponse.cs` |
| `DescribeTrafficDistributionGroupError` | `src/AmazonConnect/Errors/DescribeTrafficDistributionGroupError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListTrafficDistributionGroups2

- **Auth**: `options.Sigv4`
- **Signature**: `ListTrafficDistributionGroups2(ListTrafficDistributionGroups2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `instanceId` ← `InstanceId`
- **Returns**: `ListTrafficDistributionGroupsResponse`
- **Result**: `Task<ApiResult<ListTrafficDistributionGroupsResponse, ListTrafficDistributionGroups2Error>> ListTrafficDistributionGroups2AsResult(ListTrafficDistributionGroups2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTrafficDistributionGroups2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTrafficDistributionGroups2Request` | `src/AmazonConnect/Requests/TrafficDistributionGroupApi/ListTrafficDistributionGroups2Request.cs` |
| `ListTrafficDistributionGroupsResponse` | `src/AmazonConnect/Models/ListTrafficDistributionGroupsResponse.cs` |
| `ListTrafficDistributionGroups2Error` | `src/AmazonConnect/Errors/ListTrafficDistributionGroups2Error.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

