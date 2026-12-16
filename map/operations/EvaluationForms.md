<!-- Generated file — do not edit; regenerated with the SDK. -->

# EvaluationForms — operations

Accessor: `client.EvaluationForms` · Source: `src/AmazonConnect/Api/EvaluationForms.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEvaluationForm

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEvaluationForm(CreateEvaluationFormRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateEvaluationFormResponse`
- **Result**: `Task<ApiResult<CreateEvaluationFormResponse, CreateEvaluationFormError>> CreateEvaluationFormAsResult(CreateEvaluationFormRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateEvaluationFormError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEvaluationFormRequest` | `src/AmazonConnect/Requests/EvaluationForms/CreateEvaluationFormRequest.cs` |
| `EvaluationFormsRequest` | `src/AmazonConnect/Models/EvaluationFormsRequest.cs` |
| `CreateEvaluationFormResponse` | `src/AmazonConnect/Models/CreateEvaluationFormResponse.cs` |
| `CreateEvaluationFormError` | `src/AmazonConnect/Errors/CreateEvaluationFormError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteEvaluationForm

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEvaluationForm(DeleteEvaluationFormRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EvaluationFormId`
- **Query params (wire ← C#)**: `version` ← `Version`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteEvaluationFormError>> DeleteEvaluationFormAsResult(DeleteEvaluationFormRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteEvaluationFormError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEvaluationFormRequest` | `src/AmazonConnect/Requests/EvaluationForms/DeleteEvaluationFormRequest.cs` |
| `DeleteEvaluationFormError` | `src/AmazonConnect/Errors/DeleteEvaluationFormError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeEvaluationForm

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEvaluationForm(DescribeEvaluationFormRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EvaluationFormId`
- **Query params (wire ← C#)**: `version` ← `Version`
- **Returns**: `DescribeEvaluationFormResponse`
- **Result**: `Task<ApiResult<DescribeEvaluationFormResponse, DescribeEvaluationFormError>> DescribeEvaluationFormAsResult(DescribeEvaluationFormRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEvaluationFormError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEvaluationFormRequest` | `src/AmazonConnect/Requests/EvaluationForms/DescribeEvaluationFormRequest.cs` |
| `DescribeEvaluationFormResponse` | `src/AmazonConnect/Models/DescribeEvaluationFormResponse.cs` |
| `DescribeEvaluationFormError` | `src/AmazonConnect/Errors/DescribeEvaluationFormError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListEvaluationForms

- **Auth**: `options.Sigv4`
- **Signature**: `ListEvaluationForms(ListEvaluationFormsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListEvaluationFormsResponse`
- **Result**: `Task<ApiResult<ListEvaluationFormsResponse, ListEvaluationFormsError>> ListEvaluationFormsAsResult(ListEvaluationFormsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEvaluationFormsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEvaluationFormsRequest` | `src/AmazonConnect/Requests/EvaluationForms/ListEvaluationFormsRequest.cs` |
| `ListEvaluationFormsResponse` | `src/AmazonConnect/Models/ListEvaluationFormsResponse.cs` |
| `ListEvaluationFormsError` | `src/AmazonConnect/Errors/ListEvaluationFormsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateEvaluationForm

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEvaluationForm(UpdateEvaluationFormRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EvaluationFormId`
- **Returns**: `UpdateEvaluationFormResponse`
- **Result**: `Task<ApiResult<UpdateEvaluationFormResponse, UpdateEvaluationFormError>> UpdateEvaluationFormAsResult(UpdateEvaluationFormRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateEvaluationFormError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEvaluationFormRequest` | `src/AmazonConnect/Requests/EvaluationForms/UpdateEvaluationFormRequest.cs` |
| `EvaluationFormsRequestUpdateEvaluationForm` | `src/AmazonConnect/Models/EvaluationFormsRequestUpdateEvaluationForm.cs` |
| `UpdateEvaluationFormResponse` | `src/AmazonConnect/Models/UpdateEvaluationFormResponse.cs` |
| `UpdateEvaluationFormError` | `src/AmazonConnect/Errors/UpdateEvaluationFormError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

