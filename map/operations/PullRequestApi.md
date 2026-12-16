<!-- Generated file — do not edit; regenerated with the SDK. -->

# PullRequestApi — operations

Accessor: `client.PullRequestApi` · Source: `src/AmazonCodecommit/Api/PullRequestApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePullRequest

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePullRequest(CreatePullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreatePullRequestError>> CreatePullRequestAsResult(CreatePullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePullRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePullRequest` | `src/AmazonCodecommit/Requests/PullRequestApi/CreatePullRequest.cs` |
| `XAmzTargetAwsCodeCommitPullRequestApi` | `src/AmazonCodecommit/Models/Enums/XAmzTargetAwsCodeCommitPullRequestApi.cs` |
| `CreatePullRequestError` | `src/AmazonCodecommit/Errors/CreatePullRequestError.cs` |

### GetPullRequest

- **Auth**: `options.Sigv4`
- **Signature**: `GetPullRequest(GetPullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPullRequestError>> GetPullRequestAsResult(GetPullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPullRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPullRequest` | `src/AmazonCodecommit/Requests/PullRequestApi/GetPullRequest.cs` |
| `XAmzTargetGetPullRequest` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetPullRequest.cs` |
| `GetPullRequestError` | `src/AmazonCodecommit/Errors/GetPullRequestError.cs` |

### ListPullRequests

- **Auth**: `options.Sigv4`
- **Signature**: `ListPullRequests(ListPullRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListPullRequestsError>> ListPullRequestsAsResult(ListPullRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPullRequestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPullRequestsRequest` | `src/AmazonCodecommit/Requests/PullRequestApi/ListPullRequestsRequest.cs` |
| `XAmzTargetListPullRequests` | `src/AmazonCodecommit/Models/Enums/XAmzTargetListPullRequests.cs` |
| `ListPullRequestsError` | `src/AmazonCodecommit/Errors/ListPullRequestsError.cs` |

