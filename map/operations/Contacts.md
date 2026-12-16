<!-- Generated file — do not edit; regenerated with the SDK. -->

# Contacts — operations

Accessor: `client.Contacts` · Source: `src/AmazonConnect/Api/Contacts.cs` · 43 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchPutContact

- **Auth**: `options.Sigv4`
- **Signature**: `BatchPutContact(BatchPutContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `BatchPutContactResponse`
- **Result**: `Task<ApiResult<BatchPutContactResponse, BatchPutContactError>> BatchPutContactAsResult(BatchPutContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchPutContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchPutContactRequest` | `src/AmazonConnect/Requests/Contacts/BatchPutContactRequest.cs` |
| `ContactBatchRequest` | `src/AmazonConnect/Models/ContactBatchRequest.cs` |
| `BatchPutContactResponse` | `src/AmazonConnect/Models/BatchPutContactResponse.cs` |
| `BatchPutContactError` | `src/AmazonConnect/Errors/BatchPutContactError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### CreateContact

- **Auth**: `options.Sigv4`
- **Signature**: `CreateContact(CreateContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateContactResponse`
- **Result**: `Task<ApiResult<CreateContactResponse, CreateContactError>> CreateContactAsResult(CreateContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContactRequest` | `src/AmazonConnect/Requests/Contacts/CreateContactRequest.cs` |
| `ContactCreateContactRequest` | `src/AmazonConnect/Models/ContactCreateContactRequest.cs` |
| `CreateContactResponse` | `src/AmazonConnect/Models/CreateContactResponse.cs` |
| `CreateContactError` | `src/AmazonConnect/Errors/CreateContactError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### CreateParticipant

- **Auth**: `options.Sigv4`
- **Signature**: `CreateParticipant(CreateParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateParticipantResponse`
- **Result**: `Task<ApiResult<CreateParticipantResponse, CreateParticipantError>> CreateParticipantAsResult(CreateParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateParticipantError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateParticipantRequest` | `src/AmazonConnect/Requests/Contacts/CreateParticipantRequest.cs` |
| `ContactCreateParticipantRequest` | `src/AmazonConnect/Models/ContactCreateParticipantRequest.cs` |
| `CreateParticipantResponse` | `src/AmazonConnect/Models/CreateParticipantResponse.cs` |
| `CreateParticipantError` | `src/AmazonConnect/Errors/CreateParticipantError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### CreatePersistentContactAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePersistentContactAssociation(CreatePersistentContactAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `InitialContactId`
- **Returns**: `CreatePersistentContactAssociationResponse`
- **Result**: `Task<ApiResult<CreatePersistentContactAssociationResponse, CreatePersistentContactAssociationError>> CreatePersistentContactAssociationAsResult(CreatePersistentContactAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePersistentContactAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePersistentContactAssociationRequest` | `src/AmazonConnect/Requests/Contacts/CreatePersistentContactAssociationRequest.cs` |
| `ContactPersistentContactAssociationRequest` | `src/AmazonConnect/Models/ContactPersistentContactAssociationRequest.cs` |
| `CreatePersistentContactAssociationResponse` | `src/AmazonConnect/Models/CreatePersistentContactAssociationResponse.cs` |
| `CreatePersistentContactAssociationError` | `src/AmazonConnect/Errors/CreatePersistentContactAssociationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteContactData

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteContactData(DeleteContactDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteContactDataError>> DeleteContactDataAsResult(DeleteContactDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteContactDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetContactNotTerminatedException([NotNullWhen(true)] out ContactNotTerminatedException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactDataRequest` | `src/AmazonConnect/Requests/Contacts/DeleteContactDataRequest.cs` |
| `ContactDeleteRequest` | `src/AmazonConnect/Models/ContactDeleteRequest.cs` |
| `DeleteContactDataError` | `src/AmazonConnect/Errors/DeleteContactDataError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ContactNotTerminatedException` | `src/AmazonConnect/Models/ContactNotTerminatedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeContact

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContact(DescribeContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactId`
- **Returns**: `DescribeContactResponse`
- **Result**: `Task<ApiResult<DescribeContactResponse, DescribeContactError>> DescribeContactAsResult(DescribeContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContactRequest` | `src/AmazonConnect/Requests/Contacts/DescribeContactRequest.cs` |
| `DescribeContactResponse` | `src/AmazonConnect/Models/DescribeContactResponse.cs` |
| `DescribeContactError` | `src/AmazonConnect/Errors/DescribeContactError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DismissUserContact

- **Auth**: `options.Sigv4`
- **Signature**: `DismissUserContact(DismissUserContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `InstanceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DismissUserContactError>> DismissUserContactAsResult(DismissUserContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DismissUserContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DismissUserContactRequest` | `src/AmazonConnect/Requests/Contacts/DismissUserContactRequest.cs` |
| `UsersContactRequest` | `src/AmazonConnect/Models/UsersContactRequest.cs` |
| `DismissUserContactError` | `src/AmazonConnect/Errors/DismissUserContactError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetContactAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `GetContactAttributes(GetContactAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `InitialContactId`
- **Returns**: `GetContactAttributesResponse`
- **Result**: `Task<ApiResult<GetContactAttributesResponse, GetContactAttributesError>> GetContactAttributesAsResult(GetContactAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetContactAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactAttributesRequest` | `src/AmazonConnect/Requests/Contacts/GetContactAttributesRequest.cs` |
| `GetContactAttributesResponse` | `src/AmazonConnect/Models/GetContactAttributesResponse.cs` |
| `GetContactAttributesError` | `src/AmazonConnect/Errors/GetContactAttributesError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListAssociatedContacts

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssociatedContacts(ListAssociatedContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactId`
- **Query params (wire ← C#)**: `contactId` ← `ContactId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAssociatedContactsResponse`
- **Result**: `Task<ApiResult<ListAssociatedContactsResponse, ListAssociatedContactsError>> ListAssociatedContactsAsResult(ListAssociatedContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssociatedContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssociatedContactsRequest` | `src/AmazonConnect/Requests/Contacts/ListAssociatedContactsRequest.cs` |
| `ListAssociatedContactsResponse` | `src/AmazonConnect/Models/ListAssociatedContactsResponse.cs` |
| `ListAssociatedContactsError` | `src/AmazonConnect/Errors/ListAssociatedContactsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListContactReferences

- **Auth**: `options.Sigv4`
- **Signature**: `ListContactReferences(ListContactReferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactId`, `ReferenceTypes`
- **Query params (wire ← C#)**: `referenceTypes` ← `ReferenceTypes`, `nextToken` ← `NextToken`
- **Returns**: `ListContactReferencesResponse`
- **Result**: `Task<ApiResult<ListContactReferencesResponse, ListContactReferencesError>> ListContactReferencesAsResult(ListContactReferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListContactReferencesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactReferencesRequest` | `src/AmazonConnect/Requests/Contacts/ListContactReferencesRequest.cs` |
| `ReferenceType` | `src/AmazonConnect/Models/Enums/ReferenceType.cs` |
| `ListContactReferencesResponse` | `src/AmazonConnect/Models/ListContactReferencesResponse.cs` |
| `ListContactReferencesError` | `src/AmazonConnect/Errors/ListContactReferencesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListRealtimeContactAnalysisSegmentsV2

- **Auth**: `options.Sigv4`
- **Signature**: `ListRealtimeContactAnalysisSegmentsV2(ListRealtimeContactAnalysisSegmentsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactId`
- **Returns**: `ListRealtimeContactAnalysisSegmentsV2Response`
- **Result**: `Task<ApiResult<ListRealtimeContactAnalysisSegmentsV2Response, ListRealtimeContactAnalysisSegmentsV2Error>> ListRealtimeContactAnalysisSegmentsV2AsResult(ListRealtimeContactAnalysisSegmentsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRealtimeContactAnalysisSegmentsV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetOutputTypeNotFoundException([NotNullWhen(true)] out OutputTypeNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRealtimeContactAnalysisSegmentsV2Request` | `src/AmazonConnect/Requests/Contacts/ListRealtimeContactAnalysisSegmentsV2Request.cs` |
| `ContactListRealTimeAnalysisSegmentsV2Request` | `src/AmazonConnect/Models/ContactListRealTimeAnalysisSegmentsV2Request.cs` |
| `ListRealtimeContactAnalysisSegmentsV2Response` | `src/AmazonConnect/Models/ListRealtimeContactAnalysisSegmentsV2Response.cs` |
| `ListRealtimeContactAnalysisSegmentsV2Error` | `src/AmazonConnect/Errors/ListRealtimeContactAnalysisSegmentsV2Error.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `OutputTypeNotFoundException` | `src/AmazonConnect/Models/OutputTypeNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### MonitorContact

- **Auth**: `options.Sigv4`
- **Signature**: `MonitorContact(MonitorContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `MonitorContactResponse`
- **Result**: `Task<ApiResult<MonitorContactResponse, MonitorContactError>> MonitorContactAsResult(MonitorContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MonitorContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorContactRequest` | `src/AmazonConnect/Requests/Contacts/MonitorContactRequest.cs` |
| `ContactMonitorRequest` | `src/AmazonConnect/Models/ContactMonitorRequest.cs` |
| `MonitorContactResponse` | `src/AmazonConnect/Models/MonitorContactResponse.cs` |
| `MonitorContactError` | `src/AmazonConnect/Errors/MonitorContactError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### PauseContact

- **Auth**: `options.Sigv4`
- **Signature**: `PauseContact(PauseContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PauseContactError>> PauseContactAsResult(PauseContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PauseContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PauseContactRequest` | `src/AmazonConnect/Requests/Contacts/PauseContactRequest.cs` |
| `ContactPauseRequest` | `src/AmazonConnect/Models/ContactPauseRequest.cs` |
| `PauseContactError` | `src/AmazonConnect/Errors/PauseContactError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ResumeContact

- **Auth**: `options.Sigv4`
- **Signature**: `ResumeContact(ResumeContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ResumeContactError>> ResumeContactAsResult(ResumeContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResumeContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResumeContactRequest` | `src/AmazonConnect/Requests/Contacts/ResumeContactRequest.cs` |
| `ContactResumeRequest` | `src/AmazonConnect/Models/ContactResumeRequest.cs` |
| `ResumeContactError` | `src/AmazonConnect/Errors/ResumeContactError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ResumeContactRecording

- **Auth**: `options.Sigv4`
- **Signature**: `ResumeContactRecording(ResumeContactRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ResumeContactRecordingError>> ResumeContactRecordingAsResult(ResumeContactRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResumeContactRecordingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidActiveRegionException([NotNullWhen(true)] out InvalidActiveRegionException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResumeContactRecordingRequest` | `src/AmazonConnect/Requests/Contacts/ResumeContactRecordingRequest.cs` |
| `ContactResumeRecordingRequest` | `src/AmazonConnect/Models/ContactResumeRecordingRequest.cs` |
| `ResumeContactRecordingError` | `src/AmazonConnect/Errors/ResumeContactRecordingError.cs` |
| `InvalidActiveRegionException` | `src/AmazonConnect/Models/InvalidActiveRegionException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchContacts

- **Auth**: `options.Sigv4`
- **Signature**: `SearchContacts(SearchContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchContactsResponse`
- **Result**: `Task<ApiResult<SearchContactsResponse, SearchContactsError>> SearchContactsAsResult(SearchContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchContactsOperationRequest` | `src/AmazonConnect/Requests/Contacts/SearchContactsOperationRequest.cs` |
| `SearchContactsRequest` | `src/AmazonConnect/Models/SearchContactsRequest.cs` |
| `SearchContactsResponse` | `src/AmazonConnect/Models/SearchContactsResponse.cs` |
| `SearchContactsError` | `src/AmazonConnect/Errors/SearchContactsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartAssistantContact

- **Auth**: `options.Sigv4`
- **Signature**: `StartAssistantContact(StartAssistantContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartAssistantContactResponse`
- **Result**: `Task<ApiResult<StartAssistantContactResponse, StartAssistantContactError>> StartAssistantContactAsResult(StartAssistantContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartAssistantContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAssistantContactRequest` | `src/AmazonConnect/Requests/Contacts/StartAssistantContactRequest.cs` |
| `ContactAssistantRequest` | `src/AmazonConnect/Models/ContactAssistantRequest.cs` |
| `StartAssistantContactResponse` | `src/AmazonConnect/Models/StartAssistantContactResponse.cs` |
| `StartAssistantContactError` | `src/AmazonConnect/Errors/StartAssistantContactError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartChatContact

- **Auth**: `options.Sigv4`
- **Signature**: `StartChatContact(StartChatContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartChatContactResponse`
- **Result**: `Task<ApiResult<StartChatContactResponse, StartChatContactError>> StartChatContactAsResult(StartChatContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartChatContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartChatContactRequest` | `src/AmazonConnect/Requests/Contacts/StartChatContactRequest.cs` |
| `ContactChatRequest` | `src/AmazonConnect/Models/ContactChatRequest.cs` |
| `StartChatContactResponse` | `src/AmazonConnect/Models/StartChatContactResponse.cs` |
| `StartChatContactError` | `src/AmazonConnect/Errors/StartChatContactError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartContactConversationalAnalyticsJob

- **Auth**: `options.Sigv4`
- **Signature**: `StartContactConversationalAnalyticsJob(StartContactConversationalAnalyticsJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactId`
- **Returns**: `StartContactConversationalAnalyticsJobResponse`
- **Result**: `Task<ApiResult<StartContactConversationalAnalyticsJobResponse, StartContactConversationalAnalyticsJobError>> StartContactConversationalAnalyticsJobAsResult(StartContactConversationalAnalyticsJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartContactConversationalAnalyticsJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartContactConversationalAnalyticsJobRequest` | `src/AmazonConnect/Requests/Contacts/StartContactConversationalAnalyticsJobRequest.cs` |
| `ContactStartConversationalAnalyticsJobRequest` | `src/AmazonConnect/Models/ContactStartConversationalAnalyticsJobRequest.cs` |
| `StartContactConversationalAnalyticsJobResponse` | `src/AmazonConnect/Models/StartContactConversationalAnalyticsJobResponse.cs` |
| `StartContactConversationalAnalyticsJobError` | `src/AmazonConnect/Errors/StartContactConversationalAnalyticsJobError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartContactMediaProcessing

- **Auth**: `options.Sigv4`
- **Signature**: `StartContactMediaProcessing(StartContactMediaProcessingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartContactMediaProcessingError>> StartContactMediaProcessingAsResult(StartContactMediaProcessingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartContactMediaProcessingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartContactMediaProcessingRequest` | `src/AmazonConnect/Requests/Contacts/StartContactMediaProcessingRequest.cs` |
| `ContactStartContactMediaProcessingRequest` | `src/AmazonConnect/Models/ContactStartContactMediaProcessingRequest.cs` |
| `StartContactMediaProcessingError` | `src/AmazonConnect/Errors/StartContactMediaProcessingError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartContactRecording

- **Auth**: `options.Sigv4`
- **Signature**: `StartContactRecording(StartContactRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartContactRecordingError>> StartContactRecordingAsResult(StartContactRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartContactRecordingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidActiveRegionException([NotNullWhen(true)] out InvalidActiveRegionException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartContactRecordingRequest` | `src/AmazonConnect/Requests/Contacts/StartContactRecordingRequest.cs` |
| `ContactStartRecordingRequest` | `src/AmazonConnect/Models/ContactStartRecordingRequest.cs` |
| `StartContactRecordingError` | `src/AmazonConnect/Errors/StartContactRecordingError.cs` |
| `InvalidActiveRegionException` | `src/AmazonConnect/Models/InvalidActiveRegionException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartContactStreaming

- **Auth**: `options.Sigv4`
- **Signature**: `StartContactStreaming(StartContactStreamingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartContactStreamingResponse`
- **Result**: `Task<ApiResult<StartContactStreamingResponse, StartContactStreamingError>> StartContactStreamingAsResult(StartContactStreamingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartContactStreamingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartContactStreamingRequest` | `src/AmazonConnect/Requests/Contacts/StartContactStreamingRequest.cs` |
| `ContactStartStreamingRequest` | `src/AmazonConnect/Models/ContactStartStreamingRequest.cs` |
| `StartContactStreamingResponse` | `src/AmazonConnect/Models/StartContactStreamingResponse.cs` |
| `StartContactStreamingError` | `src/AmazonConnect/Errors/StartContactStreamingError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartEmailContact

- **Auth**: `options.Sigv4`
- **Signature**: `StartEmailContact(StartEmailContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartEmailContactResponse`
- **Result**: `Task<ApiResult<StartEmailContactResponse, StartEmailContactError>> StartEmailContactAsResult(StartEmailContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartEmailContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartEmailContactRequest` | `src/AmazonConnect/Requests/Contacts/StartEmailContactRequest.cs` |
| `ContactEmailRequest` | `src/AmazonConnect/Models/ContactEmailRequest.cs` |
| `StartEmailContactResponse` | `src/AmazonConnect/Models/StartEmailContactResponse.cs` |
| `StartEmailContactError` | `src/AmazonConnect/Errors/StartEmailContactError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartOutboundChatContact

- **Auth**: `options.Sigv4`
- **Signature**: `StartOutboundChatContact(StartOutboundChatContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartOutboundChatContactResponse`
- **Result**: `Task<ApiResult<StartOutboundChatContactResponse, StartOutboundChatContactError>> StartOutboundChatContactAsResult(StartOutboundChatContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartOutboundChatContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartOutboundChatContactRequest` | `src/AmazonConnect/Requests/Contacts/StartOutboundChatContactRequest.cs` |
| `ContactOutboundChatRequest` | `src/AmazonConnect/Models/ContactOutboundChatRequest.cs` |
| `StartOutboundChatContactResponse` | `src/AmazonConnect/Models/StartOutboundChatContactResponse.cs` |
| `StartOutboundChatContactError` | `src/AmazonConnect/Errors/StartOutboundChatContactError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartOutboundEmailContact

- **Auth**: `options.Sigv4`
- **Signature**: `StartOutboundEmailContact(StartOutboundEmailContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartOutboundEmailContactResponse`
- **Result**: `Task<ApiResult<StartOutboundEmailContactResponse, StartOutboundEmailContactError>> StartOutboundEmailContactAsResult(StartOutboundEmailContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartOutboundEmailContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartOutboundEmailContactRequest` | `src/AmazonConnect/Requests/Contacts/StartOutboundEmailContactRequest.cs` |
| `ContactOutboundEmailRequest` | `src/AmazonConnect/Models/ContactOutboundEmailRequest.cs` |
| `StartOutboundEmailContactResponse` | `src/AmazonConnect/Models/StartOutboundEmailContactResponse.cs` |
| `StartOutboundEmailContactError` | `src/AmazonConnect/Errors/StartOutboundEmailContactError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartOutboundVoiceContact

- **Auth**: `options.Sigv4`
- **Signature**: `StartOutboundVoiceContact(StartOutboundVoiceContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartOutboundVoiceContactResponse`
- **Result**: `Task<ApiResult<StartOutboundVoiceContactResponse, StartOutboundVoiceContactError>> StartOutboundVoiceContactAsResult(StartOutboundVoiceContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartOutboundVoiceContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetDestinationNotAllowedException([NotNullWhen(true)] out DestinationNotAllowedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartOutboundVoiceContactRequest` | `src/AmazonConnect/Requests/Contacts/StartOutboundVoiceContactRequest.cs` |
| `ContactOutboundVoiceRequest` | `src/AmazonConnect/Models/ContactOutboundVoiceRequest.cs` |
| `StartOutboundVoiceContactResponse` | `src/AmazonConnect/Models/StartOutboundVoiceContactResponse.cs` |
| `StartOutboundVoiceContactError` | `src/AmazonConnect/Errors/StartOutboundVoiceContactError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `DestinationNotAllowedException` | `src/AmazonConnect/Models/DestinationNotAllowedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartScreenSharing

- **Auth**: `options.Sigv4`
- **Signature**: `StartScreenSharing(StartScreenSharingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartScreenSharingError>> StartScreenSharingAsResult(StartScreenSharingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartScreenSharingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartScreenSharingRequest` | `src/AmazonConnect/Requests/Contacts/StartScreenSharingRequest.cs` |
| `ContactScreenSharingRequest` | `src/AmazonConnect/Models/ContactScreenSharingRequest.cs` |
| `StartScreenSharingError` | `src/AmazonConnect/Errors/StartScreenSharingError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartTaskContact

- **Auth**: `options.Sigv4`
- **Signature**: `StartTaskContact(StartTaskContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartTaskContactResponse`
- **Result**: `Task<ApiResult<StartTaskContactResponse, StartTaskContactError>> StartTaskContactAsResult(StartTaskContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartTaskContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartTaskContactRequest` | `src/AmazonConnect/Requests/Contacts/StartTaskContactRequest.cs` |
| `ContactTaskRequest` | `src/AmazonConnect/Models/ContactTaskRequest.cs` |
| `StartTaskContactResponse` | `src/AmazonConnect/Models/StartTaskContactResponse.cs` |
| `StartTaskContactError` | `src/AmazonConnect/Errors/StartTaskContactError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartWebRtcContact

- **Auth**: `options.Sigv4`
- **Signature**: `StartWebRtcContact(StartWebRtcContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartWebRtcContactResponse`
- **Result**: `Task<ApiResult<StartWebRtcContactResponse, StartWebRtcContactError>> StartWebRtcContactAsResult(StartWebRtcContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartWebRtcContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartWebRtcContactRequest` | `src/AmazonConnect/Requests/Contacts/StartWebRtcContactRequest.cs` |
| `ContactWebrtcRequest` | `src/AmazonConnect/Models/ContactWebrtcRequest.cs` |
| `StartWebRtcContactResponse` | `src/AmazonConnect/Models/StartWebRtcContactResponse.cs` |
| `StartWebRtcContactError` | `src/AmazonConnect/Errors/StartWebRtcContactError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StopContact

- **Auth**: `options.Sigv4`
- **Signature**: `StopContact(StopContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopContactError>> StopContactAsResult(StopContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidActiveRegionException([NotNullWhen(true)] out InvalidActiveRegionException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetContactNotFoundException([NotNullWhen(true)] out ContactNotFoundException? value)` [410] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopContactRequest` | `src/AmazonConnect/Requests/Contacts/StopContactRequest.cs` |
| `ContactStopRequest` | `src/AmazonConnect/Models/ContactStopRequest.cs` |
| `StopContactError` | `src/AmazonConnect/Errors/StopContactError.cs` |
| `InvalidActiveRegionException` | `src/AmazonConnect/Models/InvalidActiveRegionException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ContactNotFoundException` | `src/AmazonConnect/Models/ContactNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StopContactMediaProcessing

- **Auth**: `options.Sigv4`
- **Signature**: `StopContactMediaProcessing(StopContactMediaProcessingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopContactMediaProcessingError>> StopContactMediaProcessingAsResult(StopContactMediaProcessingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopContactMediaProcessingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopContactMediaProcessingRequest` | `src/AmazonConnect/Requests/Contacts/StopContactMediaProcessingRequest.cs` |
| `ContactStopContactMediaProcessingRequest` | `src/AmazonConnect/Models/ContactStopContactMediaProcessingRequest.cs` |
| `StopContactMediaProcessingError` | `src/AmazonConnect/Errors/StopContactMediaProcessingError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StopContactRecording

- **Auth**: `options.Sigv4`
- **Signature**: `StopContactRecording(StopContactRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopContactRecordingError>> StopContactRecordingAsResult(StopContactRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopContactRecordingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidActiveRegionException([NotNullWhen(true)] out InvalidActiveRegionException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopContactRecordingRequest` | `src/AmazonConnect/Requests/Contacts/StopContactRecordingRequest.cs` |
| `ContactStopRecordingRequest` | `src/AmazonConnect/Models/ContactStopRecordingRequest.cs` |
| `StopContactRecordingError` | `src/AmazonConnect/Errors/StopContactRecordingError.cs` |
| `InvalidActiveRegionException` | `src/AmazonConnect/Models/InvalidActiveRegionException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StopContactStreaming

- **Auth**: `options.Sigv4`
- **Signature**: `StopContactStreaming(StopContactStreamingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopContactStreamingError>> StopContactStreamingAsResult(StopContactStreamingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopContactStreamingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopContactStreamingRequest` | `src/AmazonConnect/Requests/Contacts/StopContactStreamingRequest.cs` |
| `ContactStopStreamingRequest` | `src/AmazonConnect/Models/ContactStopStreamingRequest.cs` |
| `StopContactStreamingError` | `src/AmazonConnect/Errors/StopContactStreamingError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SuspendContactRecording

- **Auth**: `options.Sigv4`
- **Signature**: `SuspendContactRecording(SuspendContactRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, SuspendContactRecordingError>> SuspendContactRecordingAsResult(SuspendContactRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SuspendContactRecordingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidActiveRegionException([NotNullWhen(true)] out InvalidActiveRegionException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SuspendContactRecordingRequest` | `src/AmazonConnect/Requests/Contacts/SuspendContactRecordingRequest.cs` |
| `ContactSuspendRecordingRequest` | `src/AmazonConnect/Models/ContactSuspendRecordingRequest.cs` |
| `SuspendContactRecordingError` | `src/AmazonConnect/Errors/SuspendContactRecordingError.cs` |
| `InvalidActiveRegionException` | `src/AmazonConnect/Models/InvalidActiveRegionException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### TagContact

- **Auth**: `options.Sigv4`
- **Signature**: `TagContact(TagContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagContactError>> TagContactAsResult(TagContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidActiveRegionException([NotNullWhen(true)] out InvalidActiveRegionException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagContactRequest` | `src/AmazonConnect/Requests/Contacts/TagContactRequest.cs` |
| `ContactTagsRequest` | `src/AmazonConnect/Models/ContactTagsRequest.cs` |
| `TagContactError` | `src/AmazonConnect/Errors/TagContactError.cs` |
| `InvalidActiveRegionException` | `src/AmazonConnect/Models/InvalidActiveRegionException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### TransferContact

- **Auth**: `options.Sigv4`
- **Signature**: `TransferContact(TransferContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TransferContactResponse`
- **Result**: `Task<ApiResult<TransferContactResponse, TransferContactError>> TransferContactAsResult(TransferContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TransferContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TransferContactRequest` | `src/AmazonConnect/Requests/Contacts/TransferContactRequest.cs` |
| `ContactTransferRequest` | `src/AmazonConnect/Models/ContactTransferRequest.cs` |
| `TransferContactResponse` | `src/AmazonConnect/Models/TransferContactResponse.cs` |
| `TransferContactError` | `src/AmazonConnect/Errors/TransferContactError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UntagContact

- **Auth**: `options.Sigv4`
- **Signature**: `UntagContact(UntagContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `InstanceId`, `TagKeys`
- **Query params (wire ← C#)**: `TagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagContactError>> UntagContactAsResult(UntagContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidActiveRegionException([NotNullWhen(true)] out InvalidActiveRegionException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagContactRequest` | `src/AmazonConnect/Requests/Contacts/UntagContactRequest.cs` |
| `UntagContactError` | `src/AmazonConnect/Errors/UntagContactError.cs` |
| `InvalidActiveRegionException` | `src/AmazonConnect/Models/InvalidActiveRegionException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateContact

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContact(UpdateContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateContactError>> UpdateContactAsResult(UpdateContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidActiveRegionException([NotNullWhen(true)] out InvalidActiveRegionException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactRequest` | `src/AmazonConnect/Requests/Contacts/UpdateContactRequest.cs` |
| `ContactsRequest` | `src/AmazonConnect/Models/ContactsRequest.cs` |
| `UpdateContactError` | `src/AmazonConnect/Errors/UpdateContactError.cs` |
| `InvalidActiveRegionException` | `src/AmazonConnect/Models/InvalidActiveRegionException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateContactAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContactAttributes(UpdateContactAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateContactAttributesError>> UpdateContactAttributesAsResult(UpdateContactAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContactAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidActiveRegionException([NotNullWhen(true)] out InvalidActiveRegionException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactAttributesRequest` | `src/AmazonConnect/Requests/Contacts/UpdateContactAttributesRequest.cs` |
| `ContactAttributesRequest` | `src/AmazonConnect/Models/ContactAttributesRequest.cs` |
| `UpdateContactAttributesError` | `src/AmazonConnect/Errors/UpdateContactAttributesError.cs` |
| `InvalidActiveRegionException` | `src/AmazonConnect/Models/InvalidActiveRegionException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateContactSchedule

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContactSchedule(UpdateContactScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateContactScheduleError>> UpdateContactScheduleAsResult(UpdateContactScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContactScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactScheduleRequest` | `src/AmazonConnect/Requests/Contacts/UpdateContactScheduleRequest.cs` |
| `ContactScheduleRequest` | `src/AmazonConnect/Models/ContactScheduleRequest.cs` |
| `UpdateContactScheduleError` | `src/AmazonConnect/Errors/UpdateContactScheduleError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateContactTaskTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContactTaskTemplate(UpdateContactTaskTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateContactTaskTemplateError>> UpdateContactTaskTemplateAsResult(UpdateContactTaskTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContactTaskTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactTaskTemplateRequest` | `src/AmazonConnect/Requests/Contacts/UpdateContactTaskTemplateRequest.cs` |
| `ContactTaskTemplateRequest` | `src/AmazonConnect/Models/ContactTaskTemplateRequest.cs` |
| `UpdateContactTaskTemplateError` | `src/AmazonConnect/Errors/UpdateContactTaskTemplateError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateParticipantAuthentication

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateParticipantAuthentication(UpdateParticipantAuthenticationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateParticipantAuthenticationError>> UpdateParticipantAuthenticationAsResult(UpdateParticipantAuthenticationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateParticipantAuthenticationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateParticipantAuthenticationRequest` | `src/AmazonConnect/Requests/Contacts/UpdateParticipantAuthenticationRequest.cs` |
| `ContactUpdateParticipantAuthenticationRequest` | `src/AmazonConnect/Models/ContactUpdateParticipantAuthenticationRequest.cs` |
| `UpdateParticipantAuthenticationError` | `src/AmazonConnect/Errors/UpdateParticipantAuthenticationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonConnect/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateParticipantRoleConfig

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateParticipantRoleConfig(UpdateParticipantRoleConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateParticipantRoleConfigError>> UpdateParticipantRoleConfigAsResult(UpdateParticipantRoleConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateParticipantRoleConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateParticipantRoleConfigRequest` | `src/AmazonConnect/Requests/Contacts/UpdateParticipantRoleConfigRequest.cs` |
| `ContactParticipantRoleConfigRequest` | `src/AmazonConnect/Models/ContactParticipantRoleConfigRequest.cs` |
| `UpdateParticipantRoleConfigError` | `src/AmazonConnect/Errors/UpdateParticipantRoleConfigError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

