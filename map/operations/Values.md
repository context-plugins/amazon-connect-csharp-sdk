<!-- Generated file — do not edit; regenerated with the SDK. -->

# Values — operations

Accessor: `client.Values` · Source: `src/AmazonConnect/Api/Values.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchCreateDataTableValue

- **Auth**: `options.Sigv4`
- **Signature**: `BatchCreateDataTableValue(BatchCreateDataTableValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `DataTableId`
- **Returns**: `BatchCreateDataTableValueResponse`
- **Result**: `Task<ApiResult<BatchCreateDataTableValueResponse, BatchCreateDataTableValueError>> BatchCreateDataTableValueAsResult(BatchCreateDataTableValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchCreateDataTableValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchCreateDataTableValueRequest` | `src/AmazonConnect/Requests/Values/BatchCreateDataTableValueRequest.cs` |
| `DataTablesValuesCreateRequest` | `src/AmazonConnect/Models/DataTablesValuesCreateRequest.cs` |
| `BatchCreateDataTableValueResponse` | `src/AmazonConnect/Models/BatchCreateDataTableValueResponse.cs` |
| `BatchCreateDataTableValueError` | `src/AmazonConnect/Errors/BatchCreateDataTableValueError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### BatchDeleteDataTableValue

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteDataTableValue(BatchDeleteDataTableValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `DataTableId`
- **Returns**: `BatchDeleteDataTableValueResponse`
- **Result**: `Task<ApiResult<BatchDeleteDataTableValueResponse, BatchDeleteDataTableValueError>> BatchDeleteDataTableValueAsResult(BatchDeleteDataTableValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDeleteDataTableValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteDataTableValueRequest` | `src/AmazonConnect/Requests/Values/BatchDeleteDataTableValueRequest.cs` |
| `DataTablesValuesDeleteRequest` | `src/AmazonConnect/Models/DataTablesValuesDeleteRequest.cs` |
| `BatchDeleteDataTableValueResponse` | `src/AmazonConnect/Models/BatchDeleteDataTableValueResponse.cs` |
| `BatchDeleteDataTableValueError` | `src/AmazonConnect/Errors/BatchDeleteDataTableValueError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### BatchDescribeDataTableValue

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDescribeDataTableValue(BatchDescribeDataTableValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `DataTableId`
- **Returns**: `BatchDescribeDataTableValueResponse`
- **Result**: `Task<ApiResult<BatchDescribeDataTableValueResponse, BatchDescribeDataTableValueError>> BatchDescribeDataTableValueAsResult(BatchDescribeDataTableValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDescribeDataTableValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDescribeDataTableValueRequest` | `src/AmazonConnect/Requests/Values/BatchDescribeDataTableValueRequest.cs` |
| `DataTablesValuesDescribeRequest` | `src/AmazonConnect/Models/DataTablesValuesDescribeRequest.cs` |
| `BatchDescribeDataTableValueResponse` | `src/AmazonConnect/Models/BatchDescribeDataTableValueResponse.cs` |
| `BatchDescribeDataTableValueError` | `src/AmazonConnect/Errors/BatchDescribeDataTableValueError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### BatchUpdateDataTableValue

- **Auth**: `options.Sigv4`
- **Signature**: `BatchUpdateDataTableValue(BatchUpdateDataTableValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `DataTableId`
- **Returns**: `BatchUpdateDataTableValueResponse`
- **Result**: `Task<ApiResult<BatchUpdateDataTableValueResponse, BatchUpdateDataTableValueError>> BatchUpdateDataTableValueAsResult(BatchUpdateDataTableValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchUpdateDataTableValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchUpdateDataTableValueRequest` | `src/AmazonConnect/Requests/Values/BatchUpdateDataTableValueRequest.cs` |
| `DataTablesValuesUpdateRequest` | `src/AmazonConnect/Models/DataTablesValuesUpdateRequest.cs` |
| `BatchUpdateDataTableValueResponse` | `src/AmazonConnect/Models/BatchUpdateDataTableValueResponse.cs` |
| `BatchUpdateDataTableValueError` | `src/AmazonConnect/Errors/BatchUpdateDataTableValueError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### EvaluateDataTableValues

- **Auth**: `options.Sigv4`
- **Signature**: `EvaluateDataTableValues(EvaluateDataTableValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `DataTableId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `EvaluateDataTableValuesResponse`
- **Result**: `Task<ApiResult<EvaluateDataTableValuesResponse, EvaluateDataTableValuesError>> EvaluateDataTableValuesAsResult(EvaluateDataTableValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EvaluateDataTableValuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EvaluateDataTableValuesRequest` | `src/AmazonConnect/Requests/Values/EvaluateDataTableValuesRequest.cs` |
| `DataTablesValuesEvaluateRequest` | `src/AmazonConnect/Models/DataTablesValuesEvaluateRequest.cs` |
| `EvaluateDataTableValuesResponse` | `src/AmazonConnect/Models/EvaluateDataTableValuesResponse.cs` |
| `EvaluateDataTableValuesError` | `src/AmazonConnect/Errors/EvaluateDataTableValuesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListDataTablePrimaryValues

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataTablePrimaryValues(ListDataTablePrimaryValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `DataTableId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDataTablePrimaryValuesResponse`
- **Result**: `Task<ApiResult<ListDataTablePrimaryValuesResponse, ListDataTablePrimaryValuesError>> ListDataTablePrimaryValuesAsResult(ListDataTablePrimaryValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataTablePrimaryValuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataTablePrimaryValuesRequest` | `src/AmazonConnect/Requests/Values/ListDataTablePrimaryValuesRequest.cs` |
| `DataTablesValuesListPrimaryRequest` | `src/AmazonConnect/Models/DataTablesValuesListPrimaryRequest.cs` |
| `ListDataTablePrimaryValuesResponse` | `src/AmazonConnect/Models/ListDataTablePrimaryValuesResponse.cs` |
| `ListDataTablePrimaryValuesError` | `src/AmazonConnect/Errors/ListDataTablePrimaryValuesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListDataTableValues

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataTableValues(ListDataTableValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `DataTableId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDataTableValuesResponse`
- **Result**: `Task<ApiResult<ListDataTableValuesResponse, ListDataTableValuesError>> ListDataTableValuesAsResult(ListDataTableValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataTableValuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataTableValuesRequest` | `src/AmazonConnect/Requests/Values/ListDataTableValuesRequest.cs` |
| `DataTablesValuesListRequest` | `src/AmazonConnect/Models/DataTablesValuesListRequest.cs` |
| `ListDataTableValuesResponse` | `src/AmazonConnect/Models/ListDataTableValuesResponse.cs` |
| `ListDataTableValuesError` | `src/AmazonConnect/Errors/ListDataTableValuesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListObjectTypeAttributeValues

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListObjectTypeAttributeValues(ListObjectTypeAttributeValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `ObjectTypeName`, `AttributeName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ListObjectTypeAttributeValuesResponse`
- **Result**: `Task<ApiResult<ListObjectTypeAttributeValuesResponse, ListObjectTypeAttributeValuesError>> ListObjectTypeAttributeValuesAsResult(ListObjectTypeAttributeValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListObjectTypeAttributeValuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListObjectTypeAttributeValuesRequest` | `src/AmazonConnect/Requests/Values/ListObjectTypeAttributeValuesRequest.cs` |
| `ListObjectTypeAttributeValuesResponse` | `src/AmazonConnect/Models/ListObjectTypeAttributeValuesResponse.cs` |
| `ListObjectTypeAttributeValuesError` | `src/AmazonConnect/Errors/ListObjectTypeAttributeValuesError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListProfileAttributeValues

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListProfileAttributeValues(ListProfileAttributeValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `AttributeName`
- **Returns**: `ProfileAttributeValuesResponse`
- **Result**: `Task<ApiResult<ProfileAttributeValuesResponse, ListProfileAttributeValuesError>> ListProfileAttributeValuesAsResult(ListProfileAttributeValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProfileAttributeValuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProfileAttributeValuesRequest` | `src/AmazonConnect/Requests/Values/ListProfileAttributeValuesRequest.cs` |
| `ProfileAttributeValuesResponse` | `src/AmazonConnect/Models/ProfileAttributeValuesResponse.cs` |
| `ListProfileAttributeValuesError` | `src/AmazonConnect/Errors/ListProfileAttributeValuesError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### UpdateDataTablePrimaryValues

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataTablePrimaryValues(UpdateDataTablePrimaryValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `DataTableId`
- **Returns**: `UpdateDataTablePrimaryValuesResponse`
- **Result**: `Task<ApiResult<UpdateDataTablePrimaryValuesResponse, UpdateDataTablePrimaryValuesError>> UpdateDataTablePrimaryValuesAsResult(UpdateDataTablePrimaryValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDataTablePrimaryValuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDataTablePrimaryValuesRequest` | `src/AmazonConnect/Requests/Values/UpdateDataTablePrimaryValuesRequest.cs` |
| `DataTablesValuesUpdatePrimaryRequest` | `src/AmazonConnect/Models/DataTablesValuesUpdatePrimaryRequest.cs` |
| `UpdateDataTablePrimaryValuesResponse` | `src/AmazonConnect/Models/UpdateDataTablePrimaryValuesResponse.cs` |
| `UpdateDataTablePrimaryValuesError` | `src/AmazonConnect/Errors/UpdateDataTablePrimaryValuesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

