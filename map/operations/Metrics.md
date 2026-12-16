<!-- Generated file — do not edit; regenerated with the SDK. -->

# Metrics — operations

Accessor: `client.Metrics` · Source: `src/AmazonConnect/Api/Metrics.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMetric

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMetric(CreateMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateMetricResponse`
- **Result**: `Task<ApiResult<CreateMetricResponse, CreateMetricError>> CreateMetricAsResult(CreateMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMetricRequest` | `src/AmazonConnect/Requests/Metrics/CreateMetricRequest.cs` |
| `MetricsDefinitionsRequest` | `src/AmazonConnect/Models/MetricsDefinitionsRequest.cs` |
| `CreateMetricResponse` | `src/AmazonConnect/Models/CreateMetricResponse.cs` |
| `CreateMetricError` | `src/AmazonConnect/Errors/CreateMetricError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteMetric

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMetric(DeleteMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `MetricId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteMetricError>> DeleteMetricAsResult(DeleteMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMetricRequest` | `src/AmazonConnect/Requests/Metrics/DeleteMetricRequest.cs` |
| `DeleteMetricError` | `src/AmazonConnect/Errors/DeleteMetricError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonConnect/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeMetric

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMetric(DescribeMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `MetricId`
- **Returns**: `DescribeMetricResponse`
- **Result**: `Task<ApiResult<DescribeMetricResponse, DescribeMetricError>> DescribeMetricAsResult(DescribeMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMetricRequest` | `src/AmazonConnect/Requests/Metrics/DescribeMetricRequest.cs` |
| `DescribeMetricResponse` | `src/AmazonConnect/Models/DescribeMetricResponse.cs` |
| `DescribeMetricError` | `src/AmazonConnect/Errors/DescribeMetricError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetContactMetrics

- **Auth**: `options.Sigv4`
- **Signature**: `GetContactMetrics(GetContactMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetContactMetricsResponse`
- **Result**: `Task<ApiResult<GetContactMetricsResponse, GetContactMetricsError>> GetContactMetricsAsResult(GetContactMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetContactMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactMetricsRequest` | `src/AmazonConnect/Requests/Metrics/GetContactMetricsRequest.cs` |
| `MetricsContactRequest` | `src/AmazonConnect/Models/MetricsContactRequest.cs` |
| `GetContactMetricsResponse` | `src/AmazonConnect/Models/GetContactMetricsResponse.cs` |
| `GetContactMetricsError` | `src/AmazonConnect/Errors/GetContactMetricsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetCurrentMetricData

- **Auth**: `options.Sigv4`
- **Signature**: `GetCurrentMetricData(GetCurrentMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `GetCurrentMetricDataResponse`
- **Result**: `Task<ApiResult<GetCurrentMetricDataResponse, GetCurrentMetricDataError>> GetCurrentMetricDataAsResult(GetCurrentMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCurrentMetricDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrentMetricDataRequest` | `src/AmazonConnect/Requests/Metrics/GetCurrentMetricDataRequest.cs` |
| `MetricsCurrentRequest` | `src/AmazonConnect/Models/MetricsCurrentRequest.cs` |
| `GetCurrentMetricDataResponse` | `src/AmazonConnect/Models/GetCurrentMetricDataResponse.cs` |
| `GetCurrentMetricDataError` | `src/AmazonConnect/Errors/GetCurrentMetricDataError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetCurrentUserData

- **Auth**: `options.Sigv4`
- **Signature**: `GetCurrentUserData(GetCurrentUserDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `GetCurrentUserDataResponse`
- **Result**: `Task<ApiResult<GetCurrentUserDataResponse, GetCurrentUserDataError>> GetCurrentUserDataAsResult(GetCurrentUserDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCurrentUserDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrentUserDataRequest` | `src/AmazonConnect/Requests/Metrics/GetCurrentUserDataRequest.cs` |
| `MetricsUserdataRequest` | `src/AmazonConnect/Models/MetricsUserdataRequest.cs` |
| `GetCurrentUserDataResponse` | `src/AmazonConnect/Models/GetCurrentUserDataResponse.cs` |
| `GetCurrentUserDataError` | `src/AmazonConnect/Errors/GetCurrentUserDataError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetMetricData

- **Auth**: `options.Sigv4`
- **Signature**: `GetMetricData(GetMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `GetMetricDataResponse`
- **Result**: `Task<ApiResult<GetMetricDataResponse, GetMetricDataError>> GetMetricDataAsResult(GetMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMetricDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMetricDataRequest` | `src/AmazonConnect/Requests/Metrics/GetMetricDataRequest.cs` |
| `MetricsHistoricalRequest` | `src/AmazonConnect/Models/MetricsHistoricalRequest.cs` |
| `GetMetricDataResponse` | `src/AmazonConnect/Models/GetMetricDataResponse.cs` |
| `GetMetricDataError` | `src/AmazonConnect/Errors/GetMetricDataError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetMetricDataV2

- **Auth**: `options.Sigv4`
- **Signature**: `GetMetricDataV2(GetMetricDataV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetMetricDataV2Response`
- **Result**: `Task<ApiResult<GetMetricDataV2Response, GetMetricDataV2Error>> GetMetricDataV2AsResult(GetMetricDataV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMetricDataV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMetricDataV2Request` | `src/AmazonConnect/Requests/Metrics/GetMetricDataV2Request.cs` |
| `MetricsDataRequest` | `src/AmazonConnect/Models/MetricsDataRequest.cs` |
| `GetMetricDataV2Response` | `src/AmazonConnect/Models/GetMetricDataV2Response.cs` |
| `GetMetricDataV2Error` | `src/AmazonConnect/Errors/GetMetricDataV2Error.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListMetrics

- **Auth**: `options.Sigv4`
- **Signature**: `ListMetrics(ListMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `type` ← `Type`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListMetricsResponse`
- **Result**: `Task<ApiResult<ListMetricsResponse, ListMetricsError>> ListMetricsAsResult(ListMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMetricsRequest` | `src/AmazonConnect/Requests/Metrics/ListMetricsRequest.cs` |
| `TypeListMetrics` | `src/AmazonConnect/Models/Enums/TypeListMetrics.cs` |
| `ListMetricsResponse` | `src/AmazonConnect/Models/ListMetricsResponse.cs` |
| `ListMetricsError` | `src/AmazonConnect/Errors/ListMetricsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

