<!-- Generated file — do not edit; regenerated with the SDK. -->

# FraudsterApi — operations

Accessor: `client.FraudsterApi` · Source: `src/AmazonConnect/Api/FraudsterApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateFraudster

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateFraudster(AssociateFraudsterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateFraudsterError>> AssociateFraudsterAsResult(AssociateFraudsterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateFraudsterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateFraudsterOperationRequest` | `src/AmazonConnect/Requests/FraudsterApi/AssociateFraudsterOperationRequest.cs` |
| `XAmzTargetAmazonConnectServiceFraudsterApi` | `src/AmazonConnect/Models/Enums/XAmzTargetAmazonConnectServiceFraudsterApi.cs` |
| `AssociateFraudsterError` | `src/AmazonConnect/Errors/AssociateFraudsterError.cs` |

### DeleteFraudster

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFraudster(DeleteFraudsterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteFraudsterError>> DeleteFraudsterAsResult(DeleteFraudsterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFraudsterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFraudsterOperationRequest` | `src/AmazonConnect/Requests/FraudsterApi/DeleteFraudsterOperationRequest.cs` |
| `XAmzTargetDeleteFraudster` | `src/AmazonConnect/Models/Enums/XAmzTargetDeleteFraudster.cs` |
| `DeleteFraudsterError` | `src/AmazonConnect/Errors/DeleteFraudsterError.cs` |

### DescribeFraudster

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFraudster(DescribeFraudsterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeFraudsterError>> DescribeFraudsterAsResult(DescribeFraudsterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFraudsterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFraudsterOperationRequest` | `src/AmazonConnect/Requests/FraudsterApi/DescribeFraudsterOperationRequest.cs` |
| `XAmzTargetDescribeFraudster` | `src/AmazonConnect/Models/Enums/XAmzTargetDescribeFraudster.cs` |
| `DescribeFraudsterError` | `src/AmazonConnect/Errors/DescribeFraudsterError.cs` |

### DisassociateFraudster

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateFraudster(DisassociateFraudsterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisassociateFraudsterError>> DisassociateFraudsterAsResult(DisassociateFraudsterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateFraudsterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateFraudsterOperationRequest` | `src/AmazonConnect/Requests/FraudsterApi/DisassociateFraudsterOperationRequest.cs` |
| `XAmzTargetDisassociateFraudster` | `src/AmazonConnect/Models/Enums/XAmzTargetDisassociateFraudster.cs` |
| `DisassociateFraudsterError` | `src/AmazonConnect/Errors/DisassociateFraudsterError.cs` |

### ListFraudsters

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListFraudsters(ListFraudstersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListFraudstersError>> ListFraudstersAsResult(ListFraudstersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFraudstersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFraudstersOperationRequest` | `src/AmazonConnect/Requests/FraudsterApi/ListFraudstersOperationRequest.cs` |
| `XAmzTargetListFraudsters` | `src/AmazonConnect/Models/Enums/XAmzTargetListFraudsters.cs` |
| `ListFraudstersError` | `src/AmazonConnect/Errors/ListFraudstersError.cs` |

