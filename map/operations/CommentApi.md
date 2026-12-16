<!-- Generated file — do not edit; regenerated with the SDK. -->

# CommentApi — operations

Accessor: `client.CommentApi` · Source: `src/AmazonCodecommit/Api/CommentApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetComment

- **Auth**: `options.Sigv4`
- **Signature**: `GetComment(GetCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetCommentError>> GetCommentAsResult(GetCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCommentRequest` | `src/AmazonCodecommit/Requests/CommentApi/GetCommentRequest.cs` |
| `XAmzTargetAwsCodeCommitCommentApi` | `src/AmazonCodecommit/Models/Enums/XAmzTargetAwsCodeCommitCommentApi.cs` |
| `GetCommentError` | `src/AmazonCodecommit/Errors/GetCommentError.cs` |

### GetCommentsForComparedCommit

- **Auth**: `options.Sigv4`
- **Signature**: `GetCommentsForComparedCommit(GetCommentsForComparedCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetCommentsForComparedCommitError>> GetCommentsForComparedCommitAsResult(GetCommentsForComparedCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCommentsForComparedCommitError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCommentsForComparedCommitRequest` | `src/AmazonCodecommit/Requests/CommentApi/GetCommentsForComparedCommitRequest.cs` |
| `XAmzTargetGetCommentsForComparedCommit` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetCommentsForComparedCommit.cs` |
| `GetCommentsForComparedCommitError` | `src/AmazonCodecommit/Errors/GetCommentsForComparedCommitError.cs` |

### GetCommentsForPullRequest

- **Auth**: `options.Sigv4`
- **Signature**: `GetCommentsForPullRequest(GetCommentsForPullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetCommentsForPullRequestError>> GetCommentsForPullRequestAsResult(GetCommentsForPullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCommentsForPullRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCommentsForPullRequest` | `src/AmazonCodecommit/Requests/CommentApi/GetCommentsForPullRequest.cs` |
| `XAmzTargetGetCommentsForPullRequest` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetCommentsForPullRequest.cs` |
| `GetCommentsForPullRequestError` | `src/AmazonCodecommit/Errors/GetCommentsForPullRequestError.cs` |

### UpdateComment

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateComment(UpdateCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateCommentError>> UpdateCommentAsResult(UpdateCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCommentRequest` | `src/AmazonCodecommit/Requests/CommentApi/UpdateCommentRequest.cs` |
| `XAmzTargetUpdateComment` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUpdateComment.cs` |
| `UpdateCommentError` | `src/AmazonCodecommit/Errors/UpdateCommentError.cs` |

