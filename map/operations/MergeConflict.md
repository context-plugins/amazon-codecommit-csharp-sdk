<!-- Generated file — do not edit; regenerated with the SDK. -->

# MergeConflict — operations

Accessor: `client.MergeConflict` · Source: `src/AmazonCodecommit/Api/MergeConflict.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchDescribeMergeConflicts

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDescribeMergeConflicts(BatchDescribeMergeConflictsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchDescribeMergeConflictsApiError>> BatchDescribeMergeConflictsAsResult(BatchDescribeMergeConflictsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDescribeMergeConflictsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDescribeMergeConflictsRequest` | `src/AmazonCodecommit/Requests/MergeConflict/BatchDescribeMergeConflictsRequest.cs` |
| `XAmzTargetAwsCodeCommitMergeConflictApi` | `src/AmazonCodecommit/Models/Enums/XAmzTargetAwsCodeCommitMergeConflictApi.cs` |
| `BatchDescribeMergeConflictsApiError` | `src/AmazonCodecommit/Errors/BatchDescribeMergeConflictsApiError.cs` |

### DescribeMergeConflicts

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMergeConflicts(DescribeMergeConflictsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeMergeConflictsError>> DescribeMergeConflictsAsResult(DescribeMergeConflictsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMergeConflictsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMergeConflictsRequest` | `src/AmazonCodecommit/Requests/MergeConflict/DescribeMergeConflictsRequest.cs` |
| `XAmzTargetDescribeMergeConflicts` | `src/AmazonCodecommit/Models/Enums/XAmzTargetDescribeMergeConflicts.cs` |
| `DescribeMergeConflictsError` | `src/AmazonCodecommit/Errors/DescribeMergeConflictsError.cs` |

### GetMergeConflicts

- **Auth**: `options.Sigv4`
- **Signature**: `GetMergeConflicts(GetMergeConflictsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetMergeConflictsError>> GetMergeConflictsAsResult(GetMergeConflictsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMergeConflictsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMergeConflictsRequest` | `src/AmazonCodecommit/Requests/MergeConflict/GetMergeConflictsRequest.cs` |
| `XAmzTargetGetMergeConflicts` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetMergeConflicts.cs` |
| `GetMergeConflictsError` | `src/AmazonCodecommit/Errors/GetMergeConflictsError.cs` |

