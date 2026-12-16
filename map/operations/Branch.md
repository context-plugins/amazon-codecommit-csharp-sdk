<!-- Generated file — do not edit; regenerated with the SDK. -->

# Branch — operations

Accessor: `client.Branch` · Source: `src/AmazonCodecommit/Api/Branch.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBranch

- **Auth**: `options.Sigv4`
- **Signature**: `CreateBranch(CreateBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateBranchError>> CreateBranchAsResult(CreateBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBranchError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBranchRequest` | `src/AmazonCodecommit/Requests/Branch/CreateBranchRequest.cs` |
| `XAmzTargetAwsCodeCommitBranchApi` | `src/AmazonCodecommit/Models/Enums/XAmzTargetAwsCodeCommitBranchApi.cs` |
| `CreateBranchError` | `src/AmazonCodecommit/Errors/CreateBranchError.cs` |

### DeleteBranch

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteBranch(DeleteBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteBranchError>> DeleteBranchAsResult(DeleteBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteBranchError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBranchRequest` | `src/AmazonCodecommit/Requests/Branch/DeleteBranchRequest.cs` |
| `XAmzTargetDeleteBranch` | `src/AmazonCodecommit/Models/Enums/XAmzTargetDeleteBranch.cs` |
| `DeleteBranchError` | `src/AmazonCodecommit/Errors/DeleteBranchError.cs` |

### GetBranch

- **Auth**: `options.Sigv4`
- **Signature**: `GetBranch(GetBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetBranchError>> GetBranchAsResult(GetBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBranchError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBranchRequest` | `src/AmazonCodecommit/Requests/Branch/GetBranchRequest.cs` |
| `XAmzTargetGetBranch` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetBranch.cs` |
| `GetBranchError` | `src/AmazonCodecommit/Errors/GetBranchError.cs` |

