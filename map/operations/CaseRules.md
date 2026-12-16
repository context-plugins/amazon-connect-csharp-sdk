<!-- Generated file — do not edit; regenerated with the SDK. -->

# CaseRules — operations

Accessor: `client.CaseRules` · Source: `src/AmazonConnect/Api/CaseRules.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCaseRule

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateCaseRule(CreateCaseRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`
- **Returns**: `CreateCaseRuleResponse`
- **Result**: `Task<ApiResult<CreateCaseRuleResponse, CreateCaseRuleError>> CreateCaseRuleAsResult(CreateCaseRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCaseRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesServiceQuotaExceededException([NotNullWhen(true)] out CasesServiceQuotaExceededException? value)` [402] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCaseRuleRequest` | `src/AmazonConnect/Requests/CaseRules/CreateCaseRuleRequest.cs` |
| `DomainsCaseRulesRequest` | `src/AmazonConnect/Models/DomainsCaseRulesRequest.cs` |
| `CreateCaseRuleResponse` | `src/AmazonConnect/Models/CreateCaseRuleResponse.cs` |
| `CreateCaseRuleError` | `src/AmazonConnect/Errors/CreateCaseRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesServiceQuotaExceededException` | `src/AmazonConnect/Models/CasesServiceQuotaExceededException.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### DeleteCaseRule

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCaseRule(DeleteCaseRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`, `CaseRuleId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCaseRuleError>> DeleteCaseRuleAsResult(DeleteCaseRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCaseRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCaseRuleRequest` | `src/AmazonConnect/Requests/CaseRules/DeleteCaseRuleRequest.cs` |
| `DeleteCaseRuleError` | `src/AmazonConnect/Errors/DeleteCaseRuleError.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### UpdateCaseRule

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCaseRule(UpdateCaseRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainId`, `CaseRuleId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateCaseRuleError>> UpdateCaseRuleAsResult(UpdateCaseRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCaseRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesServiceQuotaExceededException([NotNullWhen(true)] out CasesServiceQuotaExceededException? value)` [402] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesConflictException([NotNullWhen(true)] out CasesConflictException? value)` [409] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCaseRuleRequest` | `src/AmazonConnect/Requests/CaseRules/UpdateCaseRuleRequest.cs` |
| `DomainsCaseRulesRequestUpdateCaseRule` | `src/AmazonConnect/Models/DomainsCaseRulesRequestUpdateCaseRule.cs` |
| `UpdateCaseRuleError` | `src/AmazonConnect/Errors/UpdateCaseRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesServiceQuotaExceededException` | `src/AmazonConnect/Models/CasesServiceQuotaExceededException.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesConflictException` | `src/AmazonConnect/Models/CasesConflictException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

