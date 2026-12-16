<!-- Generated file — do not edit; regenerated with the SDK. -->

# AttributesApi — operations

Accessor: `client.AttributesApi` · Source: `src/AmazonConnect/Api/AttributesApi.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataTableAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataTableAttribute(CreateDataTableAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `DataTableId`
- **Returns**: `CreateDataTableAttributeResponse`
- **Result**: `Task<ApiResult<CreateDataTableAttributeResponse, CreateDataTableAttributeError>> CreateDataTableAttributeAsResult(CreateDataTableAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDataTableAttributeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataTableAttributeRequest` | `src/AmazonConnect/Requests/AttributesApi/CreateDataTableAttributeRequest.cs` |
| `DataTablesAttributesRequest` | `src/AmazonConnect/Models/DataTablesAttributesRequest.cs` |
| `CreateDataTableAttributeResponse` | `src/AmazonConnect/Models/CreateDataTableAttributeResponse.cs` |
| `CreateDataTableAttributeError` | `src/AmazonConnect/Errors/CreateDataTableAttributeError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteDataTableAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataTableAttribute(DeleteDataTableAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `DataTableId`, `AttributeName`
- **Returns**: `DeleteDataTableAttributeResponse`
- **Result**: `Task<ApiResult<DeleteDataTableAttributeResponse, DeleteDataTableAttributeError>> DeleteDataTableAttributeAsResult(DeleteDataTableAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDataTableAttributeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataTableAttributeRequest` | `src/AmazonConnect/Requests/AttributesApi/DeleteDataTableAttributeRequest.cs` |
| `DeleteDataTableAttributeResponse` | `src/AmazonConnect/Models/DeleteDataTableAttributeResponse.cs` |
| `DeleteDataTableAttributeError` | `src/AmazonConnect/Errors/DeleteDataTableAttributeError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeDataTableAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDataTableAttribute(DescribeDataTableAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `DataTableId`, `AttributeName`
- **Returns**: `DescribeDataTableAttributeResponse`
- **Result**: `Task<ApiResult<DescribeDataTableAttributeResponse, DescribeDataTableAttributeError>> DescribeDataTableAttributeAsResult(DescribeDataTableAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDataTableAttributeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDataTableAttributeRequest` | `src/AmazonConnect/Requests/AttributesApi/DescribeDataTableAttributeRequest.cs` |
| `DescribeDataTableAttributeResponse` | `src/AmazonConnect/Models/DescribeDataTableAttributeResponse.cs` |
| `DescribeDataTableAttributeError` | `src/AmazonConnect/Errors/DescribeDataTableAttributeError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeInstanceAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstanceAttribute(DescribeInstanceAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `AttributeType`
- **Returns**: `DescribeInstanceAttributeResponse`
- **Result**: `Task<ApiResult<DescribeInstanceAttributeResponse, DescribeInstanceAttributeError>> DescribeInstanceAttributeAsResult(DescribeInstanceAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeInstanceAttributeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInstanceAttributeRequest` | `src/AmazonConnect/Requests/AttributesApi/DescribeInstanceAttributeRequest.cs` |
| `AttributeTypeVariantVqqckn` | `src/AmazonConnect/Models/Enums/AttributeTypeVariantVqqckn.cs` |
| `DescribeInstanceAttributeResponse` | `src/AmazonConnect/Models/DescribeInstanceAttributeResponse.cs` |
| `DescribeInstanceAttributeError` | `src/AmazonConnect/Errors/DescribeInstanceAttributeError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListDataTableAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataTableAttributes(ListDataTableAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `DataTableId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDataTableAttributesResponse`
- **Result**: `Task<ApiResult<ListDataTableAttributesResponse, ListDataTableAttributesError>> ListDataTableAttributesAsResult(ListDataTableAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataTableAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataTableAttributesRequest` | `src/AmazonConnect/Requests/AttributesApi/ListDataTableAttributesRequest.cs` |
| `DataTablesAttributesRequestListDataTableAttributes` | `src/AmazonConnect/Models/DataTablesAttributesRequestListDataTableAttributes.cs` |
| `ListDataTableAttributesResponse` | `src/AmazonConnect/Models/ListDataTableAttributesResponse.cs` |
| `ListDataTableAttributesError` | `src/AmazonConnect/Errors/ListDataTableAttributesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListInstanceAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `ListInstanceAttributes(ListInstanceAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListInstanceAttributesResponse`
- **Result**: `Task<ApiResult<ListInstanceAttributesResponse, ListInstanceAttributesError>> ListInstanceAttributesAsResult(ListInstanceAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstanceAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstanceAttributesRequest` | `src/AmazonConnect/Requests/AttributesApi/ListInstanceAttributesRequest.cs` |
| `ListInstanceAttributesResponse` | `src/AmazonConnect/Models/ListInstanceAttributesResponse.cs` |
| `ListInstanceAttributesError` | `src/AmazonConnect/Errors/ListInstanceAttributesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListObjectTypeAttributes

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListObjectTypeAttributes(ListObjectTypeAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `ObjectTypeName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ListObjectTypeAttributesResponse`
- **Result**: `Task<ApiResult<ListObjectTypeAttributesResponse, ListObjectTypeAttributesError>> ListObjectTypeAttributesAsResult(ListObjectTypeAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListObjectTypeAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListObjectTypeAttributesRequest` | `src/AmazonConnect/Requests/AttributesApi/ListObjectTypeAttributesRequest.cs` |
| `ListObjectTypeAttributesResponse` | `src/AmazonConnect/Models/ListObjectTypeAttributesResponse.cs` |
| `ListObjectTypeAttributesError` | `src/AmazonConnect/Errors/ListObjectTypeAttributesError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### UpdateDataTableAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataTableAttribute(UpdateDataTableAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `DataTableId`, `AttributeName`
- **Returns**: `UpdateDataTableAttributeResponse`
- **Result**: `Task<ApiResult<UpdateDataTableAttributeResponse, UpdateDataTableAttributeError>> UpdateDataTableAttributeAsResult(UpdateDataTableAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDataTableAttributeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDataTableAttributeRequest` | `src/AmazonConnect/Requests/AttributesApi/UpdateDataTableAttributeRequest.cs` |
| `DataTablesAttributesAttributeNameRequest` | `src/AmazonConnect/Models/DataTablesAttributesAttributeNameRequest.cs` |
| `UpdateDataTableAttributeResponse` | `src/AmazonConnect/Models/UpdateDataTableAttributeResponse.cs` |
| `UpdateDataTableAttributeError` | `src/AmazonConnect/Errors/UpdateDataTableAttributeError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateInstanceAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateInstanceAttribute(UpdateInstanceAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `AttributeType`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateInstanceAttributeError>> UpdateInstanceAttributeAsResult(UpdateInstanceAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateInstanceAttributeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateInstanceAttributeRequest` | `src/AmazonConnect/Requests/AttributesApi/UpdateInstanceAttributeRequest.cs` |
| `AttributeTypeVariantVqqckn` | `src/AmazonConnect/Models/Enums/AttributeTypeVariantVqqckn.cs` |
| `InstanceAttributeRequest` | `src/AmazonConnect/Models/InstanceAttributeRequest.cs` |
| `UpdateInstanceAttributeError` | `src/AmazonConnect/Errors/UpdateInstanceAttributeError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

