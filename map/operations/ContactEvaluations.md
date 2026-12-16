<!-- Generated file — do not edit; regenerated with the SDK. -->

# ContactEvaluations — operations

Accessor: `client.ContactEvaluations` · Source: `src/AmazonConnect/Api/ContactEvaluations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteContactEvaluation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteContactEvaluation(DeleteContactEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EvaluationId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteContactEvaluationError>> DeleteContactEvaluationAsResult(DeleteContactEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteContactEvaluationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactEvaluationRequest` | `src/AmazonConnect/Requests/ContactEvaluations/DeleteContactEvaluationRequest.cs` |
| `DeleteContactEvaluationError` | `src/AmazonConnect/Errors/DeleteContactEvaluationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeContactEvaluation

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContactEvaluation(DescribeContactEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EvaluationId`
- **Returns**: `DescribeContactEvaluationResponse`
- **Result**: `Task<ApiResult<DescribeContactEvaluationResponse, DescribeContactEvaluationError>> DescribeContactEvaluationAsResult(DescribeContactEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeContactEvaluationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContactEvaluationRequest` | `src/AmazonConnect/Requests/ContactEvaluations/DescribeContactEvaluationRequest.cs` |
| `DescribeContactEvaluationResponse` | `src/AmazonConnect/Models/DescribeContactEvaluationResponse.cs` |
| `DescribeContactEvaluationError` | `src/AmazonConnect/Errors/DescribeContactEvaluationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListContactEvaluations

- **Auth**: `options.Sigv4`
- **Signature**: `ListContactEvaluations(ListContactEvaluationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactId`
- **Query params (wire ← C#)**: `contactId` ← `ContactId`, `nextToken` ← `NextToken`
- **Returns**: `ListContactEvaluationsResponse`
- **Result**: `Task<ApiResult<ListContactEvaluationsResponse, ListContactEvaluationsError>> ListContactEvaluationsAsResult(ListContactEvaluationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListContactEvaluationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactEvaluationsRequest` | `src/AmazonConnect/Requests/ContactEvaluations/ListContactEvaluationsRequest.cs` |
| `ListContactEvaluationsResponse` | `src/AmazonConnect/Models/ListContactEvaluationsResponse.cs` |
| `ListContactEvaluationsError` | `src/AmazonConnect/Errors/ListContactEvaluationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartContactEvaluation

- **Auth**: `options.Sigv4`
- **Signature**: `StartContactEvaluation(StartContactEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `StartContactEvaluationResponse`
- **Result**: `Task<ApiResult<StartContactEvaluationResponse, StartContactEvaluationError>> StartContactEvaluationAsResult(StartContactEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartContactEvaluationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartContactEvaluationRequest` | `src/AmazonConnect/Requests/ContactEvaluations/StartContactEvaluationRequest.cs` |
| `ContactEvaluationsRequestStartContactEvaluation` | `src/AmazonConnect/Models/ContactEvaluationsRequestStartContactEvaluation.cs` |
| `StartContactEvaluationResponse` | `src/AmazonConnect/Models/StartContactEvaluationResponse.cs` |
| `StartContactEvaluationError` | `src/AmazonConnect/Errors/StartContactEvaluationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateContactEvaluation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContactEvaluation(UpdateContactEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EvaluationId`
- **Returns**: `UpdateContactEvaluationResponse`
- **Result**: `Task<ApiResult<UpdateContactEvaluationResponse, UpdateContactEvaluationError>> UpdateContactEvaluationAsResult(UpdateContactEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContactEvaluationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactEvaluationRequest` | `src/AmazonConnect/Requests/ContactEvaluations/UpdateContactEvaluationRequest.cs` |
| `ContactEvaluationsRequest` | `src/AmazonConnect/Models/ContactEvaluationsRequest.cs` |
| `UpdateContactEvaluationResponse` | `src/AmazonConnect/Models/UpdateContactEvaluationResponse.cs` |
| `UpdateContactEvaluationError` | `src/AmazonConnect/Errors/UpdateContactEvaluationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

