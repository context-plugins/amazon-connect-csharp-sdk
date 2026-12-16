<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonConnect/Api/Operations.cs` · 197 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActivateEvaluationForm

- **Auth**: `options.Sigv4`
- **Signature**: `ActivateEvaluationForm(ActivateEvaluationFormRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EvaluationFormId`
- **Returns**: `ActivateEvaluationFormResponse`
- **Result**: `Task<ApiResult<ActivateEvaluationFormResponse, ActivateEvaluationFormError>> ActivateEvaluationFormAsResult(ActivateEvaluationFormRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ActivateEvaluationFormError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivateEvaluationFormRequest` | `src/AmazonConnect/Requests/Operations/ActivateEvaluationFormRequest.cs` |
| `EvaluationFormsActivateRequest` | `src/AmazonConnect/Models/EvaluationFormsActivateRequest.cs` |
| `ActivateEvaluationFormResponse` | `src/AmazonConnect/Models/ActivateEvaluationFormResponse.cs` |
| `ActivateEvaluationFormError` | `src/AmazonConnect/Errors/ActivateEvaluationFormError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateApprovedOrigin

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateApprovedOrigin(AssociateApprovedOriginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AssociateApprovedOriginError>> AssociateApprovedOriginAsResult(AssociateApprovedOriginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateApprovedOriginError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateApprovedOriginRequest` | `src/AmazonConnect/Requests/Operations/AssociateApprovedOriginRequest.cs` |
| `InstanceApprovedOriginRequest` | `src/AmazonConnect/Models/InstanceApprovedOriginRequest.cs` |
| `AssociateApprovedOriginError` | `src/AmazonConnect/Errors/AssociateApprovedOriginError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateBot

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateBot(AssociateBotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AssociateBotError>> AssociateBotAsResult(AssociateBotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateBotError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateBotRequest` | `src/AmazonConnect/Requests/Operations/AssociateBotRequest.cs` |
| `InstanceBotRequest` | `src/AmazonConnect/Models/InstanceBotRequest.cs` |
| `AssociateBotError` | `src/AmazonConnect/Errors/AssociateBotError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateContactWithUser

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateContactWithUser(AssociateContactWithUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateContactWithUserError>> AssociateContactWithUserAsResult(AssociateContactWithUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateContactWithUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateContactWithUserRequest` | `src/AmazonConnect/Requests/Operations/AssociateContactWithUserRequest.cs` |
| `ContactsAssociateUserRequest` | `src/AmazonConnect/Models/ContactsAssociateUserRequest.cs` |
| `AssociateContactWithUserError` | `src/AmazonConnect/Errors/AssociateContactWithUserError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateDefaultVocabulary

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateDefaultVocabulary(AssociateDefaultVocabularyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `LanguageCode`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateDefaultVocabularyError>> AssociateDefaultVocabularyAsResult(AssociateDefaultVocabularyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateDefaultVocabularyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateDefaultVocabularyRequest` | `src/AmazonConnect/Requests/Operations/AssociateDefaultVocabularyRequest.cs` |
| `LanguageCodeAssociateDefaultVocabulary` | `src/AmazonConnect/Models/Enums/LanguageCodeAssociateDefaultVocabulary.cs` |
| `DefaultVocabularyRequest` | `src/AmazonConnect/Models/DefaultVocabularyRequest.cs` |
| `AssociateDefaultVocabularyError` | `src/AmazonConnect/Errors/AssociateDefaultVocabularyError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateEmailAddressAlias

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateEmailAddressAlias(AssociateEmailAddressAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EmailAddressId`, `InstanceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateEmailAddressAliasError>> AssociateEmailAddressAliasAsResult(AssociateEmailAddressAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateEmailAddressAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateEmailAddressAliasRequest` | `src/AmazonConnect/Requests/Operations/AssociateEmailAddressAliasRequest.cs` |
| `EmailAddressesAssociateAliasRequest` | `src/AmazonConnect/Models/EmailAddressesAssociateAliasRequest.cs` |
| `AssociateEmailAddressAliasError` | `src/AmazonConnect/Errors/AssociateEmailAddressAliasError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateHoursOfOperations

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateHoursOfOperations(AssociateHoursOfOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `HoursOfOperationId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AssociateHoursOfOperationsError>> AssociateHoursOfOperationsAsResult(AssociateHoursOfOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateHoursOfOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConditionalOperationFailedException([NotNullWhen(true)] out ConditionalOperationFailedException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateHoursOfOperationsRequest` | `src/AmazonConnect/Requests/Operations/AssociateHoursOfOperationsRequest.cs` |
| `HoursOfOperationsAssociateHoursRequest` | `src/AmazonConnect/Models/HoursOfOperationsAssociateHoursRequest.cs` |
| `AssociateHoursOfOperationsError` | `src/AmazonConnect/Errors/AssociateHoursOfOperationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConditionalOperationFailedException` | `src/AmazonConnect/Models/ConditionalOperationFailedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateLambdaFunction

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateLambdaFunction(AssociateLambdaFunctionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AssociateLambdaFunctionError>> AssociateLambdaFunctionAsResult(AssociateLambdaFunctionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateLambdaFunctionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateLambdaFunctionRequest` | `src/AmazonConnect/Requests/Operations/AssociateLambdaFunctionRequest.cs` |
| `InstanceLambdaFunctionRequest` | `src/AmazonConnect/Models/InstanceLambdaFunctionRequest.cs` |
| `AssociateLambdaFunctionError` | `src/AmazonConnect/Errors/AssociateLambdaFunctionError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateLexBot

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateLexBot(AssociateLexBotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AssociateLexBotError>> AssociateLexBotAsResult(AssociateLexBotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateLexBotError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateLexBotRequest` | `src/AmazonConnect/Requests/Operations/AssociateLexBotRequest.cs` |
| `InstanceLexBotRequest` | `src/AmazonConnect/Models/InstanceLexBotRequest.cs` |
| `AssociateLexBotError` | `src/AmazonConnect/Errors/AssociateLexBotError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateQueueEmailAddresses

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateQueueEmailAddresses(AssociateQueueEmailAddressesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QueueId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AssociateQueueEmailAddressesError>> AssociateQueueEmailAddressesAsResult(AssociateQueueEmailAddressesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateQueueEmailAddressesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateQueueEmailAddressesRequest` | `src/AmazonConnect/Requests/Operations/AssociateQueueEmailAddressesRequest.cs` |
| `QueuesAssociateEmailAddressesRequest` | `src/AmazonConnect/Models/QueuesAssociateEmailAddressesRequest.cs` |
| `AssociateQueueEmailAddressesError` | `src/AmazonConnect/Errors/AssociateQueueEmailAddressesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateQueueQuickConnects

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateQueueQuickConnects(AssociateQueueQuickConnectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QueueId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AssociateQueueQuickConnectsError>> AssociateQueueQuickConnectsAsResult(AssociateQueueQuickConnectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateQueueQuickConnectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateQueueQuickConnectsRequest` | `src/AmazonConnect/Requests/Operations/AssociateQueueQuickConnectsRequest.cs` |
| `QueuesAssociateQuickConnectsRequest` | `src/AmazonConnect/Models/QueuesAssociateQuickConnectsRequest.cs` |
| `AssociateQueueQuickConnectsError` | `src/AmazonConnect/Errors/AssociateQueueQuickConnectsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateRoutingProfileQueues

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateRoutingProfileQueues(AssociateRoutingProfileQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `RoutingProfileId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AssociateRoutingProfileQueuesError>> AssociateRoutingProfileQueuesAsResult(AssociateRoutingProfileQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateRoutingProfileQueuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateRoutingProfileQueuesRequest` | `src/AmazonConnect/Requests/Operations/AssociateRoutingProfileQueuesRequest.cs` |
| `RoutingProfilesAssociateQueuesRequest` | `src/AmazonConnect/Models/RoutingProfilesAssociateQueuesRequest.cs` |
| `AssociateRoutingProfileQueuesError` | `src/AmazonConnect/Errors/AssociateRoutingProfileQueuesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateSecurityKey

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateSecurityKey(AssociateSecurityKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `AssociateSecurityKeyResponse`
- **Result**: `Task<ApiResult<AssociateSecurityKeyResponse, AssociateSecurityKeyError>> AssociateSecurityKeyAsResult(AssociateSecurityKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateSecurityKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateSecurityKeyRequest` | `src/AmazonConnect/Requests/Operations/AssociateSecurityKeyRequest.cs` |
| `InstanceSecurityKeyRequest` | `src/AmazonConnect/Models/InstanceSecurityKeyRequest.cs` |
| `AssociateSecurityKeyResponse` | `src/AmazonConnect/Models/AssociateSecurityKeyResponse.cs` |
| `AssociateSecurityKeyError` | `src/AmazonConnect/Errors/AssociateSecurityKeyError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateSecurityProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateSecurityProfiles(AssociateSecurityProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AssociateSecurityProfilesError>> AssociateSecurityProfilesAsResult(AssociateSecurityProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateSecurityProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConditionalOperationFailedException([NotNullWhen(true)] out ConditionalOperationFailedException? value)` [409] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateSecurityProfilesOperationRequest` | `src/AmazonConnect/Requests/Operations/AssociateSecurityProfilesOperationRequest.cs` |
| `AssociateSecurityProfilesRequest` | `src/AmazonConnect/Models/AssociateSecurityProfilesRequest.cs` |
| `AssociateSecurityProfilesError` | `src/AmazonConnect/Errors/AssociateSecurityProfilesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConditionalOperationFailedException` | `src/AmazonConnect/Models/ConditionalOperationFailedException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateUserProficiencies

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateUserProficiencies(AssociateUserProficienciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `UserId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AssociateUserProficienciesError>> AssociateUserProficienciesAsResult(AssociateUserProficienciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateUserProficienciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateUserProficienciesRequest` | `src/AmazonConnect/Requests/Operations/AssociateUserProficienciesRequest.cs` |
| `UsersAssociateProficienciesRequest` | `src/AmazonConnect/Models/UsersAssociateProficienciesRequest.cs` |
| `AssociateUserProficienciesError` | `src/AmazonConnect/Errors/AssociateUserProficienciesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### AssociateWorkspace

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateWorkspace(AssociateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `WorkspaceId`
- **Returns**: `AssociateWorkspaceResponse`
- **Result**: `Task<ApiResult<AssociateWorkspaceResponse, AssociateWorkspaceError>> AssociateWorkspaceAsResult(AssociateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateWorkspaceRequest` | `src/AmazonConnect/Requests/Operations/AssociateWorkspaceRequest.cs` |
| `WorkspacesAssociateRequest` | `src/AmazonConnect/Models/WorkspacesAssociateRequest.cs` |
| `AssociateWorkspaceResponse` | `src/AmazonConnect/Models/AssociateWorkspaceResponse.cs` |
| `AssociateWorkspaceError` | `src/AmazonConnect/Errors/AssociateWorkspaceError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### BatchCreateRelatedItem

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchCreateRelatedItem(BatchCreateRelatedItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchCreateRelatedItemResponse`
- **Result**: `Task<ApiResult<BatchCreateRelatedItemResponse, BatchCreateRelatedItemError>> BatchCreateRelatedItemAsResult(BatchCreateRelatedItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchCreateRelatedItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesServiceQuotaExceededException([NotNullWhen(true)] out CasesServiceQuotaExceededException? value)` [402] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchCreateRelatedItemRequest` | `src/AmazonConnect/Requests/Operations/BatchCreateRelatedItemRequest.cs` |
| `CasesBatchCreateRelatedItemRequest` | `src/AmazonConnect/Models/CasesBatchCreateRelatedItemRequest.cs` |
| `BatchCreateRelatedItemResponse` | `src/AmazonConnect/Models/BatchCreateRelatedItemResponse.cs` |
| `BatchCreateRelatedItemError` | `src/AmazonConnect/Errors/BatchCreateRelatedItemError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesServiceQuotaExceededException` | `src/AmazonConnect/Models/CasesServiceQuotaExceededException.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### BatchGetCalculatedAttributeForProfile

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetCalculatedAttributeForProfile(BatchGetCalculatedAttributeForProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CalculatedAttributeName`, `DomainName`
- **Returns**: `BatchGetCalculatedAttributeForProfileResponse`
- **Result**: `Task<ApiResult<BatchGetCalculatedAttributeForProfileResponse, BatchGetCalculatedAttributeForProfileApiError>> BatchGetCalculatedAttributeForProfileAsResult(BatchGetCalculatedAttributeForProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetCalculatedAttributeForProfileApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetCalculatedAttributeForProfileRequest` | `src/AmazonConnect/Requests/Operations/BatchGetCalculatedAttributeForProfileRequest.cs` |
| `DomainsCalculatedAttributesBatchGetForProfilesRequest` | `src/AmazonConnect/Models/DomainsCalculatedAttributesBatchGetForProfilesRequest.cs` |
| `BatchGetCalculatedAttributeForProfileResponse` | `src/AmazonConnect/Models/BatchGetCalculatedAttributeForProfileResponse.cs` |
| `BatchGetCalculatedAttributeForProfileApiError` | `src/AmazonConnect/Errors/BatchGetCalculatedAttributeForProfileApiError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### BatchGetCaseRule

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetCaseRule(BatchGetCaseRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Returns**: `BatchGetCaseRuleResponse`
- **Result**: `Task<ApiResult<BatchGetCaseRuleResponse, BatchGetCaseRuleError>> BatchGetCaseRuleAsResult(BatchGetCaseRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetCaseRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetCaseRuleRequest` | `src/AmazonConnect/Requests/Operations/BatchGetCaseRuleRequest.cs` |
| `DomainsRulesBatchRequest` | `src/AmazonConnect/Models/DomainsRulesBatchRequest.cs` |
| `BatchGetCaseRuleResponse` | `src/AmazonConnect/Models/BatchGetCaseRuleResponse.cs` |
| `BatchGetCaseRuleError` | `src/AmazonConnect/Errors/BatchGetCaseRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### BatchGetField

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetField(BatchGetFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Returns**: `BatchGetFieldResponse`
- **Result**: `Task<ApiResult<BatchGetFieldResponse, BatchGetFieldError>> BatchGetFieldAsResult(BatchGetFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetFieldRequest` | `src/AmazonConnect/Requests/Operations/BatchGetFieldRequest.cs` |
| `DomainsFieldsBatchRequest` | `src/AmazonConnect/Models/DomainsFieldsBatchRequest.cs` |
| `BatchGetFieldResponse` | `src/AmazonConnect/Models/BatchGetFieldResponse.cs` |
| `BatchGetFieldError` | `src/AmazonConnect/Errors/BatchGetFieldError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### BatchGetFlowAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetFlowAssociation(BatchGetFlowAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `BatchGetFlowAssociationResponse`
- **Result**: `Task<ApiResult<BatchGetFlowAssociationResponse, BatchGetFlowAssociationError>> BatchGetFlowAssociationAsResult(BatchGetFlowAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetFlowAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetFlowAssociationRequest` | `src/AmazonConnect/Requests/Operations/BatchGetFlowAssociationRequest.cs` |
| `FlowAssociationsBatchRequest` | `src/AmazonConnect/Models/FlowAssociationsBatchRequest.cs` |
| `BatchGetFlowAssociationResponse` | `src/AmazonConnect/Models/BatchGetFlowAssociationResponse.cs` |
| `BatchGetFlowAssociationError` | `src/AmazonConnect/Errors/BatchGetFlowAssociationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### BatchGetProfile

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetProfile(BatchGetProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `BatchGetProfileResponse`
- **Result**: `Task<ApiResult<BatchGetProfileResponse, BatchGetProfileApiError>> BatchGetProfileAsResult(BatchGetProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetProfileApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetProfileRequest` | `src/AmazonConnect/Requests/Operations/BatchGetProfileRequest.cs` |
| `DomainsBatchGetProfilesRequest` | `src/AmazonConnect/Models/DomainsBatchGetProfilesRequest.cs` |
| `BatchGetProfileResponse` | `src/AmazonConnect/Models/BatchGetProfileResponse.cs` |
| `BatchGetProfileApiError` | `src/AmazonConnect/Errors/BatchGetProfileApiError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### BatchPutFieldOptions

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchPutFieldOptions(BatchPutFieldOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`, `FieldId`
- **Returns**: `BatchPutFieldOptionsResponse`
- **Result**: `Task<ApiResult<BatchPutFieldOptionsResponse, BatchPutFieldOptionsError>> BatchPutFieldOptionsAsResult(BatchPutFieldOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchPutFieldOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesServiceQuotaExceededException([NotNullWhen(true)] out CasesServiceQuotaExceededException? value)` [402] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchPutFieldOptionsRequest` | `src/AmazonConnect/Requests/Operations/BatchPutFieldOptionsRequest.cs` |
| `DomainsFieldsOptionsRequest` | `src/AmazonConnect/Models/DomainsFieldsOptionsRequest.cs` |
| `BatchPutFieldOptionsResponse` | `src/AmazonConnect/Models/BatchPutFieldOptionsResponse.cs` |
| `BatchPutFieldOptionsError` | `src/AmazonConnect/Errors/BatchPutFieldOptionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesServiceQuotaExceededException` | `src/AmazonConnect/Models/CasesServiceQuotaExceededException.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### BatchUpdateCase

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchUpdateCase(BatchUpdateCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchUpdateCaseResponse`
- **Result**: `Task<ApiResult<BatchUpdateCaseResponse, BatchUpdateCaseError>> BatchUpdateCaseAsResult(BatchUpdateCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchUpdateCaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchUpdateCaseRequest` | `src/AmazonConnect/Requests/Operations/BatchUpdateCaseRequest.cs` |
| `CasesBatchUpdateCaseRequest` | `src/AmazonConnect/Models/CasesBatchUpdateCaseRequest.cs` |
| `BatchUpdateCaseResponse` | `src/AmazonConnect/Models/BatchUpdateCaseResponse.cs` |
| `BatchUpdateCaseError` | `src/AmazonConnect/Errors/BatchUpdateCaseError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### CreateAttachedFile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAttachedFile(CreateAttachedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `AssociatedResourceArn`
- **Query params (wire ← C#)**: `associatedResourceArn` ← `AssociatedResourceArn`
- **Returns**: `CreateAttachedFileResponse`
- **Result**: `Task<ApiResult<CreateAttachedFileResponse, CreateAttachedFileError>> CreateAttachedFileAsResult(CreateAttachedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAttachedFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAttachedFileRequest` | `src/AmazonConnect/Requests/Operations/CreateAttachedFileRequest.cs` |
| `AttachedFilesFilesRequest` | `src/AmazonConnect/Models/AttachedFilesFilesRequest.cs` |
| `CreateAttachedFileResponse` | `src/AmazonConnect/Models/CreateAttachedFileResponse.cs` |
| `CreateAttachedFileError` | `src/AmazonConnect/Errors/CreateAttachedFileError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### CreateAuthCode

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAuthCode(CreateAuthCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateAuthCodeResponse`
- **Result**: `Task<ApiResult<CreateAuthCodeResponse, CreateAuthCodeError>> CreateAuthCodeAsResult(CreateAuthCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAuthCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAuthCodeRequest` | `src/AmazonConnect/Requests/Operations/CreateAuthCodeRequest.cs` |
| `AuthCodeRequest` | `src/AmazonConnect/Models/AuthCodeRequest.cs` |
| `CreateAuthCodeResponse` | `src/AmazonConnect/Models/CreateAuthCodeResponse.cs` |
| `CreateAuthCodeError` | `src/AmazonConnect/Errors/CreateAuthCodeError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### CreatePushNotificationRegistration

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePushNotificationRegistration(CreatePushNotificationRegistrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreatePushNotificationRegistrationResponse`
- **Result**: `Task<ApiResult<CreatePushNotificationRegistrationResponse, CreatePushNotificationRegistrationError>> CreatePushNotificationRegistrationAsResult(CreatePushNotificationRegistrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePushNotificationRegistrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePushNotificationRegistrationRequest` | `src/AmazonConnect/Requests/Operations/CreatePushNotificationRegistrationRequest.cs` |
| `PushNotificationRegistrationsRequest` | `src/AmazonConnect/Models/PushNotificationRegistrationsRequest.cs` |
| `CreatePushNotificationRegistrationResponse` | `src/AmazonConnect/Models/CreatePushNotificationRegistrationResponse.cs` |
| `CreatePushNotificationRegistrationError` | `src/AmazonConnect/Errors/CreatePushNotificationRegistrationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### CreateSegmentEstimate

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateSegmentEstimate(CreateSegmentEstimateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `CreateSegmentEstimateResponse`
- **Result**: `Task<ApiResult<CreateSegmentEstimateResponse, CreateSegmentEstimateError>> CreateSegmentEstimateAsResult(CreateSegmentEstimateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSegmentEstimateError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSegmentEstimateRequest` | `src/AmazonConnect/Requests/Operations/CreateSegmentEstimateRequest.cs` |
| `DomainsSegmentEstimatesRequest` | `src/AmazonConnect/Models/DomainsSegmentEstimatesRequest.cs` |
| `CreateSegmentEstimateResponse` | `src/AmazonConnect/Models/CreateSegmentEstimateResponse.cs` |
| `CreateSegmentEstimateError` | `src/AmazonConnect/Errors/CreateSegmentEstimateError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### CreateSegmentSnapshot

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateSegmentSnapshot(CreateSegmentSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `SegmentDefinitionName`
- **Returns**: `CreateSegmentSnapshotResponse`
- **Result**: `Task<ApiResult<CreateSegmentSnapshotResponse, CreateSegmentSnapshotError>> CreateSegmentSnapshotAsResult(CreateSegmentSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSegmentSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSegmentSnapshotRequest` | `src/AmazonConnect/Requests/Operations/CreateSegmentSnapshotRequest.cs` |
| `DomainsSegmentsSnapshotsRequest` | `src/AmazonConnect/Models/DomainsSegmentsSnapshotsRequest.cs` |
| `CreateSegmentSnapshotResponse` | `src/AmazonConnect/Models/CreateSegmentSnapshotResponse.cs` |
| `CreateSegmentSnapshotError` | `src/AmazonConnect/Errors/CreateSegmentSnapshotError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### CreateVocabulary

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVocabulary(CreateVocabularyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateVocabularyResponse`
- **Result**: `Task<ApiResult<CreateVocabularyResponse, CreateVocabularyError>> CreateVocabularyAsResult(CreateVocabularyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateVocabularyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVocabularyRequest` | `src/AmazonConnect/Requests/Operations/CreateVocabularyRequest.cs` |
| `VocabularyRequest` | `src/AmazonConnect/Models/VocabularyRequest.cs` |
| `CreateVocabularyResponse` | `src/AmazonConnect/Models/CreateVocabularyResponse.cs` |
| `CreateVocabularyError` | `src/AmazonConnect/Errors/CreateVocabularyError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeactivateEvaluationForm

- **Auth**: `options.Sigv4`
- **Signature**: `DeactivateEvaluationForm(DeactivateEvaluationFormRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EvaluationFormId`
- **Returns**: `DeactivateEvaluationFormResponse`
- **Result**: `Task<ApiResult<DeactivateEvaluationFormResponse, DeactivateEvaluationFormError>> DeactivateEvaluationFormAsResult(DeactivateEvaluationFormRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeactivateEvaluationFormError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeactivateEvaluationFormRequest` | `src/AmazonConnect/Requests/Operations/DeactivateEvaluationFormRequest.cs` |
| `EvaluationFormsDeactivateRequest` | `src/AmazonConnect/Models/EvaluationFormsDeactivateRequest.cs` |
| `DeactivateEvaluationFormResponse` | `src/AmazonConnect/Models/DeactivateEvaluationFormResponse.cs` |
| `DeactivateEvaluationFormError` | `src/AmazonConnect/Errors/DeactivateEvaluationFormError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteCampaignChannelSubtypeConfig

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCampaignChannelSubtypeConfig(DeleteCampaignChannelSubtypeConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ChannelSubtype`
- **Query params (wire ← C#)**: `channelSubtype` ← `ChannelSubtype`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteCampaignChannelSubtypeConfigError>> DeleteCampaignChannelSubtypeConfigAsResult(DeleteCampaignChannelSubtypeConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCampaignChannelSubtypeConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCampaignChannelSubtypeConfigRequest` | `src/AmazonConnect/Requests/Operations/DeleteCampaignChannelSubtypeConfigRequest.cs` |
| `DeleteCampaignChannelSubtypeConfigError` | `src/AmazonConnect/Errors/DeleteCampaignChannelSubtypeConfigError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### DeleteCampaignCommunicationTime

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCampaignCommunicationTime(DeleteCampaignCommunicationTimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Config`
- **Query params (wire ← C#)**: `config` ← `Config`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteCampaignCommunicationTimeError>> DeleteCampaignCommunicationTimeAsResult(DeleteCampaignCommunicationTimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCampaignCommunicationTimeError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCampaignCommunicationTimeRequest` | `src/AmazonConnect/Requests/Operations/DeleteCampaignCommunicationTimeRequest.cs` |
| `DeleteCampaignCommunicationTimeError` | `src/AmazonConnect/Errors/DeleteCampaignCommunicationTimeError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### DeleteCampaignEntryLimits

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCampaignEntryLimits(DeleteCampaignEntryLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteCampaignEntryLimitsError>> DeleteCampaignEntryLimitsAsResult(DeleteCampaignEntryLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCampaignEntryLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCampaignEntryLimitsRequest` | `src/AmazonConnect/Requests/Operations/DeleteCampaignEntryLimitsRequest.cs` |
| `DeleteCampaignEntryLimitsError` | `src/AmazonConnect/Errors/DeleteCampaignEntryLimitsError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### DeletePushNotificationRegistration

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePushNotificationRegistration(DeletePushNotificationRegistrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `RegistrationId`, `ContactId`
- **Query params (wire ← C#)**: `contactId` ← `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeletePushNotificationRegistrationError>> DeletePushNotificationRegistrationAsResult(DeletePushNotificationRegistrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePushNotificationRegistrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePushNotificationRegistrationRequest` | `src/AmazonConnect/Requests/Operations/DeletePushNotificationRegistrationRequest.cs` |
| `DeletePushNotificationRegistrationError` | `src/AmazonConnect/Errors/DeletePushNotificationRegistrationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteSession

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSession(DeleteSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `SessionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteSessionError>> DeleteSessionAsResult(DeleteSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSessionRequest` | `src/AmazonConnect/Requests/Operations/DeleteSessionRequest.cs` |
| `DeleteSessionError` | `src/AmazonConnect/Errors/DeleteSessionError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteVocabulary

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVocabulary(DeleteVocabularyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `VocabularyId`
- **Returns**: `DeleteVocabularyResponse`
- **Result**: `Task<ApiResult<DeleteVocabularyResponse, DeleteVocabularyError>> DeleteVocabularyAsResult(DeleteVocabularyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteVocabularyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseExceptionAmazonConnectServiceOperationsApi([NotNullWhen(true)] out ResourceInUseExceptionAmazonConnectServiceOperationsApi? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVocabularyRequest` | `src/AmazonConnect/Requests/Operations/DeleteVocabularyRequest.cs` |
| `DeleteVocabularyResponse` | `src/AmazonConnect/Models/DeleteVocabularyResponse.cs` |
| `DeleteVocabularyError` | `src/AmazonConnect/Errors/DeleteVocabularyError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceInUseExceptionAmazonConnectServiceOperationsApi` | `src/AmazonConnect/Models/ResourceInUseExceptionAmazonConnectServiceOperationsApi.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeAuthenticationProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAuthenticationProfile(DescribeAuthenticationProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthenticationProfileId`, `InstanceId`
- **Returns**: `DescribeAuthenticationProfileResponse`
- **Result**: `Task<ApiResult<DescribeAuthenticationProfileResponse, DescribeAuthenticationProfileError>> DescribeAuthenticationProfileAsResult(DescribeAuthenticationProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAuthenticationProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAuthenticationProfileRequest` | `src/AmazonConnect/Requests/Operations/DescribeAuthenticationProfileRequest.cs` |
| `DescribeAuthenticationProfileResponse` | `src/AmazonConnect/Models/DescribeAuthenticationProfileResponse.cs` |
| `DescribeAuthenticationProfileError` | `src/AmazonConnect/Errors/DescribeAuthenticationProfileError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeUserHierarchyStructure

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUserHierarchyStructure(DescribeUserHierarchyStructureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `DescribeUserHierarchyStructureResponse`
- **Result**: `Task<ApiResult<DescribeUserHierarchyStructureResponse, DescribeUserHierarchyStructureError>> DescribeUserHierarchyStructureAsResult(DescribeUserHierarchyStructureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeUserHierarchyStructureError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUserHierarchyStructureRequest` | `src/AmazonConnect/Requests/Operations/DescribeUserHierarchyStructureRequest.cs` |
| `DescribeUserHierarchyStructureResponse` | `src/AmazonConnect/Models/DescribeUserHierarchyStructureResponse.cs` |
| `DescribeUserHierarchyStructureError` | `src/AmazonConnect/Errors/DescribeUserHierarchyStructureError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeVocabulary

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVocabulary(DescribeVocabularyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `VocabularyId`
- **Returns**: `DescribeVocabularyResponse`
- **Result**: `Task<ApiResult<DescribeVocabularyResponse, DescribeVocabularyError>> DescribeVocabularyAsResult(DescribeVocabularyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeVocabularyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeVocabularyRequest` | `src/AmazonConnect/Requests/Operations/DescribeVocabularyRequest.cs` |
| `DescribeVocabularyResponse` | `src/AmazonConnect/Models/DescribeVocabularyResponse.cs` |
| `DescribeVocabularyError` | `src/AmazonConnect/Errors/DescribeVocabularyError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DetectProfileObjectType

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DetectProfileObjectType(DetectProfileObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DetectProfileObjectTypeResponse`
- **Result**: `Task<ApiResult<DetectProfileObjectTypeResponse, DetectProfileObjectTypeError>> DetectProfileObjectTypeAsResult(DetectProfileObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetectProfileObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetectProfileObjectTypeRequest` | `src/AmazonConnect/Requests/Operations/DetectProfileObjectTypeRequest.cs` |
| `DomainsDetectObjectTypesRequest` | `src/AmazonConnect/Models/DomainsDetectObjectTypesRequest.cs` |
| `DetectProfileObjectTypeResponse` | `src/AmazonConnect/Models/DetectProfileObjectTypeResponse.cs` |
| `DetectProfileObjectTypeError` | `src/AmazonConnect/Errors/DetectProfileObjectTypeError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DisassociateApprovedOrigin

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateApprovedOrigin(DisassociateApprovedOriginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `Origin`
- **Query params (wire ← C#)**: `origin` ← `Origin`, `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateApprovedOriginError>> DisassociateApprovedOriginAsResult(DisassociateApprovedOriginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateApprovedOriginError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateApprovedOriginRequest` | `src/AmazonConnect/Requests/Operations/DisassociateApprovedOriginRequest.cs` |
| `DisassociateApprovedOriginError` | `src/AmazonConnect/Errors/DisassociateApprovedOriginError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateBot

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateBot(DisassociateBotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateBotError>> DisassociateBotAsResult(DisassociateBotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateBotError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateBotRequest` | `src/AmazonConnect/Requests/Operations/DisassociateBotRequest.cs` |
| `InstanceBotRequest` | `src/AmazonConnect/Models/InstanceBotRequest.cs` |
| `DisassociateBotError` | `src/AmazonConnect/Errors/DisassociateBotError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateEmailAddressAlias

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateEmailAddressAlias(DisassociateEmailAddressAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EmailAddressId`, `InstanceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateEmailAddressAliasError>> DisassociateEmailAddressAliasAsResult(DisassociateEmailAddressAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateEmailAddressAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateEmailAddressAliasRequest` | `src/AmazonConnect/Requests/Operations/DisassociateEmailAddressAliasRequest.cs` |
| `EmailAddressesDisassociateAliasRequest` | `src/AmazonConnect/Models/EmailAddressesDisassociateAliasRequest.cs` |
| `DisassociateEmailAddressAliasError` | `src/AmazonConnect/Errors/DisassociateEmailAddressAliasError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateHoursOfOperations

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateHoursOfOperations(DisassociateHoursOfOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `HoursOfOperationId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateHoursOfOperationsError>> DisassociateHoursOfOperationsAsResult(DisassociateHoursOfOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateHoursOfOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConditionalOperationFailedException([NotNullWhen(true)] out ConditionalOperationFailedException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateHoursOfOperationsRequest` | `src/AmazonConnect/Requests/Operations/DisassociateHoursOfOperationsRequest.cs` |
| `HoursOfOperationsDisassociateHoursRequest` | `src/AmazonConnect/Models/HoursOfOperationsDisassociateHoursRequest.cs` |
| `DisassociateHoursOfOperationsError` | `src/AmazonConnect/Errors/DisassociateHoursOfOperationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConditionalOperationFailedException` | `src/AmazonConnect/Models/ConditionalOperationFailedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateLambdaFunction

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateLambdaFunction(DisassociateLambdaFunctionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `FunctionArn`
- **Query params (wire ← C#)**: `functionArn` ← `FunctionArn`, `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateLambdaFunctionError>> DisassociateLambdaFunctionAsResult(DisassociateLambdaFunctionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateLambdaFunctionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateLambdaFunctionRequest` | `src/AmazonConnect/Requests/Operations/DisassociateLambdaFunctionRequest.cs` |
| `DisassociateLambdaFunctionError` | `src/AmazonConnect/Errors/DisassociateLambdaFunctionError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateLexBot

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateLexBot(DisassociateLexBotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `BotName`, `LexRegion`
- **Query params (wire ← C#)**: `botName` ← `BotName`, `lexRegion` ← `LexRegion`, `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateLexBotError>> DisassociateLexBotAsResult(DisassociateLexBotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateLexBotError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateLexBotRequest` | `src/AmazonConnect/Requests/Operations/DisassociateLexBotRequest.cs` |
| `DisassociateLexBotError` | `src/AmazonConnect/Errors/DisassociateLexBotError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateQueueEmailAddresses

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateQueueEmailAddresses(DisassociateQueueEmailAddressesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QueueId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateQueueEmailAddressesError>> DisassociateQueueEmailAddressesAsResult(DisassociateQueueEmailAddressesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateQueueEmailAddressesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateQueueEmailAddressesRequest` | `src/AmazonConnect/Requests/Operations/DisassociateQueueEmailAddressesRequest.cs` |
| `QueuesDisassociateEmailAddressesRequest` | `src/AmazonConnect/Models/QueuesDisassociateEmailAddressesRequest.cs` |
| `DisassociateQueueEmailAddressesError` | `src/AmazonConnect/Errors/DisassociateQueueEmailAddressesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateQueueQuickConnects

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateQueueQuickConnects(DisassociateQueueQuickConnectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QueueId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateQueueQuickConnectsError>> DisassociateQueueQuickConnectsAsResult(DisassociateQueueQuickConnectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateQueueQuickConnectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateQueueQuickConnectsRequest` | `src/AmazonConnect/Requests/Operations/DisassociateQueueQuickConnectsRequest.cs` |
| `QueuesDisassociateQuickConnectsRequest` | `src/AmazonConnect/Models/QueuesDisassociateQuickConnectsRequest.cs` |
| `DisassociateQueueQuickConnectsError` | `src/AmazonConnect/Errors/DisassociateQueueQuickConnectsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateRoutingProfileQueues

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateRoutingProfileQueues(DisassociateRoutingProfileQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `RoutingProfileId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateRoutingProfileQueuesError>> DisassociateRoutingProfileQueuesAsResult(DisassociateRoutingProfileQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateRoutingProfileQueuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateRoutingProfileQueuesRequest` | `src/AmazonConnect/Requests/Operations/DisassociateRoutingProfileQueuesRequest.cs` |
| `RoutingProfilesDisassociateQueuesRequest` | `src/AmazonConnect/Models/RoutingProfilesDisassociateQueuesRequest.cs` |
| `DisassociateRoutingProfileQueuesError` | `src/AmazonConnect/Errors/DisassociateRoutingProfileQueuesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateSecurityKey

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateSecurityKey(DisassociateSecurityKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `AssociationId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateSecurityKeyError>> DisassociateSecurityKeyAsResult(DisassociateSecurityKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateSecurityKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateSecurityKeyRequest` | `src/AmazonConnect/Requests/Operations/DisassociateSecurityKeyRequest.cs` |
| `DisassociateSecurityKeyError` | `src/AmazonConnect/Errors/DisassociateSecurityKeyError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateSecurityProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateSecurityProfiles(DisassociateSecurityProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateSecurityProfilesError>> DisassociateSecurityProfilesAsResult(DisassociateSecurityProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateSecurityProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConditionalOperationFailedException([NotNullWhen(true)] out ConditionalOperationFailedException? value)` [409] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateSecurityProfilesOperationRequest` | `src/AmazonConnect/Requests/Operations/DisassociateSecurityProfilesOperationRequest.cs` |
| `DisassociateSecurityProfilesRequest` | `src/AmazonConnect/Models/DisassociateSecurityProfilesRequest.cs` |
| `DisassociateSecurityProfilesError` | `src/AmazonConnect/Errors/DisassociateSecurityProfilesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConditionalOperationFailedException` | `src/AmazonConnect/Models/ConditionalOperationFailedException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateUserProficiencies

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateUserProficiencies(DisassociateUserProficienciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `UserId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateUserProficienciesError>> DisassociateUserProficienciesAsResult(DisassociateUserProficienciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateUserProficienciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateUserProficienciesRequest` | `src/AmazonConnect/Requests/Operations/DisassociateUserProficienciesRequest.cs` |
| `UsersDisassociateProficienciesRequest` | `src/AmazonConnect/Models/UsersDisassociateProficienciesRequest.cs` |
| `DisassociateUserProficienciesError` | `src/AmazonConnect/Errors/DisassociateUserProficienciesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateWorkspace

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateWorkspace(DisassociateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `WorkspaceId`
- **Returns**: `DisassociateWorkspaceResponse`
- **Result**: `Task<ApiResult<DisassociateWorkspaceResponse, DisassociateWorkspaceError>> DisassociateWorkspaceAsResult(DisassociateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateWorkspaceRequest` | `src/AmazonConnect/Requests/Operations/DisassociateWorkspaceRequest.cs` |
| `WorkspacesDisassociateRequest` | `src/AmazonConnect/Models/WorkspacesDisassociateRequest.cs` |
| `DisassociateWorkspaceResponse` | `src/AmazonConnect/Models/DisassociateWorkspaceResponse.cs` |
| `DisassociateWorkspaceError` | `src/AmazonConnect/Errors/DisassociateWorkspaceError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### EvaluateSession

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `EvaluateSession(EvaluateSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, EvaluateSessionError>> EvaluateSessionAsResult(EvaluateSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EvaluateSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EvaluateSessionOperationRequest` | `src/AmazonConnect/Requests/Operations/EvaluateSessionOperationRequest.cs` |
| `XAmzTargetAmazonConnectServiceOperationsApi` | `src/AmazonConnect/Models/Enums/XAmzTargetAmazonConnectServiceOperationsApi.cs` |
| `EvaluateSessionError` | `src/AmazonConnect/Errors/EvaluateSessionError.cs` |

### GetCampaignState

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCampaignState(GetCampaignStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetCampaignStateResponse`
- **Result**: `Task<ApiResult<GetCampaignStateResponse, GetCampaignStateError>> GetCampaignStateAsResult(GetCampaignStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCampaignStateError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCampaignStateRequest` | `src/AmazonConnect/Requests/Operations/GetCampaignStateRequest.cs` |
| `GetCampaignStateResponse` | `src/AmazonConnect/Models/GetCampaignStateResponse.cs` |
| `GetCampaignStateError` | `src/AmazonConnect/Errors/GetCampaignStateError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### GetCampaignState1

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCampaignState1(GetCampaignState1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetCampaignStateResponse`
- **Result**: `Task<ApiResult<GetCampaignStateResponse, GetCampaignState1Error>> GetCampaignState1AsResult(GetCampaignState1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCampaignState1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCampaignState1Request` | `src/AmazonConnect/Requests/Operations/GetCampaignState1Request.cs` |
| `GetCampaignStateResponse` | `src/AmazonConnect/Models/GetCampaignStateResponse.cs` |
| `GetCampaignState1Error` | `src/AmazonConnect/Errors/GetCampaignState1Error.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### GetCampaignStateBatch

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCampaignStateBatch(GetCampaignStateBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetCampaignStateBatchResponse`
- **Result**: `Task<ApiResult<GetCampaignStateBatchResponse, GetCampaignStateBatchError>> GetCampaignStateBatchAsResult(GetCampaignStateBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCampaignStateBatchError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCampaignStateBatchRequest` | `src/AmazonConnect/Requests/Operations/GetCampaignStateBatchRequest.cs` |
| `CampaignsStateRequest` | `src/AmazonConnect/Models/CampaignsStateRequest.cs` |
| `GetCampaignStateBatchResponse` | `src/AmazonConnect/Models/GetCampaignStateBatchResponse.cs` |
| `GetCampaignStateBatchError` | `src/AmazonConnect/Errors/GetCampaignStateBatchError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### GetCampaignStateBatch1

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCampaignStateBatch1(GetCampaignStateBatch1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetCampaignStateBatchResponse`
- **Result**: `Task<ApiResult<GetCampaignStateBatchResponse, GetCampaignStateBatch1Error>> GetCampaignStateBatch1AsResult(GetCampaignStateBatch1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCampaignStateBatch1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCampaignStateBatch1Request` | `src/AmazonConnect/Requests/Operations/GetCampaignStateBatch1Request.cs` |
| `V2CampaignsStateRequest` | `src/AmazonConnect/Models/V2CampaignsStateRequest.cs` |
| `GetCampaignStateBatchResponse` | `src/AmazonConnect/Models/GetCampaignStateBatchResponse.cs` |
| `GetCampaignStateBatch1Error` | `src/AmazonConnect/Errors/GetCampaignStateBatch1Error.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### GetCaseAuditEvents

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCaseAuditEvents(GetCaseAuditEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CaseId`, `DomainId`
- **Returns**: `GetCaseAuditEventsResponse`
- **Result**: `Task<ApiResult<GetCaseAuditEventsResponse, GetCaseAuditEventsError>> GetCaseAuditEventsAsResult(GetCaseAuditEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCaseAuditEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCaseAuditEventsRequest` | `src/AmazonConnect/Requests/Operations/GetCaseAuditEventsRequest.cs` |
| `DomainsCasesAuditHistoryRequest` | `src/AmazonConnect/Models/DomainsCasesAuditHistoryRequest.cs` |
| `GetCaseAuditEventsResponse` | `src/AmazonConnect/Models/GetCaseAuditEventsResponse.cs` |
| `GetCaseAuditEventsError` | `src/AmazonConnect/Errors/GetCaseAuditEventsError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### GetCaseEventConfiguration

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCaseEventConfiguration(GetCaseEventConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Returns**: `GetCaseEventConfigurationResponse`
- **Result**: `Task<ApiResult<GetCaseEventConfigurationResponse, GetCaseEventConfigurationError>> GetCaseEventConfigurationAsResult(GetCaseEventConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCaseEventConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCaseEventConfigurationRequest` | `src/AmazonConnect/Requests/Operations/GetCaseEventConfigurationRequest.cs` |
| `GetCaseEventConfigurationResponse` | `src/AmazonConnect/Models/GetCaseEventConfigurationResponse.cs` |
| `GetCaseEventConfigurationError` | `src/AmazonConnect/Errors/GetCaseEventConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### GetCrossRegionRouting

- **Auth**: `options.Sigv4`
- **Signature**: `GetCrossRegionRouting(GetCrossRegionRoutingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `GetCrossRegionRoutingResponse`
- **Result**: `Task<ApiResult<GetCrossRegionRoutingResponse, GetCrossRegionRoutingError>> GetCrossRegionRoutingAsResult(GetCrossRegionRoutingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCrossRegionRoutingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCrossRegionRoutingRequest` | `src/AmazonConnect/Requests/Operations/GetCrossRegionRoutingRequest.cs` |
| `GetCrossRegionRoutingResponse` | `src/AmazonConnect/Models/GetCrossRegionRoutingResponse.cs` |
| `GetCrossRegionRoutingError` | `src/AmazonConnect/Errors/GetCrossRegionRoutingError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetEffectiveHoursOfOperations

- **Auth**: `options.Sigv4`
- **Signature**: `GetEffectiveHoursOfOperations(GetEffectiveHoursOfOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `HoursOfOperationId`, `FromDate`, `ToDate`
- **Query params (wire ← C#)**: `fromDate` ← `FromDate`, `toDate` ← `ToDate`
- **Returns**: `GetEffectiveHoursOfOperationsResponse`
- **Result**: `Task<ApiResult<GetEffectiveHoursOfOperationsResponse, GetEffectiveHoursOfOperationsError>> GetEffectiveHoursOfOperationsAsResult(GetEffectiveHoursOfOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEffectiveHoursOfOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEffectiveHoursOfOperationsRequest` | `src/AmazonConnect/Requests/Operations/GetEffectiveHoursOfOperationsRequest.cs` |
| `GetEffectiveHoursOfOperationsResponse` | `src/AmazonConnect/Models/GetEffectiveHoursOfOperationsResponse.cs` |
| `GetEffectiveHoursOfOperationsError` | `src/AmazonConnect/Errors/GetEffectiveHoursOfOperationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetEvaluationFormValidation

- **Auth**: `options.Sigv4`
- **Signature**: `GetEvaluationFormValidation(GetEvaluationFormValidationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EvaluationFormId`
- **Query params (wire ← C#)**: `version` ← `Version`
- **Returns**: `GetEvaluationFormValidationResponse`
- **Result**: `Task<ApiResult<GetEvaluationFormValidationResponse, GetEvaluationFormValidationError>> GetEvaluationFormValidationAsResult(GetEvaluationFormValidationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEvaluationFormValidationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEvaluationFormValidationRequest` | `src/AmazonConnect/Requests/Operations/GetEvaluationFormValidationRequest.cs` |
| `GetEvaluationFormValidationResponse` | `src/AmazonConnect/Models/GetEvaluationFormValidationResponse.cs` |
| `GetEvaluationFormValidationError` | `src/AmazonConnect/Errors/GetEvaluationFormValidationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetMatches

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMatches(GetMatchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `GetMatchesResponse`
- **Result**: `Task<ApiResult<GetMatchesResponse, GetMatchesError>> GetMatchesAsResult(GetMatchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMatchesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMatchesRequest` | `src/AmazonConnect/Requests/Operations/GetMatchesRequest.cs` |
| `GetMatchesResponse` | `src/AmazonConnect/Models/GetMatchesResponse.cs` |
| `GetMatchesError` | `src/AmazonConnect/Errors/GetMatchesError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetMergeCasesStatus

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMergeCasesStatus(GetMergeCasesStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`, `CaseId`
- **Returns**: `GetMergeCasesStatusResponse`
- **Result**: `Task<ApiResult<GetMergeCasesStatusResponse, GetMergeCasesStatusError>> GetMergeCasesStatusAsResult(GetMergeCasesStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMergeCasesStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMergeCasesStatusRequest` | `src/AmazonConnect/Requests/Operations/GetMergeCasesStatusRequest.cs` |
| `GetMergeCasesStatusResponse` | `src/AmazonConnect/Models/GetMergeCasesStatusResponse.cs` |
| `GetMergeCasesStatusError` | `src/AmazonConnect/Errors/GetMergeCasesStatusError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### GetObjectTypeAttributeStatistics

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetObjectTypeAttributeStatistics(GetObjectTypeAttributeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `ObjectTypeName`, `AttributeName`
- **Returns**: `GetObjectTypeAttributeStatisticsResponse`
- **Result**: `Task<ApiResult<GetObjectTypeAttributeStatisticsResponse, GetObjectTypeAttributeStatisticsError>> GetObjectTypeAttributeStatisticsAsResult(GetObjectTypeAttributeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetObjectTypeAttributeStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetObjectTypeAttributeStatisticsRequest` | `src/AmazonConnect/Requests/Operations/GetObjectTypeAttributeStatisticsRequest.cs` |
| `GetObjectTypeAttributeStatisticsResponse` | `src/AmazonConnect/Models/GetObjectTypeAttributeStatisticsResponse.cs` |
| `GetObjectTypeAttributeStatisticsError` | `src/AmazonConnect/Errors/GetObjectTypeAttributeStatisticsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetProfileHistoryRecord

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetProfileHistoryRecord(GetProfileHistoryRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `ProfileId`, `Id`
- **Returns**: `GetProfileHistoryRecordResponse`
- **Result**: `Task<ApiResult<GetProfileHistoryRecordResponse, GetProfileHistoryRecordError>> GetProfileHistoryRecordAsResult(GetProfileHistoryRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetProfileHistoryRecordError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProfileHistoryRecordRequest` | `src/AmazonConnect/Requests/Operations/GetProfileHistoryRecordRequest.cs` |
| `GetProfileHistoryRecordResponse` | `src/AmazonConnect/Models/GetProfileHistoryRecordResponse.cs` |
| `GetProfileHistoryRecordError` | `src/AmazonConnect/Errors/GetProfileHistoryRecordError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetProfileRecommendations

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetProfileRecommendations(GetProfileRecommendationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `ProfileId`
- **Returns**: `GetProfileRecommendationsResponse`
- **Result**: `Task<ApiResult<GetProfileRecommendationsResponse, GetProfileRecommendationsError>> GetProfileRecommendationsAsResult(GetProfileRecommendationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetProfileRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProfileRecommendationsRequest` | `src/AmazonConnect/Requests/Operations/GetProfileRecommendationsRequest.cs` |
| `DomainsProfilesRecommendationsRequest` | `src/AmazonConnect/Models/DomainsProfilesRecommendationsRequest.cs` |
| `GetProfileRecommendationsResponse` | `src/AmazonConnect/Models/GetProfileRecommendationsResponse.cs` |
| `GetProfileRecommendationsError` | `src/AmazonConnect/Errors/GetProfileRecommendationsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetPromptFile

- **Auth**: `options.Sigv4`
- **Signature**: `GetPromptFile(GetPromptFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `PromptId`
- **Returns**: `GetPromptFileResponse`
- **Result**: `Task<ApiResult<GetPromptFileResponse, GetPromptFileError>> GetPromptFileAsResult(GetPromptFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPromptFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPromptFileRequest` | `src/AmazonConnect/Requests/Operations/GetPromptFileRequest.cs` |
| `GetPromptFileResponse` | `src/AmazonConnect/Models/GetPromptFileResponse.cs` |
| `GetPromptFileError` | `src/AmazonConnect/Errors/GetPromptFileError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetSegmentEstimate

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSegmentEstimate(GetSegmentEstimateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `EstimateId`
- **Returns**: `GetSegmentEstimateResponse`
- **Result**: `Task<ApiResult<GetSegmentEstimateResponse, GetSegmentEstimateError>> GetSegmentEstimateAsResult(GetSegmentEstimateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSegmentEstimateError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSegmentEstimateRequest` | `src/AmazonConnect/Requests/Operations/GetSegmentEstimateRequest.cs` |
| `GetSegmentEstimateResponse` | `src/AmazonConnect/Models/GetSegmentEstimateResponse.cs` |
| `GetSegmentEstimateError` | `src/AmazonConnect/Errors/GetSegmentEstimateError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetSegmentMembership

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSegmentMembership(GetSegmentMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `SegmentDefinitionName`
- **Returns**: `GetSegmentMembershipResponse`
- **Result**: `Task<ApiResult<GetSegmentMembershipResponse, GetSegmentMembershipError>> GetSegmentMembershipAsResult(GetSegmentMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSegmentMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSegmentMembershipRequest` | `src/AmazonConnect/Requests/Operations/GetSegmentMembershipRequest.cs` |
| `DomainsSegmentsMembershipRequest` | `src/AmazonConnect/Models/DomainsSegmentsMembershipRequest.cs` |
| `GetSegmentMembershipResponse` | `src/AmazonConnect/Models/GetSegmentMembershipResponse.cs` |
| `GetSegmentMembershipError` | `src/AmazonConnect/Errors/GetSegmentMembershipError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetSegmentSnapshot

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSegmentSnapshot(GetSegmentSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `SegmentDefinitionName`, `SnapshotId`
- **Returns**: `GetSegmentSnapshotResponse`
- **Result**: `Task<ApiResult<GetSegmentSnapshotResponse, GetSegmentSnapshotError>> GetSegmentSnapshotAsResult(GetSegmentSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSegmentSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSegmentSnapshotRequest` | `src/AmazonConnect/Requests/Operations/GetSegmentSnapshotRequest.cs` |
| `GetSegmentSnapshotResponse` | `src/AmazonConnect/Models/GetSegmentSnapshotResponse.cs` |
| `GetSegmentSnapshotError` | `src/AmazonConnect/Errors/GetSegmentSnapshotError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetSimilarProfiles

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSimilarProfiles(GetSimilarProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `GetSimilarProfilesResponse`
- **Result**: `Task<ApiResult<GetSimilarProfilesResponse, GetSimilarProfilesError>> GetSimilarProfilesAsResult(GetSimilarProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSimilarProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSimilarProfilesRequest` | `src/AmazonConnect/Requests/Operations/GetSimilarProfilesRequest.cs` |
| `DomainsMatchesRequest` | `src/AmazonConnect/Models/DomainsMatchesRequest.cs` |
| `GetSimilarProfilesResponse` | `src/AmazonConnect/Models/GetSimilarProfilesResponse.cs` |
| `GetSimilarProfilesError` | `src/AmazonConnect/Errors/GetSimilarProfilesError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetTestCaseExecutionSummary

- **Auth**: `options.Sigv4`
- **Signature**: `GetTestCaseExecutionSummary(GetTestCaseExecutionSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `TestCaseId`, `TestCaseExecutionId`
- **Returns**: `GetTestCaseExecutionSummaryResponse`
- **Result**: `Task<ApiResult<GetTestCaseExecutionSummaryResponse, GetTestCaseExecutionSummaryError>> GetTestCaseExecutionSummaryAsResult(GetTestCaseExecutionSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTestCaseExecutionSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTestCaseExecutionSummaryRequest` | `src/AmazonConnect/Requests/Operations/GetTestCaseExecutionSummaryRequest.cs` |
| `GetTestCaseExecutionSummaryResponse` | `src/AmazonConnect/Models/GetTestCaseExecutionSummaryResponse.cs` |
| `GetTestCaseExecutionSummaryError` | `src/AmazonConnect/Errors/GetTestCaseExecutionSummaryError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetTrafficDistribution

- **Auth**: `options.Sigv4`
- **Signature**: `GetTrafficDistribution(GetTrafficDistributionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetTrafficDistributionResponse`
- **Result**: `Task<ApiResult<GetTrafficDistributionResponse, GetTrafficDistributionError>> GetTrafficDistributionAsResult(GetTrafficDistributionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTrafficDistributionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTrafficDistributionRequest` | `src/AmazonConnect/Requests/Operations/GetTrafficDistributionRequest.cs` |
| `GetTrafficDistributionResponse` | `src/AmazonConnect/Models/GetTrafficDistributionResponse.cs` |
| `GetTrafficDistributionError` | `src/AmazonConnect/Errors/GetTrafficDistributionError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### GetUploadJobPath

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUploadJobPath(GetUploadJobPathRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `JobId`
- **Returns**: `GetUploadJobPathResponse`
- **Result**: `Task<ApiResult<GetUploadJobPathResponse, GetUploadJobPathError>> GetUploadJobPathAsResult(GetUploadJobPathRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetUploadJobPathError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUploadJobPathRequest` | `src/AmazonConnect/Requests/Operations/GetUploadJobPathRequest.cs` |
| `GetUploadJobPathResponse` | `src/AmazonConnect/Models/GetUploadJobPathResponse.cs` |
| `GetUploadJobPathError` | `src/AmazonConnect/Errors/GetUploadJobPathError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetWorkflowSteps

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetWorkflowSteps(GetWorkflowStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `WorkflowId`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `GetWorkflowStepsResponse`
- **Result**: `Task<ApiResult<GetWorkflowStepsResponse, GetWorkflowStepsError>> GetWorkflowStepsAsResult(GetWorkflowStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWorkflowStepsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkflowStepsRequest` | `src/AmazonConnect/Requests/Operations/GetWorkflowStepsRequest.cs` |
| `GetWorkflowStepsResponse` | `src/AmazonConnect/Models/GetWorkflowStepsResponse.cs` |
| `GetWorkflowStepsError` | `src/AmazonConnect/Errors/GetWorkflowStepsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListAnalyticsDataLakeDataSets

- **Auth**: `options.Sigv4`
- **Signature**: `ListAnalyticsDataLakeDataSets(ListAnalyticsDataLakeDataSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAnalyticsDataLakeDataSetsResponse`
- **Result**: `Task<ApiResult<ListAnalyticsDataLakeDataSetsResponse, ListAnalyticsDataLakeDataSetsError>> ListAnalyticsDataLakeDataSetsAsResult(ListAnalyticsDataLakeDataSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAnalyticsDataLakeDataSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnalyticsDataLakeDataSetsRequest` | `src/AmazonConnect/Requests/Operations/ListAnalyticsDataLakeDataSetsRequest.cs` |
| `ListAnalyticsDataLakeDataSetsResponse` | `src/AmazonConnect/Models/ListAnalyticsDataLakeDataSetsResponse.cs` |
| `ListAnalyticsDataLakeDataSetsError` | `src/AmazonConnect/Errors/ListAnalyticsDataLakeDataSetsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListApprovedOrigins

- **Auth**: `options.Sigv4`
- **Signature**: `ListApprovedOrigins(ListApprovedOriginsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListApprovedOriginsResponse`
- **Result**: `Task<ApiResult<ListApprovedOriginsResponse, ListApprovedOriginsError>> ListApprovedOriginsAsResult(ListApprovedOriginsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListApprovedOriginsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApprovedOriginsRequest` | `src/AmazonConnect/Requests/Operations/ListApprovedOriginsRequest.cs` |
| `ListApprovedOriginsResponse` | `src/AmazonConnect/Models/ListApprovedOriginsResponse.cs` |
| `ListApprovedOriginsError` | `src/AmazonConnect/Errors/ListApprovedOriginsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListAuthenticationProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `ListAuthenticationProfiles(ListAuthenticationProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAuthenticationProfilesResponse`
- **Result**: `Task<ApiResult<ListAuthenticationProfilesResponse, ListAuthenticationProfilesError>> ListAuthenticationProfilesAsResult(ListAuthenticationProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAuthenticationProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuthenticationProfilesRequest` | `src/AmazonConnect/Requests/Operations/ListAuthenticationProfilesRequest.cs` |
| `ListAuthenticationProfilesResponse` | `src/AmazonConnect/Models/ListAuthenticationProfilesResponse.cs` |
| `ListAuthenticationProfilesError` | `src/AmazonConnect/Errors/ListAuthenticationProfilesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListBots

- **Auth**: `options.Sigv4`
- **Signature**: `ListBots(ListBotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `LexVersion`
- **Query params (wire ← C#)**: `lexVersion` ← `LexVersion`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListBotsResponse`
- **Result**: `Task<ApiResult<ListBotsResponse, ListBotsError>> ListBotsAsResult(ListBotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBotsRequest` | `src/AmazonConnect/Requests/Operations/ListBotsRequest.cs` |
| `LexVersion` | `src/AmazonConnect/Models/Enums/LexVersion.cs` |
| `ListBotsResponse` | `src/AmazonConnect/Models/ListBotsResponse.cs` |
| `ListBotsError` | `src/AmazonConnect/Errors/ListBotsError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListCampaigns

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListCampaigns(ListCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListCampaignsResponse`
- **Result**: `Task<ApiResult<ListCampaignsResponse, ListCampaignsError>> ListCampaignsAsResult(ListCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCampaignsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCampaignsRequest` | `src/AmazonConnect/Requests/Operations/ListCampaignsRequest.cs` |
| `CampaignsSummaryRequest` | `src/AmazonConnect/Models/CampaignsSummaryRequest.cs` |
| `ListCampaignsResponse` | `src/AmazonConnect/Models/ListCampaignsResponse.cs` |
| `ListCampaignsError` | `src/AmazonConnect/Errors/ListCampaignsError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### ListCampaigns1

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListCampaigns1(ListCampaigns1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListCampaignsResponse`
- **Result**: `Task<ApiResult<ListCampaignsResponse, ListCampaigns1Error>> ListCampaigns1AsResult(ListCampaigns1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCampaigns1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCampaigns1Request` | `src/AmazonConnect/Requests/Operations/ListCampaigns1Request.cs` |
| `V2CampaignsSummaryRequest` | `src/AmazonConnect/Models/V2CampaignsSummaryRequest.cs` |
| `ListCampaignsResponse` | `src/AmazonConnect/Models/ListCampaignsResponse.cs` |
| `ListCampaigns1Error` | `src/AmazonConnect/Errors/ListCampaigns1Error.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### ListCaseRules

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListCaseRules(ListCaseRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListCaseRulesResponse`
- **Result**: `Task<ApiResult<ListCaseRulesResponse, ListCaseRulesError>> ListCaseRulesAsResult(ListCaseRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCaseRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCaseRulesRequest` | `src/AmazonConnect/Requests/Operations/ListCaseRulesRequest.cs` |
| `ListCaseRulesResponse` | `src/AmazonConnect/Models/ListCaseRulesResponse.cs` |
| `ListCaseRulesError` | `src/AmazonConnect/Errors/ListCaseRulesError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### ListCasesForContact

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListCasesForContact(ListCasesForContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Returns**: `ListCasesForContactResponse`
- **Result**: `Task<ApiResult<ListCasesForContactResponse, ListCasesForContactError>> ListCasesForContactAsResult(ListCasesForContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCasesForContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCasesForContactRequest` | `src/AmazonConnect/Requests/Operations/ListCasesForContactRequest.cs` |
| `DomainsListCasesForContactRequest` | `src/AmazonConnect/Models/DomainsListCasesForContactRequest.cs` |
| `ListCasesForContactResponse` | `src/AmazonConnect/Models/ListCasesForContactResponse.cs` |
| `ListCasesForContactError` | `src/AmazonConnect/Errors/ListCasesForContactError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### ListChildHoursOfOperations

- **Auth**: `options.Sigv4`
- **Signature**: `ListChildHoursOfOperations(ListChildHoursOfOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `HoursOfOperationId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListChildHoursOfOperationsResponse`
- **Result**: `Task<ApiResult<ListChildHoursOfOperationsResponse, ListChildHoursOfOperationsError>> ListChildHoursOfOperationsAsResult(ListChildHoursOfOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListChildHoursOfOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListChildHoursOfOperationsRequest` | `src/AmazonConnect/Requests/Operations/ListChildHoursOfOperationsRequest.cs` |
| `ListChildHoursOfOperationsResponse` | `src/AmazonConnect/Models/ListChildHoursOfOperationsResponse.cs` |
| `ListChildHoursOfOperationsError` | `src/AmazonConnect/Errors/ListChildHoursOfOperationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListContactFlowAliases

- **Auth**: `options.Sigv4`
- **Signature**: `ListContactFlowAliases(ListContactFlowAliasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListContactFlowAliasesResponse`
- **Result**: `Task<ApiResult<ListContactFlowAliasesResponse, ListContactFlowAliasesError>> ListContactFlowAliasesAsResult(ListContactFlowAliasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListContactFlowAliasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactFlowAliasesRequest` | `src/AmazonConnect/Requests/Operations/ListContactFlowAliasesRequest.cs` |
| `ListContactFlowAliasesResponse` | `src/AmazonConnect/Models/ListContactFlowAliasesResponse.cs` |
| `ListContactFlowAliasesError` | `src/AmazonConnect/Errors/ListContactFlowAliasesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListContactFlowModuleAliases

- **Auth**: `options.Sigv4`
- **Signature**: `ListContactFlowModuleAliases(ListContactFlowModuleAliasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactFlowModuleId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListContactFlowModuleAliasesResponse`
- **Result**: `Task<ApiResult<ListContactFlowModuleAliasesResponse, ListContactFlowModuleAliasesError>> ListContactFlowModuleAliasesAsResult(ListContactFlowModuleAliasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListContactFlowModuleAliasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactFlowModuleAliasesRequest` | `src/AmazonConnect/Requests/Operations/ListContactFlowModuleAliasesRequest.cs` |
| `ListContactFlowModuleAliasesResponse` | `src/AmazonConnect/Models/ListContactFlowModuleAliasesResponse.cs` |
| `ListContactFlowModuleAliasesError` | `src/AmazonConnect/Errors/ListContactFlowModuleAliasesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListContactFlowModules

- **Auth**: `options.Sigv4`
- **Signature**: `ListContactFlowModules(ListContactFlowModulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `state` ← `State`
- **Returns**: `ListContactFlowModulesResponse`
- **Result**: `Task<ApiResult<ListContactFlowModulesResponse, ListContactFlowModulesError>> ListContactFlowModulesAsResult(ListContactFlowModulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListContactFlowModulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactFlowModulesRequest` | `src/AmazonConnect/Requests/Operations/ListContactFlowModulesRequest.cs` |
| `StateListContactFlowModules` | `src/AmazonConnect/Models/Enums/StateListContactFlowModules.cs` |
| `ListContactFlowModulesResponse` | `src/AmazonConnect/Models/ListContactFlowModulesResponse.cs` |
| `ListContactFlowModulesError` | `src/AmazonConnect/Errors/ListContactFlowModulesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListDefaultVocabularies

- **Auth**: `options.Sigv4`
- **Signature**: `ListDefaultVocabularies(ListDefaultVocabulariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `ListDefaultVocabulariesResponse`
- **Result**: `Task<ApiResult<ListDefaultVocabulariesResponse, ListDefaultVocabulariesError>> ListDefaultVocabulariesAsResult(ListDefaultVocabulariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDefaultVocabulariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDefaultVocabulariesRequest` | `src/AmazonConnect/Requests/Operations/ListDefaultVocabulariesRequest.cs` |
| `DefaultVocabularySummaryRequest` | `src/AmazonConnect/Models/DefaultVocabularySummaryRequest.cs` |
| `ListDefaultVocabulariesResponse` | `src/AmazonConnect/Models/ListDefaultVocabulariesResponse.cs` |
| `ListDefaultVocabulariesError` | `src/AmazonConnect/Errors/ListDefaultVocabulariesError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListEntitySecurityProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `ListEntitySecurityProfiles(ListEntitySecurityProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `ListEntitySecurityProfilesResponse`
- **Result**: `Task<ApiResult<ListEntitySecurityProfilesResponse, ListEntitySecurityProfilesError>> ListEntitySecurityProfilesAsResult(ListEntitySecurityProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEntitySecurityProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEntitySecurityProfilesRequest` | `src/AmazonConnect/Requests/Operations/ListEntitySecurityProfilesRequest.cs` |
| `EntitySecurityProfilesSummaryRequest` | `src/AmazonConnect/Models/EntitySecurityProfilesSummaryRequest.cs` |
| `ListEntitySecurityProfilesResponse` | `src/AmazonConnect/Models/ListEntitySecurityProfilesResponse.cs` |
| `ListEntitySecurityProfilesError` | `src/AmazonConnect/Errors/ListEntitySecurityProfilesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListEvaluationFormAiVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListEvaluationFormAiVersions(ListEvaluationFormAiVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactInteractionType`
- **Query params (wire ← C#)**: `contactInteractionType` ← `ContactInteractionType`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListEvaluationFormAiVersionsResponse`
- **Result**: `Task<ApiResult<ListEvaluationFormAiVersionsResponse, ListEvaluationFormAiVersionsError>> ListEvaluationFormAiVersionsAsResult(ListEvaluationFormAiVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEvaluationFormAiVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEvaluationFormAiVersionsRequest` | `src/AmazonConnect/Requests/Operations/ListEvaluationFormAiVersionsRequest.cs` |
| `ContactInteractionTypeListEvaluationFormAiVersions` | `src/AmazonConnect/Models/Enums/ContactInteractionTypeListEvaluationFormAiVersions.cs` |
| `ListEvaluationFormAiVersionsResponse` | `src/AmazonConnect/Models/ListEvaluationFormAiVersionsResponse.cs` |
| `ListEvaluationFormAiVersionsError` | `src/AmazonConnect/Errors/ListEvaluationFormAiVersionsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListFieldOptions

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListFieldOptions(ListFieldOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`, `FieldId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `values` ← `Values`
- **Returns**: `ListFieldOptionsResponse`
- **Result**: `Task<ApiResult<ListFieldOptionsResponse, ListFieldOptionsError>> ListFieldOptionsAsResult(ListFieldOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFieldOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFieldOptionsRequest` | `src/AmazonConnect/Requests/Operations/ListFieldOptionsRequest.cs` |
| `ListFieldOptionsResponse` | `src/AmazonConnect/Models/ListFieldOptionsResponse.cs` |
| `ListFieldOptionsError` | `src/AmazonConnect/Errors/ListFieldOptionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### ListFields

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListFields(ListFieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListFieldsResponse`
- **Result**: `Task<ApiResult<ListFieldsResponse, ListFieldsError>> ListFieldsAsResult(ListFieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFieldsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFieldsRequest` | `src/AmazonConnect/Requests/Operations/ListFieldsRequest.cs` |
| `ListFieldsResponse` | `src/AmazonConnect/Models/ListFieldsResponse.cs` |
| `ListFieldsError` | `src/AmazonConnect/Errors/ListFieldsError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### ListFlowAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListFlowAssociations(ListFlowAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `ResourceType` ← `ResourceType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListFlowAssociationsResponse`
- **Result**: `Task<ApiResult<ListFlowAssociationsResponse, ListFlowAssociationsError>> ListFlowAssociationsAsResult(ListFlowAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFlowAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFlowAssociationsRequest` | `src/AmazonConnect/Requests/Operations/ListFlowAssociationsRequest.cs` |
| `ResourceTypeListFlowAssociations` | `src/AmazonConnect/Models/Enums/ResourceTypeListFlowAssociations.cs` |
| `ListFlowAssociationsResponse` | `src/AmazonConnect/Models/ListFlowAssociationsResponse.cs` |
| `ListFlowAssociationsError` | `src/AmazonConnect/Errors/ListFlowAssociationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListInstanceStorageConfigs

- **Auth**: `options.Sigv4`
- **Signature**: `ListInstanceStorageConfigs(ListInstanceStorageConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListInstanceStorageConfigsResponse`
- **Result**: `Task<ApiResult<ListInstanceStorageConfigsResponse, ListInstanceStorageConfigsError>> ListInstanceStorageConfigsAsResult(ListInstanceStorageConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstanceStorageConfigsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstanceStorageConfigsRequest` | `src/AmazonConnect/Requests/Operations/ListInstanceStorageConfigsRequest.cs` |
| `ResourceTypeListInstanceStorageConfigs` | `src/AmazonConnect/Models/Enums/ResourceTypeListInstanceStorageConfigs.cs` |
| `ListInstanceStorageConfigsResponse` | `src/AmazonConnect/Models/ListInstanceStorageConfigsResponse.cs` |
| `ListInstanceStorageConfigsError` | `src/AmazonConnect/Errors/ListInstanceStorageConfigsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListLambdaFunctions

- **Auth**: `options.Sigv4`
- **Signature**: `ListLambdaFunctions(ListLambdaFunctionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListLambdaFunctionsResponse`
- **Result**: `Task<ApiResult<ListLambdaFunctionsResponse, ListLambdaFunctionsError>> ListLambdaFunctionsAsResult(ListLambdaFunctionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLambdaFunctionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLambdaFunctionsRequest` | `src/AmazonConnect/Requests/Operations/ListLambdaFunctionsRequest.cs` |
| `ListLambdaFunctionsResponse` | `src/AmazonConnect/Models/ListLambdaFunctionsResponse.cs` |
| `ListLambdaFunctionsError` | `src/AmazonConnect/Errors/ListLambdaFunctionsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListLayouts

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListLayouts(ListLayoutsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListLayoutsResponse`
- **Result**: `Task<ApiResult<ListLayoutsResponse, ListLayoutsError>> ListLayoutsAsResult(ListLayoutsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLayoutsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLayoutsRequest` | `src/AmazonConnect/Requests/Operations/ListLayoutsRequest.cs` |
| `ListLayoutsResponse` | `src/AmazonConnect/Models/ListLayoutsResponse.cs` |
| `ListLayoutsError` | `src/AmazonConnect/Errors/ListLayoutsError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### ListLexBots

- **Auth**: `options.Sigv4`
- **Signature**: `ListLexBots(ListLexBotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListLexBotsResponse`
- **Result**: `Task<ApiResult<ListLexBotsResponse, ListLexBotsError>> ListLexBotsAsResult(ListLexBotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLexBotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLexBotsRequest` | `src/AmazonConnect/Requests/Operations/ListLexBotsRequest.cs` |
| `ListLexBotsResponse` | `src/AmazonConnect/Models/ListLexBotsResponse.cs` |
| `ListLexBotsError` | `src/AmazonConnect/Errors/ListLexBotsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListPhoneNumbers

- **Auth**: `options.Sigv4`
- **Signature**: `ListPhoneNumbers(ListPhoneNumbersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `phoneNumberTypes` ← `PhoneNumberTypes`, `phoneNumberCountryCodes` ← `PhoneNumberCountryCodes`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListPhoneNumbersResponse`
- **Result**: `Task<ApiResult<ListPhoneNumbersResponse, ListPhoneNumbersError>> ListPhoneNumbersAsResult(ListPhoneNumbersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPhoneNumbersError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPhoneNumbersRequest` | `src/AmazonConnect/Requests/Operations/ListPhoneNumbersRequest.cs` |
| `PhoneNumberTypeListPhoneNumbers` | `src/AmazonConnect/Models/Enums/PhoneNumberTypeListPhoneNumbers.cs` |
| `PhoneNumberCountryCodeListPhoneNumbers` | `src/AmazonConnect/Models/Enums/PhoneNumberCountryCodeListPhoneNumbers.cs` |
| `ListPhoneNumbersResponse` | `src/AmazonConnect/Models/ListPhoneNumbersResponse.cs` |
| `ListPhoneNumbersError` | `src/AmazonConnect/Errors/ListPhoneNumbersError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListPrompts

- **Auth**: `options.Sigv4`
- **Signature**: `ListPrompts(ListPromptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListPromptsResponse`
- **Result**: `Task<ApiResult<ListPromptsResponse, ListPromptsError>> ListPromptsAsResult(ListPromptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPromptsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPromptsRequest` | `src/AmazonConnect/Requests/Operations/ListPromptsRequest.cs` |
| `ListPromptsResponse` | `src/AmazonConnect/Models/ListPromptsResponse.cs` |
| `ListPromptsError` | `src/AmazonConnect/Errors/ListPromptsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListQueues

- **Auth**: `options.Sigv4`
- **Signature**: `ListQueues(ListQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `queueTypes` ← `QueueTypes`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListQueuesResponse`
- **Result**: `Task<ApiResult<ListQueuesResponse, ListQueuesError>> ListQueuesAsResult(ListQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListQueuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQueuesRequest` | `src/AmazonConnect/Requests/Operations/ListQueuesRequest.cs` |
| `QueueTypeListQueues` | `src/AmazonConnect/Models/Enums/QueueTypeListQueues.cs` |
| `ListQueuesResponse` | `src/AmazonConnect/Models/ListQueuesResponse.cs` |
| `ListQueuesError` | `src/AmazonConnect/Errors/ListQueuesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListRealtimeContactAnalysisSegments

- **Server group**: `TertiaryAmazonConnectServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRealtimeContactAnalysisSegments(ListRealtimeContactAnalysisSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListRealtimeContactAnalysisSegmentsResponse`
- **Result**: `Task<ApiResult<ListRealtimeContactAnalysisSegmentsResponse, ListRealtimeContactAnalysisSegmentsError>> ListRealtimeContactAnalysisSegmentsAsResult(ListRealtimeContactAnalysisSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRealtimeContactAnalysisSegmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactLensInvalidRequestException([NotNullWhen(true)] out ContactLensInvalidRequestException? value)` [400] · `TryGetContactLensAccessDeniedException([NotNullWhen(true)] out ContactLensAccessDeniedException? value)` [403] · `TryGetContactLensResourceNotFoundException([NotNullWhen(true)] out ContactLensResourceNotFoundException? value)` [404] · `TryGetContactLensThrottlingException([NotNullWhen(true)] out ContactLensThrottlingException? value)` [429] · `TryGetContactLensInternalServiceException([NotNullWhen(true)] out ContactLensInternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRealtimeContactAnalysisSegmentsRequest` | `src/AmazonConnect/Requests/Operations/ListRealtimeContactAnalysisSegmentsRequest.cs` |
| `RealtimeContactAnalysisAnalysisSegmentsRequest` | `src/AmazonConnect/Models/RealtimeContactAnalysisAnalysisSegmentsRequest.cs` |
| `ListRealtimeContactAnalysisSegmentsResponse` | `src/AmazonConnect/Models/ListRealtimeContactAnalysisSegmentsResponse.cs` |
| `ListRealtimeContactAnalysisSegmentsError` | `src/AmazonConnect/Errors/ListRealtimeContactAnalysisSegmentsError.cs` |
| `ContactLensInvalidRequestException` | `src/AmazonConnect/Models/ContactLensInvalidRequestException.cs` |
| `ContactLensAccessDeniedException` | `src/AmazonConnect/Models/ContactLensAccessDeniedException.cs` |
| `ContactLensResourceNotFoundException` | `src/AmazonConnect/Models/ContactLensResourceNotFoundException.cs` |
| `ContactLensThrottlingException` | `src/AmazonConnect/Models/ContactLensThrottlingException.cs` |
| `ContactLensInternalServiceException` | `src/AmazonConnect/Models/ContactLensInternalServiceException.cs` |

### ListRecommenderRecipes

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRecommenderRecipes(ListRecommenderRecipesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `max-results` ← `MaxResults`, `next-token` ← `NextToken`
- **Returns**: `ListRecommenderRecipesResponse`
- **Result**: `Task<ApiResult<ListRecommenderRecipesResponse, ListRecommenderRecipesError>> ListRecommenderRecipesAsResult(ListRecommenderRecipesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRecommenderRecipesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRecommenderRecipesRequest` | `src/AmazonConnect/Requests/Operations/ListRecommenderRecipesRequest.cs` |
| `ListRecommenderRecipesResponse` | `src/AmazonConnect/Models/ListRecommenderRecipesResponse.cs` |
| `ListRecommenderRecipesError` | `src/AmazonConnect/Errors/ListRecommenderRecipesError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListReplicationFindings

- **Auth**: `options.Sigv4`
- **Signature**: `ListReplicationFindings(ListReplicationFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListReplicationFindingsResponse`
- **Result**: `Task<ApiResult<ListReplicationFindingsResponse, ListReplicationFindingsError>> ListReplicationFindingsAsResult(ListReplicationFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReplicationFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReplicationFindingsRequest` | `src/AmazonConnect/Requests/Operations/ListReplicationFindingsRequest.cs` |
| `ListReplicationFindingsResponse` | `src/AmazonConnect/Models/ListReplicationFindingsResponse.cs` |
| `ListReplicationFindingsError` | `src/AmazonConnect/Errors/ListReplicationFindingsError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListRoutingProfileManualAssignmentQueues

- **Auth**: `options.Sigv4`
- **Signature**: `ListRoutingProfileManualAssignmentQueues(ListRoutingProfileManualAssignmentQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `RoutingProfileId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListRoutingProfileManualAssignmentQueuesResponse`
- **Result**: `Task<ApiResult<ListRoutingProfileManualAssignmentQueuesResponse, ListRoutingProfileManualAssignmentQueuesError>> ListRoutingProfileManualAssignmentQueuesAsResult(ListRoutingProfileManualAssignmentQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRoutingProfileManualAssignmentQueuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRoutingProfileManualAssignmentQueuesRequest` | `src/AmazonConnect/Requests/Operations/ListRoutingProfileManualAssignmentQueuesRequest.cs` |
| `ListRoutingProfileManualAssignmentQueuesResponse` | `src/AmazonConnect/Models/ListRoutingProfileManualAssignmentQueuesResponse.cs` |
| `ListRoutingProfileManualAssignmentQueuesError` | `src/AmazonConnect/Errors/ListRoutingProfileManualAssignmentQueuesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListRoutingProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `ListRoutingProfiles(ListRoutingProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListRoutingProfilesResponse`
- **Result**: `Task<ApiResult<ListRoutingProfilesResponse, ListRoutingProfilesError>> ListRoutingProfilesAsResult(ListRoutingProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRoutingProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRoutingProfilesRequest` | `src/AmazonConnect/Requests/Operations/ListRoutingProfilesRequest.cs` |
| `ListRoutingProfilesResponse` | `src/AmazonConnect/Models/ListRoutingProfilesResponse.cs` |
| `ListRoutingProfilesError` | `src/AmazonConnect/Errors/ListRoutingProfilesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListSecurityKeys

- **Auth**: `options.Sigv4`
- **Signature**: `ListSecurityKeys(ListSecurityKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListSecurityKeysResponse`
- **Result**: `Task<ApiResult<ListSecurityKeysResponse, ListSecurityKeysError>> ListSecurityKeysAsResult(ListSecurityKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSecurityKeysError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityKeysRequest` | `src/AmazonConnect/Requests/Operations/ListSecurityKeysRequest.cs` |
| `ListSecurityKeysResponse` | `src/AmazonConnect/Models/ListSecurityKeysResponse.cs` |
| `ListSecurityKeysError` | `src/AmazonConnect/Errors/ListSecurityKeysError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListSecurityProfileAiAgents

- **Auth**: `options.Sigv4`
- **Signature**: `ListSecurityProfileAiAgents(ListSecurityProfileAiAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileId`, `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListSecurityProfileAiAgentsResponse`
- **Result**: `Task<ApiResult<ListSecurityProfileAiAgentsResponse, ListSecurityProfileAiAgentsError>> ListSecurityProfileAiAgentsAsResult(ListSecurityProfileAiAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSecurityProfileAiAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityProfileAiAgentsRequest` | `src/AmazonConnect/Requests/Operations/ListSecurityProfileAiAgentsRequest.cs` |
| `ListSecurityProfileAiAgentsResponse` | `src/AmazonConnect/Models/ListSecurityProfileAiAgentsResponse.cs` |
| `ListSecurityProfileAiAgentsError` | `src/AmazonConnect/Errors/ListSecurityProfileAiAgentsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListSecurityProfileApplications

- **Auth**: `options.Sigv4`
- **Signature**: `ListSecurityProfileApplications(ListSecurityProfileApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileId`, `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListSecurityProfileApplicationsResponse`
- **Result**: `Task<ApiResult<ListSecurityProfileApplicationsResponse, ListSecurityProfileApplicationsError>> ListSecurityProfileApplicationsAsResult(ListSecurityProfileApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSecurityProfileApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityProfileApplicationsRequest` | `src/AmazonConnect/Requests/Operations/ListSecurityProfileApplicationsRequest.cs` |
| `ListSecurityProfileApplicationsResponse` | `src/AmazonConnect/Models/ListSecurityProfileApplicationsResponse.cs` |
| `ListSecurityProfileApplicationsError` | `src/AmazonConnect/Errors/ListSecurityProfileApplicationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListSecurityProfileFlowModules

- **Auth**: `options.Sigv4`
- **Signature**: `ListSecurityProfileFlowModules(ListSecurityProfileFlowModulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileId`, `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListSecurityProfileFlowModulesResponse`
- **Result**: `Task<ApiResult<ListSecurityProfileFlowModulesResponse, ListSecurityProfileFlowModulesError>> ListSecurityProfileFlowModulesAsResult(ListSecurityProfileFlowModulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSecurityProfileFlowModulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityProfileFlowModulesRequest` | `src/AmazonConnect/Requests/Operations/ListSecurityProfileFlowModulesRequest.cs` |
| `ListSecurityProfileFlowModulesResponse` | `src/AmazonConnect/Models/ListSecurityProfileFlowModulesResponse.cs` |
| `ListSecurityProfileFlowModulesError` | `src/AmazonConnect/Errors/ListSecurityProfileFlowModulesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListSecurityProfilePermissions

- **Auth**: `options.Sigv4`
- **Signature**: `ListSecurityProfilePermissions(ListSecurityProfilePermissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileId`, `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListSecurityProfilePermissionsResponse`
- **Result**: `Task<ApiResult<ListSecurityProfilePermissionsResponse, ListSecurityProfilePermissionsError>> ListSecurityProfilePermissionsAsResult(ListSecurityProfilePermissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSecurityProfilePermissionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityProfilePermissionsRequest` | `src/AmazonConnect/Requests/Operations/ListSecurityProfilePermissionsRequest.cs` |
| `ListSecurityProfilePermissionsResponse` | `src/AmazonConnect/Models/ListSecurityProfilePermissionsResponse.cs` |
| `ListSecurityProfilePermissionsError` | `src/AmazonConnect/Errors/ListSecurityProfilePermissionsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListSecurityProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `ListSecurityProfiles(ListSecurityProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListSecurityProfilesResponse`
- **Result**: `Task<ApiResult<ListSecurityProfilesResponse, ListSecurityProfilesError>> ListSecurityProfilesAsResult(ListSecurityProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSecurityProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityProfilesRequest` | `src/AmazonConnect/Requests/Operations/ListSecurityProfilesRequest.cs` |
| `ListSecurityProfilesResponse` | `src/AmazonConnect/Models/ListSecurityProfilesResponse.cs` |
| `ListSecurityProfilesError` | `src/AmazonConnect/Errors/ListSecurityProfilesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListSegmentSubscriptionEvents

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSegmentSubscriptionEvents(ListSegmentSubscriptionEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `SegmentDefinitionName`
- **Query params (wire ← C#)**: `max-results` ← `MaxResults`, `next-token` ← `NextToken`
- **Returns**: `ListSegmentSubscriptionEventsResponse`
- **Result**: `Task<ApiResult<ListSegmentSubscriptionEventsResponse, ListSegmentSubscriptionEventsError>> ListSegmentSubscriptionEventsAsResult(ListSegmentSubscriptionEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSegmentSubscriptionEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSegmentSubscriptionEventsRequest` | `src/AmazonConnect/Requests/Operations/ListSegmentSubscriptionEventsRequest.cs` |
| `ListSegmentSubscriptionEventsResponse` | `src/AmazonConnect/Models/ListSegmentSubscriptionEventsResponse.cs` |
| `ListSegmentSubscriptionEventsError` | `src/AmazonConnect/Errors/ListSegmentSubscriptionEventsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListTemplates

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTemplates(ListTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `status` ← `Status`
- **Returns**: `ListTemplatesResponse`
- **Result**: `Task<ApiResult<ListTemplatesResponse, ListTemplatesError>> ListTemplatesAsResult(ListTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTemplatesRequest` | `src/AmazonConnect/Requests/Operations/ListTemplatesRequest.cs` |
| `ListTemplatesResponse` | `src/AmazonConnect/Models/ListTemplatesResponse.cs` |
| `ListTemplatesError` | `src/AmazonConnect/Errors/ListTemplatesError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### ListTestCaseExecutionRecords

- **Auth**: `options.Sigv4`
- **Signature**: `ListTestCaseExecutionRecords(ListTestCaseExecutionRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `TestCaseId`, `TestCaseExecutionId`
- **Query params (wire ← C#)**: `status` ← `Status`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListTestCaseExecutionRecordsResponse`
- **Result**: `Task<ApiResult<ListTestCaseExecutionRecordsResponse, ListTestCaseExecutionRecordsError>> ListTestCaseExecutionRecordsAsResult(ListTestCaseExecutionRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTestCaseExecutionRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTestCaseExecutionRecordsRequest` | `src/AmazonConnect/Requests/Operations/ListTestCaseExecutionRecordsRequest.cs` |
| `StatusInitiated` | `src/AmazonConnect/Models/Enums/StatusInitiated.cs` |
| `ListTestCaseExecutionRecordsResponse` | `src/AmazonConnect/Models/ListTestCaseExecutionRecordsResponse.cs` |
| `ListTestCaseExecutionRecordsError` | `src/AmazonConnect/Errors/ListTestCaseExecutionRecordsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListTestCaseExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListTestCaseExecutions(ListTestCaseExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `testCaseId` ← `TestCaseId`, `testCaseName` ← `TestCaseName`, `startTime` ← `StartTime`, `endTime` ← `EndTime`, `status` ← `Status`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListTestCaseExecutionsResponse`
- **Result**: `Task<ApiResult<ListTestCaseExecutionsResponse, ListTestCaseExecutionsError>> ListTestCaseExecutionsAsResult(ListTestCaseExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTestCaseExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTestCaseExecutionsRequest` | `src/AmazonConnect/Requests/Operations/ListTestCaseExecutionsRequest.cs` |
| `StatusInitiated` | `src/AmazonConnect/Models/Enums/StatusInitiated.cs` |
| `ListTestCaseExecutionsResponse` | `src/AmazonConnect/Models/ListTestCaseExecutionsResponse.cs` |
| `ListTestCaseExecutionsError` | `src/AmazonConnect/Errors/ListTestCaseExecutionsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListTestCases

- **Auth**: `options.Sigv4`
- **Signature**: `ListTestCases(ListTestCasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListTestCasesResponse`
- **Result**: `Task<ApiResult<ListTestCasesResponse, ListTestCasesError>> ListTestCasesAsResult(ListTestCasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTestCasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTestCasesRequest` | `src/AmazonConnect/Requests/Operations/ListTestCasesRequest.cs` |
| `ListTestCasesResponse` | `src/AmazonConnect/Models/ListTestCasesResponse.cs` |
| `ListTestCasesError` | `src/AmazonConnect/Errors/ListTestCasesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListTrafficDistributionGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListTrafficDistributionGroups(ListTrafficDistributionGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `instanceId` ← `InstanceId`
- **Returns**: `ListTrafficDistributionGroupsResponse`
- **Result**: `Task<ApiResult<ListTrafficDistributionGroupsResponse, ListTrafficDistributionGroupsError>> ListTrafficDistributionGroupsAsResult(ListTrafficDistributionGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTrafficDistributionGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTrafficDistributionGroupsRequest` | `src/AmazonConnect/Requests/Operations/ListTrafficDistributionGroupsRequest.cs` |
| `ListTrafficDistributionGroupsResponse` | `src/AmazonConnect/Models/ListTrafficDistributionGroupsResponse.cs` |
| `ListTrafficDistributionGroupsError` | `src/AmazonConnect/Errors/ListTrafficDistributionGroupsError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListUserHierarchyGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListUserHierarchyGroups(ListUserHierarchyGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListUserHierarchyGroupsResponse`
- **Result**: `Task<ApiResult<ListUserHierarchyGroupsResponse, ListUserHierarchyGroupsError>> ListUserHierarchyGroupsAsResult(ListUserHierarchyGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListUserHierarchyGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUserHierarchyGroupsRequest` | `src/AmazonConnect/Requests/Operations/ListUserHierarchyGroupsRequest.cs` |
| `ListUserHierarchyGroupsResponse` | `src/AmazonConnect/Models/ListUserHierarchyGroupsResponse.cs` |
| `ListUserHierarchyGroupsError` | `src/AmazonConnect/Errors/ListUserHierarchyGroupsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListUserProficiencies

- **Auth**: `options.Sigv4`
- **Signature**: `ListUserProficiencies(ListUserProficienciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `UserId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListUserProficienciesResponse`
- **Result**: `Task<ApiResult<ListUserProficienciesResponse, ListUserProficienciesError>> ListUserProficienciesAsResult(ListUserProficienciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListUserProficienciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUserProficienciesRequest` | `src/AmazonConnect/Requests/Operations/ListUserProficienciesRequest.cs` |
| `ListUserProficienciesResponse` | `src/AmazonConnect/Models/ListUserProficienciesResponse.cs` |
| `ListUserProficienciesError` | `src/AmazonConnect/Errors/ListUserProficienciesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListUsers

- **Auth**: `options.Sigv4`
- **Signature**: `ListUsers(ListUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListUsersResponse`
- **Result**: `Task<ApiResult<ListUsersResponse, ListUsersError>> ListUsersAsResult(ListUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUsersRequest` | `src/AmazonConnect/Requests/Operations/ListUsersRequest.cs` |
| `ListUsersResponse` | `src/AmazonConnect/Models/ListUsersResponse.cs` |
| `ListUsersError` | `src/AmazonConnect/Errors/ListUsersError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### OptOutSpeaker

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `OptOutSpeaker(OptOutSpeakerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, OptOutSpeakerError>> OptOutSpeakerAsResult(OptOutSpeakerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<OptOutSpeakerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OptOutSpeakerOperationRequest` | `src/AmazonConnect/Requests/Operations/OptOutSpeakerOperationRequest.cs` |
| `XAmzTargetOptOutSpeaker` | `src/AmazonConnect/Models/Enums/XAmzTargetOptOutSpeaker.cs` |
| `OptOutSpeakerError` | `src/AmazonConnect/Errors/OptOutSpeakerError.cs` |

### PauseCampaign

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PauseCampaign(PauseCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, PauseCampaignError>> PauseCampaignAsResult(PauseCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PauseCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PauseCampaignRequest` | `src/AmazonConnect/Requests/Operations/PauseCampaignRequest.cs` |
| `PauseCampaignError` | `src/AmazonConnect/Errors/PauseCampaignError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### PauseCampaign1

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PauseCampaign1(PauseCampaign1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, PauseCampaign1Error>> PauseCampaign1AsResult(PauseCampaign1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PauseCampaign1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PauseCampaign1Request` | `src/AmazonConnect/Requests/Operations/PauseCampaign1Request.cs` |
| `PauseCampaign1Error` | `src/AmazonConnect/Errors/PauseCampaign1Error.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### PutCaseEventConfiguration

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutCaseEventConfiguration(PutCaseEventConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PutCaseEventConfigurationError>> PutCaseEventConfigurationAsResult(PutCaseEventConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutCaseEventConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutCaseEventConfigurationRequest` | `src/AmazonConnect/Requests/Operations/PutCaseEventConfigurationRequest.cs` |
| `GetCaseEventConfigurationResponse` | `src/AmazonConnect/Models/GetCaseEventConfigurationResponse.cs` |
| `PutCaseEventConfigurationError` | `src/AmazonConnect/Errors/PutCaseEventConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### PutDialRequestBatch

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutDialRequestBatch(PutDialRequestBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `PutDialRequestBatchResponse`
- **Result**: `Task<ApiResult<PutDialRequestBatchResponse, PutDialRequestBatchError>> PutDialRequestBatchAsResult(PutDialRequestBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutDialRequestBatchError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDialRequestBatchRequest` | `src/AmazonConnect/Requests/Operations/PutDialRequestBatchRequest.cs` |
| `CampaignsDialRequestsRequest` | `src/AmazonConnect/Models/CampaignsDialRequestsRequest.cs` |
| `PutDialRequestBatchResponse` | `src/AmazonConnect/Models/PutDialRequestBatchResponse.cs` |
| `PutDialRequestBatchError` | `src/AmazonConnect/Errors/PutDialRequestBatchError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### PutOutboundRequestBatch

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutOutboundRequestBatch(PutOutboundRequestBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `PutOutboundRequestBatchResponse`
- **Result**: `Task<ApiResult<PutOutboundRequestBatchResponse, PutOutboundRequestBatchError>> PutOutboundRequestBatchAsResult(PutOutboundRequestBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutOutboundRequestBatchError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutOutboundRequestBatchRequest` | `src/AmazonConnect/Requests/Operations/PutOutboundRequestBatchRequest.cs` |
| `V2CampaignsOutboundRequestsRequest` | `src/AmazonConnect/Models/V2CampaignsOutboundRequestsRequest.cs` |
| `PutOutboundRequestBatchResponse` | `src/AmazonConnect/Models/PutOutboundRequestBatchResponse.cs` |
| `PutOutboundRequestBatchError` | `src/AmazonConnect/Errors/PutOutboundRequestBatchError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### PutProfileOutboundRequestBatch

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutProfileOutboundRequestBatch(PutProfileOutboundRequestBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `PutProfileOutboundRequestBatchResponse`
- **Result**: `Task<ApiResult<PutProfileOutboundRequestBatchResponse, PutProfileOutboundRequestBatchError>> PutProfileOutboundRequestBatchAsResult(PutProfileOutboundRequestBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutProfileOutboundRequestBatchError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutProfileOutboundRequestBatchRequest` | `src/AmazonConnect/Requests/Operations/PutProfileOutboundRequestBatchRequest.cs` |
| `V2CampaignsProfileOutboundRequestsRequest` | `src/AmazonConnect/Models/V2CampaignsProfileOutboundRequestsRequest.cs` |
| `PutProfileOutboundRequestBatchResponse` | `src/AmazonConnect/Models/PutProfileOutboundRequestBatchResponse.cs` |
| `PutProfileOutboundRequestBatchError` | `src/AmazonConnect/Errors/PutProfileOutboundRequestBatchError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### ReplicateInstance

- **Auth**: `options.Sigv4`
- **Signature**: `ReplicateInstance(ReplicateInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `ReplicateInstanceResponse`
- **Result**: `Task<ApiResult<ReplicateInstanceResponse, ReplicateInstanceError>> ReplicateInstanceAsResult(ReplicateInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReplicateInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReplicateInstanceRequest` | `src/AmazonConnect/Requests/Operations/ReplicateInstanceRequest.cs` |
| `InstanceReplicateRequest` | `src/AmazonConnect/Models/InstanceReplicateRequest.cs` |
| `ReplicateInstanceResponse` | `src/AmazonConnect/Models/ReplicateInstanceResponse.cs` |
| `ReplicateInstanceError` | `src/AmazonConnect/Errors/ReplicateInstanceError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ResumeCampaign

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ResumeCampaign(ResumeCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, ResumeCampaignError>> ResumeCampaignAsResult(ResumeCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResumeCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResumeCampaignRequest` | `src/AmazonConnect/Requests/Operations/ResumeCampaignRequest.cs` |
| `ResumeCampaignError` | `src/AmazonConnect/Errors/ResumeCampaignError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### ResumeCampaign1

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ResumeCampaign1(ResumeCampaign1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, ResumeCampaign1Error>> ResumeCampaign1AsResult(ResumeCampaign1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResumeCampaign1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResumeCampaign1Request` | `src/AmazonConnect/Requests/Operations/ResumeCampaign1Request.cs` |
| `ResumeCampaign1Error` | `src/AmazonConnect/Errors/ResumeCampaign1Error.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### SearchAgentStatuses

- **Auth**: `options.Sigv4`
- **Signature**: `SearchAgentStatuses(SearchAgentStatusesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchAgentStatusesResponse`
- **Result**: `Task<ApiResult<SearchAgentStatusesResponse, SearchAgentStatusesError>> SearchAgentStatusesAsResult(SearchAgentStatusesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchAgentStatusesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchAgentStatusesOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchAgentStatusesOperationRequest.cs` |
| `SearchAgentStatusesRequest` | `src/AmazonConnect/Models/SearchAgentStatusesRequest.cs` |
| `SearchAgentStatusesResponse` | `src/AmazonConnect/Models/SearchAgentStatusesResponse.cs` |
| `SearchAgentStatusesError` | `src/AmazonConnect/Errors/SearchAgentStatusesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchAllRelatedItems

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SearchAllRelatedItems(SearchAllRelatedItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Returns**: `SearchAllRelatedItemsResponse`
- **Result**: `Task<ApiResult<SearchAllRelatedItemsResponse, SearchAllRelatedItemsError>> SearchAllRelatedItemsAsResult(SearchAllRelatedItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchAllRelatedItemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchAllRelatedItemsRequest` | `src/AmazonConnect/Requests/Operations/SearchAllRelatedItemsRequest.cs` |
| `DomainsRelatedItemsSearchRequest` | `src/AmazonConnect/Models/DomainsRelatedItemsSearchRequest.cs` |
| `SearchAllRelatedItemsResponse` | `src/AmazonConnect/Models/SearchAllRelatedItemsResponse.cs` |
| `SearchAllRelatedItemsError` | `src/AmazonConnect/Errors/SearchAllRelatedItemsError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### SearchCases

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SearchCases(SearchCasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Returns**: `SearchCasesResponse`
- **Result**: `Task<ApiResult<SearchCasesResponse, SearchCasesError>> SearchCasesAsResult(SearchCasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchCasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchCasesRequest` | `src/AmazonConnect/Requests/Operations/SearchCasesRequest.cs` |
| `DomainsCasesSearchRequest` | `src/AmazonConnect/Models/DomainsCasesSearchRequest.cs` |
| `SearchCasesResponse` | `src/AmazonConnect/Models/SearchCasesResponse.cs` |
| `SearchCasesError` | `src/AmazonConnect/Errors/SearchCasesError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### SearchContactEvaluations

- **Auth**: `options.Sigv4`
- **Signature**: `SearchContactEvaluations(SearchContactEvaluationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchContactEvaluationsResponse`
- **Result**: `Task<ApiResult<SearchContactEvaluationsResponse, SearchContactEvaluationsError>> SearchContactEvaluationsAsResult(SearchContactEvaluationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchContactEvaluationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchContactEvaluationsOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchContactEvaluationsOperationRequest.cs` |
| `SearchContactEvaluationsRequest` | `src/AmazonConnect/Models/SearchContactEvaluationsRequest.cs` |
| `SearchContactEvaluationsResponse` | `src/AmazonConnect/Models/SearchContactEvaluationsResponse.cs` |
| `SearchContactEvaluationsError` | `src/AmazonConnect/Errors/SearchContactEvaluationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchContactFlowModules

- **Auth**: `options.Sigv4`
- **Signature**: `SearchContactFlowModules(SearchContactFlowModulesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchContactFlowModulesResponse`
- **Result**: `Task<ApiResult<SearchContactFlowModulesResponse, SearchContactFlowModulesError>> SearchContactFlowModulesAsResult(SearchContactFlowModulesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchContactFlowModulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchContactFlowModulesOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchContactFlowModulesOperationRequest.cs` |
| `SearchContactFlowModulesRequest` | `src/AmazonConnect/Models/SearchContactFlowModulesRequest.cs` |
| `SearchContactFlowModulesResponse` | `src/AmazonConnect/Models/SearchContactFlowModulesResponse.cs` |
| `SearchContactFlowModulesError` | `src/AmazonConnect/Errors/SearchContactFlowModulesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchContactFlows

- **Auth**: `options.Sigv4`
- **Signature**: `SearchContactFlows(SearchContactFlowsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchContactFlowsResponse`
- **Result**: `Task<ApiResult<SearchContactFlowsResponse, SearchContactFlowsError>> SearchContactFlowsAsResult(SearchContactFlowsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchContactFlowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchContactFlowsOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchContactFlowsOperationRequest.cs` |
| `SearchContactFlowsRequest` | `src/AmazonConnect/Models/SearchContactFlowsRequest.cs` |
| `SearchContactFlowsResponse` | `src/AmazonConnect/Models/SearchContactFlowsResponse.cs` |
| `SearchContactFlowsError` | `src/AmazonConnect/Errors/SearchContactFlowsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchDataTables

- **Auth**: `options.Sigv4`
- **Signature**: `SearchDataTables(SearchDataTablesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchDataTablesResponse`
- **Result**: `Task<ApiResult<SearchDataTablesResponse, SearchDataTablesError>> SearchDataTablesAsResult(SearchDataTablesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchDataTablesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchDataTablesOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchDataTablesOperationRequest.cs` |
| `SearchDataTablesRequest` | `src/AmazonConnect/Models/SearchDataTablesRequest.cs` |
| `SearchDataTablesResponse` | `src/AmazonConnect/Models/SearchDataTablesResponse.cs` |
| `SearchDataTablesError` | `src/AmazonConnect/Errors/SearchDataTablesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchEmailAddresses

- **Auth**: `options.Sigv4`
- **Signature**: `SearchEmailAddresses(SearchEmailAddressesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchEmailAddressesResponse`
- **Result**: `Task<ApiResult<SearchEmailAddressesResponse, SearchEmailAddressesError>> SearchEmailAddressesAsResult(SearchEmailAddressesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchEmailAddressesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchEmailAddressesOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchEmailAddressesOperationRequest.cs` |
| `SearchEmailAddressesRequest` | `src/AmazonConnect/Models/SearchEmailAddressesRequest.cs` |
| `SearchEmailAddressesResponse` | `src/AmazonConnect/Models/SearchEmailAddressesResponse.cs` |
| `SearchEmailAddressesError` | `src/AmazonConnect/Errors/SearchEmailAddressesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchEvaluationForms

- **Auth**: `options.Sigv4`
- **Signature**: `SearchEvaluationForms(SearchEvaluationFormsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchEvaluationFormsResponse`
- **Result**: `Task<ApiResult<SearchEvaluationFormsResponse, SearchEvaluationFormsError>> SearchEvaluationFormsAsResult(SearchEvaluationFormsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchEvaluationFormsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchEvaluationFormsOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchEvaluationFormsOperationRequest.cs` |
| `SearchEvaluationFormsRequest` | `src/AmazonConnect/Models/SearchEvaluationFormsRequest.cs` |
| `SearchEvaluationFormsResponse` | `src/AmazonConnect/Models/SearchEvaluationFormsResponse.cs` |
| `SearchEvaluationFormsError` | `src/AmazonConnect/Errors/SearchEvaluationFormsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchHoursOfOperationOverrides

- **Auth**: `options.Sigv4`
- **Signature**: `SearchHoursOfOperationOverrides(SearchHoursOfOperationOverridesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchHoursOfOperationOverridesResponse`
- **Result**: `Task<ApiResult<SearchHoursOfOperationOverridesResponse, SearchHoursOfOperationOverridesError>> SearchHoursOfOperationOverridesAsResult(SearchHoursOfOperationOverridesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchHoursOfOperationOverridesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchHoursOfOperationOverridesOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchHoursOfOperationOverridesOperationRequest.cs` |
| `SearchHoursOfOperationOverridesRequest` | `src/AmazonConnect/Models/SearchHoursOfOperationOverridesRequest.cs` |
| `SearchHoursOfOperationOverridesResponse` | `src/AmazonConnect/Models/SearchHoursOfOperationOverridesResponse.cs` |
| `SearchHoursOfOperationOverridesError` | `src/AmazonConnect/Errors/SearchHoursOfOperationOverridesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchHoursOfOperations

- **Auth**: `options.Sigv4`
- **Signature**: `SearchHoursOfOperations(SearchHoursOfOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchHoursOfOperationsResponse`
- **Result**: `Task<ApiResult<SearchHoursOfOperationsResponse, SearchHoursOfOperationsError>> SearchHoursOfOperationsAsResult(SearchHoursOfOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchHoursOfOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchHoursOfOperationsOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchHoursOfOperationsOperationRequest.cs` |
| `SearchHoursOfOperationsRequest` | `src/AmazonConnect/Models/SearchHoursOfOperationsRequest.cs` |
| `SearchHoursOfOperationsResponse` | `src/AmazonConnect/Models/SearchHoursOfOperationsResponse.cs` |
| `SearchHoursOfOperationsError` | `src/AmazonConnect/Errors/SearchHoursOfOperationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchMetrics

- **Auth**: `options.Sigv4`
- **Signature**: `SearchMetrics(SearchMetricsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchMetricsResponse`
- **Result**: `Task<ApiResult<SearchMetricsResponse, SearchMetricsError>> SearchMetricsAsResult(SearchMetricsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchMetricsOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchMetricsOperationRequest.cs` |
| `SearchMetricsRequest` | `src/AmazonConnect/Models/SearchMetricsRequest.cs` |
| `SearchMetricsResponse` | `src/AmazonConnect/Models/SearchMetricsResponse.cs` |
| `SearchMetricsError` | `src/AmazonConnect/Errors/SearchMetricsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchNotifications

- **Auth**: `options.Sigv4`
- **Signature**: `SearchNotifications(SearchNotificationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchNotificationsResponse`
- **Result**: `Task<ApiResult<SearchNotificationsResponse, SearchNotificationsError>> SearchNotificationsAsResult(SearchNotificationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchNotificationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchNotificationsOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchNotificationsOperationRequest.cs` |
| `SearchNotificationsRequest` | `src/AmazonConnect/Models/SearchNotificationsRequest.cs` |
| `SearchNotificationsResponse` | `src/AmazonConnect/Models/SearchNotificationsResponse.cs` |
| `SearchNotificationsError` | `src/AmazonConnect/Errors/SearchNotificationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchPredefinedAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `SearchPredefinedAttributes(SearchPredefinedAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchPredefinedAttributesResponse`
- **Result**: `Task<ApiResult<SearchPredefinedAttributesResponse, SearchPredefinedAttributesError>> SearchPredefinedAttributesAsResult(SearchPredefinedAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchPredefinedAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchPredefinedAttributesOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchPredefinedAttributesOperationRequest.cs` |
| `SearchPredefinedAttributesRequest` | `src/AmazonConnect/Models/SearchPredefinedAttributesRequest.cs` |
| `SearchPredefinedAttributesResponse` | `src/AmazonConnect/Models/SearchPredefinedAttributesResponse.cs` |
| `SearchPredefinedAttributesError` | `src/AmazonConnect/Errors/SearchPredefinedAttributesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchPrompts

- **Auth**: `options.Sigv4`
- **Signature**: `SearchPrompts(SearchPromptsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchPromptsResponse`
- **Result**: `Task<ApiResult<SearchPromptsResponse, SearchPromptsError>> SearchPromptsAsResult(SearchPromptsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchPromptsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchPromptsOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchPromptsOperationRequest.cs` |
| `SearchPromptsRequest` | `src/AmazonConnect/Models/SearchPromptsRequest.cs` |
| `SearchPromptsResponse` | `src/AmazonConnect/Models/SearchPromptsResponse.cs` |
| `SearchPromptsError` | `src/AmazonConnect/Errors/SearchPromptsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchQueues

- **Auth**: `options.Sigv4`
- **Signature**: `SearchQueues(SearchQueuesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchQueuesResponse`
- **Result**: `Task<ApiResult<SearchQueuesResponse, SearchQueuesError>> SearchQueuesAsResult(SearchQueuesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchQueuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchQueuesOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchQueuesOperationRequest.cs` |
| `SearchQueuesRequest` | `src/AmazonConnect/Models/SearchQueuesRequest.cs` |
| `SearchQueuesResponse` | `src/AmazonConnect/Models/SearchQueuesResponse.cs` |
| `SearchQueuesError` | `src/AmazonConnect/Errors/SearchQueuesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchQuickConnects

- **Auth**: `options.Sigv4`
- **Signature**: `SearchQuickConnects(SearchQuickConnectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchQuickConnectsResponse`
- **Result**: `Task<ApiResult<SearchQuickConnectsResponse, SearchQuickConnectsError>> SearchQuickConnectsAsResult(SearchQuickConnectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchQuickConnectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchQuickConnectsOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchQuickConnectsOperationRequest.cs` |
| `SearchQuickConnectsRequest` | `src/AmazonConnect/Models/SearchQuickConnectsRequest.cs` |
| `SearchQuickConnectsResponse` | `src/AmazonConnect/Models/SearchQuickConnectsResponse.cs` |
| `SearchQuickConnectsError` | `src/AmazonConnect/Errors/SearchQuickConnectsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchRecommendations

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SearchRecommendations(SearchRecommendationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `SearchRecommendationsResponse`
- **Result**: `Task<ApiResult<SearchRecommendationsResponse, SearchRecommendationsError>> SearchRecommendationsAsResult(SearchRecommendationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchRecommendationsRequest` | `src/AmazonConnect/Requests/Operations/SearchRecommendationsRequest.cs` |
| `DomainsRecommendationsRequest` | `src/AmazonConnect/Models/DomainsRecommendationsRequest.cs` |
| `SearchRecommendationsResponse` | `src/AmazonConnect/Models/SearchRecommendationsResponse.cs` |
| `SearchRecommendationsError` | `src/AmazonConnect/Errors/SearchRecommendationsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### SearchRelatedItems

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SearchRelatedItems(SearchRelatedItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`, `CaseId`
- **Returns**: `SearchRelatedItemsResponse`
- **Result**: `Task<ApiResult<SearchRelatedItemsResponse, SearchRelatedItemsError>> SearchRelatedItemsAsResult(SearchRelatedItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchRelatedItemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchRelatedItemsRequest` | `src/AmazonConnect/Requests/Operations/SearchRelatedItemsRequest.cs` |
| `DomainsCasesRelatedItemsSearchRequest` | `src/AmazonConnect/Models/DomainsCasesRelatedItemsSearchRequest.cs` |
| `SearchRelatedItemsResponse` | `src/AmazonConnect/Models/SearchRelatedItemsResponse.cs` |
| `SearchRelatedItemsError` | `src/AmazonConnect/Errors/SearchRelatedItemsError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### SearchResourceTags

- **Auth**: `options.Sigv4`
- **Signature**: `SearchResourceTags(SearchResourceTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchResourceTagsResponse`
- **Result**: `Task<ApiResult<SearchResourceTagsResponse, SearchResourceTagsError>> SearchResourceTagsAsResult(SearchResourceTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchResourceTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchResourceTagsOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchResourceTagsOperationRequest.cs` |
| `SearchResourceTagsRequest` | `src/AmazonConnect/Models/SearchResourceTagsRequest.cs` |
| `SearchResourceTagsResponse` | `src/AmazonConnect/Models/SearchResourceTagsResponse.cs` |
| `SearchResourceTagsError` | `src/AmazonConnect/Errors/SearchResourceTagsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchRoutingProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `SearchRoutingProfiles(SearchRoutingProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchRoutingProfilesResponse`
- **Result**: `Task<ApiResult<SearchRoutingProfilesResponse, SearchRoutingProfilesError>> SearchRoutingProfilesAsResult(SearchRoutingProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchRoutingProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchRoutingProfilesOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchRoutingProfilesOperationRequest.cs` |
| `SearchRoutingProfilesRequest` | `src/AmazonConnect/Models/SearchRoutingProfilesRequest.cs` |
| `SearchRoutingProfilesResponse` | `src/AmazonConnect/Models/SearchRoutingProfilesResponse.cs` |
| `SearchRoutingProfilesError` | `src/AmazonConnect/Errors/SearchRoutingProfilesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchRules

- **Auth**: `options.Sigv4`
- **Signature**: `SearchRules(SearchRulesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchRulesResponse`
- **Result**: `Task<ApiResult<SearchRulesResponse, SearchRulesError>> SearchRulesAsResult(SearchRulesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchRulesOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchRulesOperationRequest.cs` |
| `SearchRulesRequest` | `src/AmazonConnect/Models/SearchRulesRequest.cs` |
| `SearchRulesResponse` | `src/AmazonConnect/Models/SearchRulesResponse.cs` |
| `SearchRulesError` | `src/AmazonConnect/Errors/SearchRulesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchSecurityProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `SearchSecurityProfiles(SearchSecurityProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchSecurityProfilesResponse`
- **Result**: `Task<ApiResult<SearchSecurityProfilesResponse, SearchSecurityProfilesError>> SearchSecurityProfilesAsResult(SearchSecurityProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchSecurityProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchSecurityProfilesOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchSecurityProfilesOperationRequest.cs` |
| `SearchSecurityProfilesRequest` | `src/AmazonConnect/Models/SearchSecurityProfilesRequest.cs` |
| `SearchSecurityProfilesResponse` | `src/AmazonConnect/Models/SearchSecurityProfilesResponse.cs` |
| `SearchSecurityProfilesError` | `src/AmazonConnect/Errors/SearchSecurityProfilesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchTestCases

- **Auth**: `options.Sigv4`
- **Signature**: `SearchTestCases(SearchTestCasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchTestCasesResponse`
- **Result**: `Task<ApiResult<SearchTestCasesResponse, SearchTestCasesError>> SearchTestCasesAsResult(SearchTestCasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchTestCasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchTestCasesOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchTestCasesOperationRequest.cs` |
| `SearchTestCasesRequest` | `src/AmazonConnect/Models/SearchTestCasesRequest.cs` |
| `SearchTestCasesResponse` | `src/AmazonConnect/Models/SearchTestCasesResponse.cs` |
| `SearchTestCasesError` | `src/AmazonConnect/Errors/SearchTestCasesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchUserHierarchyGroups

- **Auth**: `options.Sigv4`
- **Signature**: `SearchUserHierarchyGroups(SearchUserHierarchyGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchUserHierarchyGroupsResponse`
- **Result**: `Task<ApiResult<SearchUserHierarchyGroupsResponse, SearchUserHierarchyGroupsError>> SearchUserHierarchyGroupsAsResult(SearchUserHierarchyGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchUserHierarchyGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchUserHierarchyGroupsOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchUserHierarchyGroupsOperationRequest.cs` |
| `SearchUserHierarchyGroupsRequest` | `src/AmazonConnect/Models/SearchUserHierarchyGroupsRequest.cs` |
| `SearchUserHierarchyGroupsResponse` | `src/AmazonConnect/Models/SearchUserHierarchyGroupsResponse.cs` |
| `SearchUserHierarchyGroupsError` | `src/AmazonConnect/Errors/SearchUserHierarchyGroupsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchUsers

- **Auth**: `options.Sigv4`
- **Signature**: `SearchUsers(SearchUsersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchUsersResponse`
- **Result**: `Task<ApiResult<SearchUsersResponse, SearchUsersError>> SearchUsersAsResult(SearchUsersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchUsersOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchUsersOperationRequest.cs` |
| `SearchUsersRequest` | `src/AmazonConnect/Models/SearchUsersRequest.cs` |
| `SearchUsersResponse` | `src/AmazonConnect/Models/SearchUsersResponse.cs` |
| `SearchUsersError` | `src/AmazonConnect/Errors/SearchUsersError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchViews

- **Auth**: `options.Sigv4`
- **Signature**: `SearchViews(SearchViewsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchViewsResponse`
- **Result**: `Task<ApiResult<SearchViewsResponse, SearchViewsError>> SearchViewsAsResult(SearchViewsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchViewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchViewsOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchViewsOperationRequest.cs` |
| `SearchViewsRequest` | `src/AmazonConnect/Models/SearchViewsRequest.cs` |
| `SearchViewsResponse` | `src/AmazonConnect/Models/SearchViewsResponse.cs` |
| `SearchViewsError` | `src/AmazonConnect/Errors/SearchViewsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchVocabularies

- **Auth**: `options.Sigv4`
- **Signature**: `SearchVocabularies(SearchVocabulariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `SearchVocabulariesResponse`
- **Result**: `Task<ApiResult<SearchVocabulariesResponse, SearchVocabulariesError>> SearchVocabulariesAsResult(SearchVocabulariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchVocabulariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchVocabulariesRequest` | `src/AmazonConnect/Requests/Operations/SearchVocabulariesRequest.cs` |
| `VocabularySummaryRequest` | `src/AmazonConnect/Models/VocabularySummaryRequest.cs` |
| `SearchVocabulariesResponse` | `src/AmazonConnect/Models/SearchVocabulariesResponse.cs` |
| `SearchVocabulariesError` | `src/AmazonConnect/Errors/SearchVocabulariesError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchWorkspaceAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `SearchWorkspaceAssociations(SearchWorkspaceAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchWorkspaceAssociationsResponse`
- **Result**: `Task<ApiResult<SearchWorkspaceAssociationsResponse, SearchWorkspaceAssociationsError>> SearchWorkspaceAssociationsAsResult(SearchWorkspaceAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchWorkspaceAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchWorkspaceAssociationsOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchWorkspaceAssociationsOperationRequest.cs` |
| `SearchWorkspaceAssociationsRequest` | `src/AmazonConnect/Models/SearchWorkspaceAssociationsRequest.cs` |
| `SearchWorkspaceAssociationsResponse` | `src/AmazonConnect/Models/SearchWorkspaceAssociationsResponse.cs` |
| `SearchWorkspaceAssociationsError` | `src/AmazonConnect/Errors/SearchWorkspaceAssociationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchWorkspaces

- **Auth**: `options.Sigv4`
- **Signature**: `SearchWorkspaces(SearchWorkspacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchWorkspacesResponse`
- **Result**: `Task<ApiResult<SearchWorkspacesResponse, SearchWorkspacesError>> SearchWorkspacesAsResult(SearchWorkspacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchWorkspacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchWorkspacesOperationRequest` | `src/AmazonConnect/Requests/Operations/SearchWorkspacesOperationRequest.cs` |
| `SearchWorkspacesRequest` | `src/AmazonConnect/Models/SearchWorkspacesRequest.cs` |
| `SearchWorkspacesResponse` | `src/AmazonConnect/Models/SearchWorkspacesResponse.cs` |
| `SearchWorkspacesError` | `src/AmazonConnect/Errors/SearchWorkspacesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SendChatIntegrationEvent

- **Auth**: `options.Sigv4`
- **Signature**: `SendChatIntegrationEvent(SendChatIntegrationEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SendChatIntegrationEventResponse`
- **Result**: `Task<ApiResult<SendChatIntegrationEventResponse, SendChatIntegrationEventError>> SendChatIntegrationEventAsResult(SendChatIntegrationEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendChatIntegrationEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendChatIntegrationEventRequest` | `src/AmazonConnect/Requests/Operations/SendChatIntegrationEventRequest.cs` |
| `ChatIntegrationEventRequest` | `src/AmazonConnect/Models/ChatIntegrationEventRequest.cs` |
| `SendChatIntegrationEventResponse` | `src/AmazonConnect/Models/SendChatIntegrationEventResponse.cs` |
| `SendChatIntegrationEventError` | `src/AmazonConnect/Errors/SendChatIntegrationEventError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SendOutboundEmail

- **Auth**: `options.Sigv4`
- **Signature**: `SendOutboundEmail(SendOutboundEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, SendOutboundEmailError>> SendOutboundEmailAsResult(SendOutboundEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendOutboundEmailError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendOutboundEmailRequest` | `src/AmazonConnect/Requests/Operations/SendOutboundEmailRequest.cs` |
| `InstanceOutboundEmailRequest` | `src/AmazonConnect/Models/InstanceOutboundEmailRequest.cs` |
| `SendOutboundEmailError` | `src/AmazonConnect/Errors/SendOutboundEmailError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SendOutboundWebNotification

- **Auth**: `options.Sigv4`
- **Signature**: `SendOutboundWebNotification(SendOutboundWebNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, SendOutboundWebNotificationError>> SendOutboundWebNotificationAsResult(SendOutboundWebNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendOutboundWebNotificationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendOutboundWebNotificationRequest` | `src/AmazonConnect/Requests/Operations/SendOutboundWebNotificationRequest.cs` |
| `InstanceOutboundWebNotificationRequest` | `src/AmazonConnect/Models/InstanceOutboundWebNotificationRequest.cs` |
| `SendOutboundWebNotificationError` | `src/AmazonConnect/Errors/SendOutboundWebNotificationError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartEvaluationFormValidation

- **Auth**: `options.Sigv4`
- **Signature**: `StartEvaluationFormValidation(StartEvaluationFormValidationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EvaluationFormId`
- **Returns**: `StartEvaluationFormValidationResponse`
- **Result**: `Task<ApiResult<StartEvaluationFormValidationResponse, StartEvaluationFormValidationError>> StartEvaluationFormValidationAsResult(StartEvaluationFormValidationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartEvaluationFormValidationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartEvaluationFormValidationRequest` | `src/AmazonConnect/Requests/Operations/StartEvaluationFormValidationRequest.cs` |
| `EvaluationFormsValidateRequest` | `src/AmazonConnect/Models/EvaluationFormsValidateRequest.cs` |
| `StartEvaluationFormValidationResponse` | `src/AmazonConnect/Models/StartEvaluationFormValidationResponse.cs` |
| `StartEvaluationFormValidationError` | `src/AmazonConnect/Errors/StartEvaluationFormValidationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StartMergeCases

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartMergeCases(StartMergeCasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`, `CaseId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartMergeCasesError>> StartMergeCasesAsResult(StartMergeCasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMergeCasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesServiceQuotaExceededException([NotNullWhen(true)] out CasesServiceQuotaExceededException? value)` [402] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMergeCasesRequest` | `src/AmazonConnect/Requests/Operations/StartMergeCasesRequest.cs` |
| `DomainsCasesMergeRequest` | `src/AmazonConnect/Models/DomainsCasesMergeRequest.cs` |
| `StartMergeCasesError` | `src/AmazonConnect/Errors/StartMergeCasesError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesServiceQuotaExceededException` | `src/AmazonConnect/Models/CasesServiceQuotaExceededException.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### StartTestCaseExecution

- **Auth**: `options.Sigv4`
- **Signature**: `StartTestCaseExecution(StartTestCaseExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `TestCaseId`
- **Returns**: `StartTestCaseExecutionResponse`
- **Result**: `Task<ApiResult<StartTestCaseExecutionResponse, StartTestCaseExecutionError>> StartTestCaseExecutionAsResult(StartTestCaseExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartTestCaseExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartTestCaseExecutionRequest` | `src/AmazonConnect/Requests/Operations/StartTestCaseExecutionRequest.cs` |
| `TestCasesStartExecutionRequest` | `src/AmazonConnect/Models/TestCasesStartExecutionRequest.cs` |
| `StartTestCaseExecutionResponse` | `src/AmazonConnect/Models/StartTestCaseExecutionResponse.cs` |
| `StartTestCaseExecutionError` | `src/AmazonConnect/Errors/StartTestCaseExecutionError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### StopTestCaseExecution

- **Auth**: `options.Sigv4`
- **Signature**: `StopTestCaseExecution(StopTestCaseExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `TestCaseExecutionId`, `TestCaseId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopTestCaseExecutionError>> StopTestCaseExecutionAsResult(StopTestCaseExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopTestCaseExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopTestCaseExecutionRequest` | `src/AmazonConnect/Requests/Operations/StopTestCaseExecutionRequest.cs` |
| `TestCasesTestCaseExecutionIdStopExecutionRequest` | `src/AmazonConnect/Models/TestCasesTestCaseExecutionIdStopExecutionRequest.cs` |
| `StopTestCaseExecutionError` | `src/AmazonConnect/Errors/StopTestCaseExecutionError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SubmitContactEvaluation

- **Auth**: `options.Sigv4`
- **Signature**: `SubmitContactEvaluation(SubmitContactEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EvaluationId`
- **Returns**: `SubmitContactEvaluationResponse`
- **Result**: `Task<ApiResult<SubmitContactEvaluationResponse, SubmitContactEvaluationError>> SubmitContactEvaluationAsResult(SubmitContactEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SubmitContactEvaluationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitContactEvaluationRequest` | `src/AmazonConnect/Requests/Operations/SubmitContactEvaluationRequest.cs` |
| `ContactEvaluationsSubmitRequest` | `src/AmazonConnect/Models/ContactEvaluationsSubmitRequest.cs` |
| `SubmitContactEvaluationResponse` | `src/AmazonConnect/Models/SubmitContactEvaluationResponse.cs` |
| `SubmitContactEvaluationError` | `src/AmazonConnect/Errors/SubmitContactEvaluationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateAuthenticationProfile

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAuthenticationProfile(UpdateAuthenticationProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthenticationProfileId`, `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateAuthenticationProfileError>> UpdateAuthenticationProfileAsResult(UpdateAuthenticationProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAuthenticationProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAuthenticationProfileRequest` | `src/AmazonConnect/Requests/Operations/UpdateAuthenticationProfileRequest.cs` |
| `AuthenticationProfilesRequest` | `src/AmazonConnect/Models/AuthenticationProfilesRequest.cs` |
| `UpdateAuthenticationProfileError` | `src/AmazonConnect/Errors/UpdateAuthenticationProfileError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateCampaignChannelSubtypeConfig

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCampaignChannelSubtypeConfig(UpdateCampaignChannelSubtypeConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateCampaignChannelSubtypeConfigError>> UpdateCampaignChannelSubtypeConfigAsResult(UpdateCampaignChannelSubtypeConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCampaignChannelSubtypeConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCampaignChannelSubtypeConfigRequest` | `src/AmazonConnect/Requests/Operations/UpdateCampaignChannelSubtypeConfigRequest.cs` |
| `V2CampaignsChannelSubtypeConfigRequest` | `src/AmazonConnect/Models/V2CampaignsChannelSubtypeConfigRequest.cs` |
| `UpdateCampaignChannelSubtypeConfigError` | `src/AmazonConnect/Errors/UpdateCampaignChannelSubtypeConfigError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### UpdateCampaignCommunicationTime

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCampaignCommunicationTime(UpdateCampaignCommunicationTimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateCampaignCommunicationTimeError>> UpdateCampaignCommunicationTimeAsResult(UpdateCampaignCommunicationTimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCampaignCommunicationTimeError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCampaignCommunicationTimeRequest` | `src/AmazonConnect/Requests/Operations/UpdateCampaignCommunicationTimeRequest.cs` |
| `V2CampaignsCommunicationTimeRequest` | `src/AmazonConnect/Models/V2CampaignsCommunicationTimeRequest.cs` |
| `UpdateCampaignCommunicationTimeError` | `src/AmazonConnect/Errors/UpdateCampaignCommunicationTimeError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### UpdateCampaignDialerConfig

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCampaignDialerConfig(UpdateCampaignDialerConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateCampaignDialerConfigError>> UpdateCampaignDialerConfigAsResult(UpdateCampaignDialerConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCampaignDialerConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCampaignDialerConfigRequest` | `src/AmazonConnect/Requests/Operations/UpdateCampaignDialerConfigRequest.cs` |
| `CampaignsDialerConfigRequest` | `src/AmazonConnect/Models/CampaignsDialerConfigRequest.cs` |
| `UpdateCampaignDialerConfigError` | `src/AmazonConnect/Errors/UpdateCampaignDialerConfigError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### UpdateCampaignEntryLimits

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCampaignEntryLimits(UpdateCampaignEntryLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateCampaignEntryLimitsError>> UpdateCampaignEntryLimitsAsResult(UpdateCampaignEntryLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCampaignEntryLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCampaignEntryLimitsRequest` | `src/AmazonConnect/Requests/Operations/UpdateCampaignEntryLimitsRequest.cs` |
| `V2CampaignsEntryLimitsRequest` | `src/AmazonConnect/Models/V2CampaignsEntryLimitsRequest.cs` |
| `UpdateCampaignEntryLimitsError` | `src/AmazonConnect/Errors/UpdateCampaignEntryLimitsError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### UpdateCampaignFlowAssociation

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCampaignFlowAssociation(UpdateCampaignFlowAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateCampaignFlowAssociationError>> UpdateCampaignFlowAssociationAsResult(UpdateCampaignFlowAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCampaignFlowAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCampaignFlowAssociationRequest` | `src/AmazonConnect/Requests/Operations/UpdateCampaignFlowAssociationRequest.cs` |
| `V2CampaignsFlowRequest` | `src/AmazonConnect/Models/V2CampaignsFlowRequest.cs` |
| `UpdateCampaignFlowAssociationError` | `src/AmazonConnect/Errors/UpdateCampaignFlowAssociationError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### UpdateCampaignOutboundCallConfig

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCampaignOutboundCallConfig(UpdateCampaignOutboundCallConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateCampaignOutboundCallConfigError>> UpdateCampaignOutboundCallConfigAsResult(UpdateCampaignOutboundCallConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCampaignOutboundCallConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCampaignOutboundCallConfigRequest` | `src/AmazonConnect/Requests/Operations/UpdateCampaignOutboundCallConfigRequest.cs` |
| `CampaignsOutboundCallConfigRequest` | `src/AmazonConnect/Models/CampaignsOutboundCallConfigRequest.cs` |
| `UpdateCampaignOutboundCallConfigError` | `src/AmazonConnect/Errors/UpdateCampaignOutboundCallConfigError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### UpdateCampaignSchedule

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCampaignSchedule(UpdateCampaignScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateCampaignScheduleError>> UpdateCampaignScheduleAsResult(UpdateCampaignScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCampaignScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCampaignScheduleRequest` | `src/AmazonConnect/Requests/Operations/UpdateCampaignScheduleRequest.cs` |
| `V2CampaignsScheduleRequest` | `src/AmazonConnect/Models/V2CampaignsScheduleRequest.cs` |
| `UpdateCampaignScheduleError` | `src/AmazonConnect/Errors/UpdateCampaignScheduleError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### UpdateCampaignSource

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCampaignSource(UpdateCampaignSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateCampaignSourceError>> UpdateCampaignSourceAsResult(UpdateCampaignSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCampaignSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCampaignSourceRequest` | `src/AmazonConnect/Requests/Operations/UpdateCampaignSourceRequest.cs` |
| `V2CampaignsSourceRequest` | `src/AmazonConnect/Models/V2CampaignsSourceRequest.cs` |
| `UpdateCampaignSourceError` | `src/AmazonConnect/Errors/UpdateCampaignSourceError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### UpdateContactRoutingData

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContactRoutingData(UpdateContactRoutingDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateContactRoutingDataError>> UpdateContactRoutingDataAsResult(UpdateContactRoutingDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContactRoutingDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidActiveRegionException([NotNullWhen(true)] out InvalidActiveRegionException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactRoutingDataRequest` | `src/AmazonConnect/Requests/Operations/UpdateContactRoutingDataRequest.cs` |
| `ContactsRoutingDataRequest` | `src/AmazonConnect/Models/ContactsRoutingDataRequest.cs` |
| `UpdateContactRoutingDataError` | `src/AmazonConnect/Errors/UpdateContactRoutingDataError.cs` |
| `InvalidActiveRegionException` | `src/AmazonConnect/Models/InvalidActiveRegionException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateCrossRegionRouting

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCrossRegionRouting(UpdateCrossRegionRoutingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateCrossRegionRoutingError>> UpdateCrossRegionRoutingAsResult(UpdateCrossRegionRoutingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCrossRegionRoutingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCrossRegionRoutingRequest` | `src/AmazonConnect/Requests/Operations/UpdateCrossRegionRoutingRequest.cs` |
| `CrossRegionRoutingRequest` | `src/AmazonConnect/Models/CrossRegionRoutingRequest.cs` |
| `UpdateCrossRegionRoutingError` | `src/AmazonConnect/Errors/UpdateCrossRegionRoutingError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateOutboundEmailContactMessage

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateOutboundEmailContactMessage(UpdateOutboundEmailContactMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ContactId`
- **Returns**: `UpdateOutboundEmailContactMessageResponse`
- **Result**: `Task<ApiResult<UpdateOutboundEmailContactMessageResponse, UpdateOutboundEmailContactMessageError>> UpdateOutboundEmailContactMessageAsResult(UpdateOutboundEmailContactMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateOutboundEmailContactMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOutboundEmailContactMessageRequest` | `src/AmazonConnect/Requests/Operations/UpdateOutboundEmailContactMessageRequest.cs` |
| `InstancesContactsOutboundEmailMessageRequest` | `src/AmazonConnect/Models/InstancesContactsOutboundEmailMessageRequest.cs` |
| `UpdateOutboundEmailContactMessageResponse` | `src/AmazonConnect/Models/UpdateOutboundEmailContactMessageResponse.cs` |
| `UpdateOutboundEmailContactMessageError` | `src/AmazonConnect/Errors/UpdateOutboundEmailContactMessageError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateQueueMaxContacts

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQueueMaxContacts(UpdateQueueMaxContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QueueId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateQueueMaxContactsError>> UpdateQueueMaxContactsAsResult(UpdateQueueMaxContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateQueueMaxContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQueueMaxContactsRequest` | `src/AmazonConnect/Requests/Operations/UpdateQueueMaxContactsRequest.cs` |
| `QueuesMaxContactsRequest` | `src/AmazonConnect/Models/QueuesMaxContactsRequest.cs` |
| `UpdateQueueMaxContactsError` | `src/AmazonConnect/Errors/UpdateQueueMaxContactsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateQueueOutboundCallerConfig

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQueueOutboundCallerConfig(UpdateQueueOutboundCallerConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QueueId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateQueueOutboundCallerConfigError>> UpdateQueueOutboundCallerConfigAsResult(UpdateQueueOutboundCallerConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateQueueOutboundCallerConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQueueOutboundCallerConfigRequest` | `src/AmazonConnect/Requests/Operations/UpdateQueueOutboundCallerConfigRequest.cs` |
| `QueuesOutboundCallerConfigRequest` | `src/AmazonConnect/Models/QueuesOutboundCallerConfigRequest.cs` |
| `UpdateQueueOutboundCallerConfigError` | `src/AmazonConnect/Errors/UpdateQueueOutboundCallerConfigError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateQueueOutboundEmailConfig

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQueueOutboundEmailConfig(UpdateQueueOutboundEmailConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QueueId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateQueueOutboundEmailConfigError>> UpdateQueueOutboundEmailConfigAsResult(UpdateQueueOutboundEmailConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateQueueOutboundEmailConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConditionalOperationFailedException([NotNullWhen(true)] out ConditionalOperationFailedException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQueueOutboundEmailConfigRequest` | `src/AmazonConnect/Requests/Operations/UpdateQueueOutboundEmailConfigRequest.cs` |
| `QueuesOutboundEmailConfigRequest` | `src/AmazonConnect/Models/QueuesOutboundEmailConfigRequest.cs` |
| `UpdateQueueOutboundEmailConfigError` | `src/AmazonConnect/Errors/UpdateQueueOutboundEmailConfigError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConditionalOperationFailedException` | `src/AmazonConnect/Models/ConditionalOperationFailedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateQueueStatus

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQueueStatus(UpdateQueueStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QueueId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateQueueStatusError>> UpdateQueueStatusAsResult(UpdateQueueStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateQueueStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQueueStatusRequest` | `src/AmazonConnect/Requests/Operations/UpdateQueueStatusRequest.cs` |
| `QueuesStatusRequest` | `src/AmazonConnect/Models/QueuesStatusRequest.cs` |
| `UpdateQueueStatusError` | `src/AmazonConnect/Errors/UpdateQueueStatusError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateRoutingProfileAgentAvailabilityTimer

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRoutingProfileAgentAvailabilityTimer(UpdateRoutingProfileAgentAvailabilityTimerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `RoutingProfileId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateRoutingProfileAgentAvailabilityTimerError>> UpdateRoutingProfileAgentAvailabilityTimerAsResult(UpdateRoutingProfileAgentAvailabilityTimerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRoutingProfileAgentAvailabilityTimerError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRoutingProfileAgentAvailabilityTimerRequest` | `src/AmazonConnect/Requests/Operations/UpdateRoutingProfileAgentAvailabilityTimerRequest.cs` |
| `RoutingProfilesAgentAvailabilityTimerRequest` | `src/AmazonConnect/Models/RoutingProfilesAgentAvailabilityTimerRequest.cs` |
| `UpdateRoutingProfileAgentAvailabilityTimerError` | `src/AmazonConnect/Errors/UpdateRoutingProfileAgentAvailabilityTimerError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateRoutingProfileConcurrency

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRoutingProfileConcurrency(UpdateRoutingProfileConcurrencyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `RoutingProfileId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateRoutingProfileConcurrencyError>> UpdateRoutingProfileConcurrencyAsResult(UpdateRoutingProfileConcurrencyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRoutingProfileConcurrencyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRoutingProfileConcurrencyRequest` | `src/AmazonConnect/Requests/Operations/UpdateRoutingProfileConcurrencyRequest.cs` |
| `RoutingProfilesConcurrencyRequest` | `src/AmazonConnect/Models/RoutingProfilesConcurrencyRequest.cs` |
| `UpdateRoutingProfileConcurrencyError` | `src/AmazonConnect/Errors/UpdateRoutingProfileConcurrencyError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateRoutingProfileDefaultOutboundQueue

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRoutingProfileDefaultOutboundQueue(UpdateRoutingProfileDefaultOutboundQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `RoutingProfileId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateRoutingProfileDefaultOutboundQueueError>> UpdateRoutingProfileDefaultOutboundQueueAsResult(UpdateRoutingProfileDefaultOutboundQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRoutingProfileDefaultOutboundQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRoutingProfileDefaultOutboundQueueRequest` | `src/AmazonConnect/Requests/Operations/UpdateRoutingProfileDefaultOutboundQueueRequest.cs` |
| `RoutingProfilesDefaultOutboundQueueRequest` | `src/AmazonConnect/Models/RoutingProfilesDefaultOutboundQueueRequest.cs` |
| `UpdateRoutingProfileDefaultOutboundQueueError` | `src/AmazonConnect/Errors/UpdateRoutingProfileDefaultOutboundQueueError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateTrafficDistribution

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTrafficDistribution(UpdateTrafficDistributionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateTrafficDistributionError>> UpdateTrafficDistributionAsResult(UpdateTrafficDistributionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateTrafficDistributionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTrafficDistributionRequest` | `src/AmazonConnect/Requests/Operations/UpdateTrafficDistributionRequest.cs` |
| `TrafficDistributionRequest` | `src/AmazonConnect/Models/TrafficDistributionRequest.cs` |
| `UpdateTrafficDistributionError` | `src/AmazonConnect/Errors/UpdateTrafficDistributionError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateUserHierarchy

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserHierarchy(UpdateUserHierarchyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateUserHierarchyError>> UpdateUserHierarchyAsResult(UpdateUserHierarchyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateUserHierarchyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserHierarchyRequest` | `src/AmazonConnect/Requests/Operations/UpdateUserHierarchyRequest.cs` |
| `UsersHierarchyRequest` | `src/AmazonConnect/Models/UsersHierarchyRequest.cs` |
| `UpdateUserHierarchyError` | `src/AmazonConnect/Errors/UpdateUserHierarchyError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateUserHierarchyStructure

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserHierarchyStructure(UpdateUserHierarchyStructureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateUserHierarchyStructureError>> UpdateUserHierarchyStructureAsResult(UpdateUserHierarchyStructureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateUserHierarchyStructureError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseExceptionAmazonConnectServiceOperationsApi([NotNullWhen(true)] out ResourceInUseExceptionAmazonConnectServiceOperationsApi? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserHierarchyStructureRequest` | `src/AmazonConnect/Requests/Operations/UpdateUserHierarchyStructureRequest.cs` |
| `UserHierarchyStructureRequest` | `src/AmazonConnect/Models/UserHierarchyStructureRequest.cs` |
| `UpdateUserHierarchyStructureError` | `src/AmazonConnect/Errors/UpdateUserHierarchyStructureError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceInUseExceptionAmazonConnectServiceOperationsApi` | `src/AmazonConnect/Models/ResourceInUseExceptionAmazonConnectServiceOperationsApi.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateUserPhoneConfig

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserPhoneConfig(UpdateUserPhoneConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateUserPhoneConfigError>> UpdateUserPhoneConfigAsResult(UpdateUserPhoneConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateUserPhoneConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserPhoneConfigRequest` | `src/AmazonConnect/Requests/Operations/UpdateUserPhoneConfigRequest.cs` |
| `UsersPhoneConfigRequest` | `src/AmazonConnect/Models/UsersPhoneConfigRequest.cs` |
| `UpdateUserPhoneConfigError` | `src/AmazonConnect/Errors/UpdateUserPhoneConfigError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateUserProficiencies

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserProficiencies(UpdateUserProficienciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `UserId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateUserProficienciesError>> UpdateUserProficienciesAsResult(UpdateUserProficienciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateUserProficienciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserProficienciesRequest` | `src/AmazonConnect/Requests/Operations/UpdateUserProficienciesRequest.cs` |
| `UsersProficienciesRequest` | `src/AmazonConnect/Models/UsersProficienciesRequest.cs` |
| `UpdateUserProficienciesError` | `src/AmazonConnect/Errors/UpdateUserProficienciesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateWorkspaceTheme

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWorkspaceTheme(UpdateWorkspaceThemeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `WorkspaceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateWorkspaceThemeError>> UpdateWorkspaceThemeAsResult(UpdateWorkspaceThemeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWorkspaceThemeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkspaceThemeRequest` | `src/AmazonConnect/Requests/Operations/UpdateWorkspaceThemeRequest.cs` |
| `WorkspacesThemeRequest` | `src/AmazonConnect/Models/WorkspacesThemeRequest.cs` |
| `UpdateWorkspaceThemeError` | `src/AmazonConnect/Errors/UpdateWorkspaceThemeError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateWorkspaceVisibility

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWorkspaceVisibility(UpdateWorkspaceVisibilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `WorkspaceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateWorkspaceVisibilityError>> UpdateWorkspaceVisibilityAsResult(UpdateWorkspaceVisibilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWorkspaceVisibilityError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkspaceVisibilityRequest` | `src/AmazonConnect/Requests/Operations/UpdateWorkspaceVisibilityRequest.cs` |
| `WorkspacesVisibilityRequest` | `src/AmazonConnect/Models/WorkspacesVisibilityRequest.cs` |
| `UpdateWorkspaceVisibilityError` | `src/AmazonConnect/Errors/UpdateWorkspaceVisibilityError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

