<!-- Generated file — do not edit; regenerated with the SDK. -->

# WatchlistApi — operations

Accessor: `client.WatchlistApi` · Source: `src/AmazonConnect/Api/WatchlistApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWatchlist

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateWatchlist(CreateWatchlistOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateWatchlistError>> CreateWatchlistAsResult(CreateWatchlistOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWatchlistError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWatchlistOperationRequest` | `src/AmazonConnect/Requests/WatchlistApi/CreateWatchlistOperationRequest.cs` |
| `XAmzTargetAmazonConnectServiceWatchlistApi` | `src/AmazonConnect/Models/Enums/XAmzTargetAmazonConnectServiceWatchlistApi.cs` |
| `CreateWatchlistError` | `src/AmazonConnect/Errors/CreateWatchlistError.cs` |

### DeleteWatchlist

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWatchlist(DeleteWatchlistOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteWatchlistError>> DeleteWatchlistAsResult(DeleteWatchlistOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWatchlistError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWatchlistOperationRequest` | `src/AmazonConnect/Requests/WatchlistApi/DeleteWatchlistOperationRequest.cs` |
| `XAmzTargetDeleteWatchlist` | `src/AmazonConnect/Models/Enums/XAmzTargetDeleteWatchlist.cs` |
| `DeleteWatchlistError` | `src/AmazonConnect/Errors/DeleteWatchlistError.cs` |

### DescribeWatchlist

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeWatchlist(DescribeWatchlistOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeWatchlistError>> DescribeWatchlistAsResult(DescribeWatchlistOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeWatchlistError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeWatchlistOperationRequest` | `src/AmazonConnect/Requests/WatchlistApi/DescribeWatchlistOperationRequest.cs` |
| `XAmzTargetDescribeWatchlist` | `src/AmazonConnect/Models/Enums/XAmzTargetDescribeWatchlist.cs` |
| `DescribeWatchlistError` | `src/AmazonConnect/Errors/DescribeWatchlistError.cs` |

### ListWatchlists

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListWatchlists(ListWatchlistsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListWatchlistsError>> ListWatchlistsAsResult(ListWatchlistsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWatchlistsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWatchlistsOperationRequest` | `src/AmazonConnect/Requests/WatchlistApi/ListWatchlistsOperationRequest.cs` |
| `XAmzTargetListWatchlists` | `src/AmazonConnect/Models/Enums/XAmzTargetListWatchlists.cs` |
| `ListWatchlistsError` | `src/AmazonConnect/Errors/ListWatchlistsError.cs` |

### UpdateWatchlist

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWatchlist(UpdateWatchlistOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateWatchlistError>> UpdateWatchlistAsResult(UpdateWatchlistOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWatchlistError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWatchlistOperationRequest` | `src/AmazonConnect/Requests/WatchlistApi/UpdateWatchlistOperationRequest.cs` |
| `XAmzTargetUpdateWatchlist` | `src/AmazonConnect/Models/Enums/XAmzTargetUpdateWatchlist.cs` |
| `UpdateWatchlistError` | `src/AmazonConnect/Errors/UpdateWatchlistError.cs` |

