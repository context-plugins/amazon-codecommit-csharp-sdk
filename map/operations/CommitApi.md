<!-- Generated file — do not edit; regenerated with the SDK. -->

# CommitApi — operations

Accessor: `client.CommitApi` · Source: `src/AmazonCodecommit/Api/CommitApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetCommits

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetCommits(BatchGetCommitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetCommitsApiError>> BatchGetCommitsAsResult(BatchGetCommitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetCommitsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetCommitsRequest` | `src/AmazonCodecommit/Requests/CommitApi/BatchGetCommitsRequest.cs` |
| `XAmzTargetAwsCodeCommitCommitApi` | `src/AmazonCodecommit/Models/Enums/XAmzTargetAwsCodeCommitCommitApi.cs` |
| `BatchGetCommitsApiError` | `src/AmazonCodecommit/Errors/BatchGetCommitsApiError.cs` |

### CreateCommit

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCommit(CreateCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateCommitError>> CreateCommitAsResult(CreateCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCommitError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCommitRequest` | `src/AmazonCodecommit/Requests/CommitApi/CreateCommitRequest.cs` |
| `XAmzTargetCreateCommit` | `src/AmazonCodecommit/Models/Enums/XAmzTargetCreateCommit.cs` |
| `CreateCommitError` | `src/AmazonCodecommit/Errors/CreateCommitError.cs` |

### GetCommit

- **Auth**: `options.Sigv4`
- **Signature**: `GetCommit(GetCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetCommitError>> GetCommitAsResult(GetCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCommitError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCommitRequest` | `src/AmazonCodecommit/Requests/CommitApi/GetCommitRequest.cs` |
| `XAmzTargetGetCommit` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetCommit.cs` |
| `GetCommitError` | `src/AmazonCodecommit/Errors/GetCommitError.cs` |

