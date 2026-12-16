<!-- Generated file — do not edit; regenerated with the SDK. -->

# ContactFlows — operations

Accessor: `client.ContactFlows` · Source: `src/AmazonConnect/Api/ContactFlows.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociatePhoneNumberContactFlow

- **Auth**: `options.Sigv4`
- **Signature**: `AssociatePhoneNumberContactFlow(AssociatePhoneNumberContactFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumberId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AssociatePhoneNumberContactFlowError>> AssociatePhoneNumberContactFlowAsResult(AssociatePhoneNumberContactFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociatePhoneNumberContactFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociatePhoneNumberContactFlowRequest` | `src/AmazonConnect/Requests/ContactFlows/AssociatePhoneNumberContactFlowRequest.cs` |
| `PhoneNumberContactFlowRequest` | `src/AmazonConnect/Models/PhoneNumberContactFlowRequest.cs` |
| `AssociatePhoneNumberContactFlowError` | `src/AmazonConnect/Errors/AssociatePhoneNumberContactFlowError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### CreateContactFlow

- **Auth**: `options.Sigv4`
- **Signature**: `CreateContactFlow(CreateContactFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateContactFlowResponse`
- **Result**: `Task<ApiResult<CreateContactFlowResponse, CreateContactFlowError>> CreateContactFlowAsResult(CreateContactFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateContactFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidContactFlowException([NotNullWhen(true)] out InvalidContactFlowException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContactFlowRequest` | `src/AmazonConnect/Requests/ContactFlows/CreateContactFlowRequest.cs` |
| `ContactFlowsRequest` | `src/AmazonConnect/Models/ContactFlowsRequest.cs` |
| `CreateContactFlowResponse` | `src/AmazonConnect/Models/CreateContactFlowResponse.cs` |
| `CreateContactFlowError` | `src/AmazonConnect/Errors/CreateContactFlowError.cs` |
| `InvalidContactFlowException` | `src/AmazonConnect/Models/InvalidContactFlowException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteContactFlow

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteContactFlow(DeleteContactFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteContactFlowError>> DeleteContactFlowAsResult(DeleteContactFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteContactFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactFlowRequest` | `src/AmazonConnect/Requests/ContactFlows/DeleteContactFlowRequest.cs` |
| `DeleteContactFlowError` | `src/AmazonConnect/Errors/DeleteContactFlowError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeContactFlow

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContactFlow(DescribeContactFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowId`
- **Returns**: `DescribeContactFlowResponse`
- **Result**: `Task<ApiResult<DescribeContactFlowResponse, DescribeContactFlowError>> DescribeContactFlowAsResult(DescribeContactFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeContactFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetContactFlowNotPublishedException([NotNullWhen(true)] out ContactFlowNotPublishedException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContactFlowRequest` | `src/AmazonConnect/Requests/ContactFlows/DescribeContactFlowRequest.cs` |
| `DescribeContactFlowResponse` | `src/AmazonConnect/Models/DescribeContactFlowResponse.cs` |
| `DescribeContactFlowError` | `src/AmazonConnect/Errors/DescribeContactFlowError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ContactFlowNotPublishedException` | `src/AmazonConnect/Models/ContactFlowNotPublishedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociatePhoneNumberContactFlow

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociatePhoneNumberContactFlow(DisassociatePhoneNumberContactFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumberId`, `InstanceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociatePhoneNumberContactFlowError>> DisassociatePhoneNumberContactFlowAsResult(DisassociatePhoneNumberContactFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociatePhoneNumberContactFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociatePhoneNumberContactFlowRequest` | `src/AmazonConnect/Requests/ContactFlows/DisassociatePhoneNumberContactFlowRequest.cs` |
| `DisassociatePhoneNumberContactFlowError` | `src/AmazonConnect/Errors/DisassociatePhoneNumberContactFlowError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListContactFlows

- **Auth**: `options.Sigv4`
- **Signature**: `ListContactFlows(ListContactFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `contactFlowTypes` ← `ContactFlowTypes`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListContactFlowsResponse`
- **Result**: `Task<ApiResult<ListContactFlowsResponse, ListContactFlowsError>> ListContactFlowsAsResult(ListContactFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListContactFlowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactFlowsRequest` | `src/AmazonConnect/Requests/ContactFlows/ListContactFlowsRequest.cs` |
| `ContactFlowTypeListContactFlows` | `src/AmazonConnect/Models/Enums/ContactFlowTypeListContactFlows.cs` |
| `ListContactFlowsResponse` | `src/AmazonConnect/Models/ListContactFlowsResponse.cs` |
| `ListContactFlowsError` | `src/AmazonConnect/Errors/ListContactFlowsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

