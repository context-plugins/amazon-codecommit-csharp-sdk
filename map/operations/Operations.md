<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonCodecommit/Api/Operations.cs` · 44 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePullRequestApprovalRule

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePullRequestApprovalRule(CreatePullRequestApprovalRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreatePullRequestApprovalRuleError>> CreatePullRequestApprovalRuleAsResult(CreatePullRequestApprovalRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePullRequestApprovalRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePullRequestApprovalRuleRequest` | `src/AmazonCodecommit/Requests/Operations/CreatePullRequestApprovalRuleRequest.cs` |
| `XAmzTargetCreatePullRequestApprovalRule` | `src/AmazonCodecommit/Models/Enums/XAmzTargetCreatePullRequestApprovalRule.cs` |
| `CreatePullRequestApprovalRuleError` | `src/AmazonCodecommit/Errors/CreatePullRequestApprovalRuleError.cs` |

### CreateUnreferencedMergeCommit

- **Auth**: `options.Sigv4`
- **Signature**: `CreateUnreferencedMergeCommit(CreateUnreferencedMergeCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateUnreferencedMergeCommitError>> CreateUnreferencedMergeCommitAsResult(CreateUnreferencedMergeCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateUnreferencedMergeCommitError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUnreferencedMergeCommitRequest` | `src/AmazonCodecommit/Requests/Operations/CreateUnreferencedMergeCommitRequest.cs` |
| `XAmzTargetCreateUnreferencedMergeCommit` | `src/AmazonCodecommit/Models/Enums/XAmzTargetCreateUnreferencedMergeCommit.cs` |
| `CreateUnreferencedMergeCommitError` | `src/AmazonCodecommit/Errors/CreateUnreferencedMergeCommitError.cs` |

### DeleteCommentContent

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCommentContent(DeleteCommentContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteCommentContentError>> DeleteCommentContentAsResult(DeleteCommentContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCommentContentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCommentContentRequest` | `src/AmazonCodecommit/Requests/Operations/DeleteCommentContentRequest.cs` |
| `XAmzTargetDeleteCommentContent` | `src/AmazonCodecommit/Models/Enums/XAmzTargetDeleteCommentContent.cs` |
| `DeleteCommentContentError` | `src/AmazonCodecommit/Errors/DeleteCommentContentError.cs` |

### DeletePullRequestApprovalRule

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePullRequestApprovalRule(DeletePullRequestApprovalRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeletePullRequestApprovalRuleError>> DeletePullRequestApprovalRuleAsResult(DeletePullRequestApprovalRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePullRequestApprovalRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePullRequestApprovalRuleRequest` | `src/AmazonCodecommit/Requests/Operations/DeletePullRequestApprovalRuleRequest.cs` |
| `XAmzTargetDeletePullRequestApprovalRule` | `src/AmazonCodecommit/Models/Enums/XAmzTargetDeletePullRequestApprovalRule.cs` |
| `DeletePullRequestApprovalRuleError` | `src/AmazonCodecommit/Errors/DeletePullRequestApprovalRuleError.cs` |

### DescribePullRequestEvents

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePullRequestEvents(DescribePullRequestEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribePullRequestEventsError>> DescribePullRequestEventsAsResult(DescribePullRequestEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePullRequestEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePullRequestEventsRequest` | `src/AmazonCodecommit/Requests/Operations/DescribePullRequestEventsRequest.cs` |
| `XAmzTargetDescribePullRequestEvents` | `src/AmazonCodecommit/Models/Enums/XAmzTargetDescribePullRequestEvents.cs` |
| `DescribePullRequestEventsError` | `src/AmazonCodecommit/Errors/DescribePullRequestEventsError.cs` |

### EvaluatePullRequestApprovalRules

- **Auth**: `options.Sigv4`
- **Signature**: `EvaluatePullRequestApprovalRules(EvaluatePullRequestApprovalRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, EvaluatePullRequestApprovalRulesError>> EvaluatePullRequestApprovalRulesAsResult(EvaluatePullRequestApprovalRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EvaluatePullRequestApprovalRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EvaluatePullRequestApprovalRulesRequest` | `src/AmazonCodecommit/Requests/Operations/EvaluatePullRequestApprovalRulesRequest.cs` |
| `XAmzTargetAwsCodeCommitOperationsApi` | `src/AmazonCodecommit/Models/Enums/XAmzTargetAwsCodeCommitOperationsApi.cs` |
| `EvaluatePullRequestApprovalRulesError` | `src/AmazonCodecommit/Errors/EvaluatePullRequestApprovalRulesError.cs` |

### GetBlob

- **Auth**: `options.Sigv4`
- **Signature**: `GetBlob(GetBlobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetBlobError>> GetBlobAsResult(GetBlobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBlobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBlobRequest` | `src/AmazonCodecommit/Requests/Operations/GetBlobRequest.cs` |
| `XAmzTargetGetBlob` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetBlob.cs` |
| `GetBlobError` | `src/AmazonCodecommit/Errors/GetBlobError.cs` |

### GetBlobDifferences

- **Auth**: `options.Sigv4`
- **Signature**: `GetBlobDifferences(GetBlobDifferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetBlobDifferencesError>> GetBlobDifferencesAsResult(GetBlobDifferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBlobDifferencesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBlobDifferencesRequest` | `src/AmazonCodecommit/Requests/Operations/GetBlobDifferencesRequest.cs` |
| `XAmzTargetGetBlobDifferences` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetBlobDifferences.cs` |
| `GetBlobDifferencesError` | `src/AmazonCodecommit/Errors/GetBlobDifferencesError.cs` |

### GetCommentReactions

- **Auth**: `options.Sigv4`
- **Signature**: `GetCommentReactions(GetCommentReactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetCommentReactionsError>> GetCommentReactionsAsResult(GetCommentReactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCommentReactionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCommentReactionsRequest` | `src/AmazonCodecommit/Requests/Operations/GetCommentReactionsRequest.cs` |
| `XAmzTargetGetCommentReactions` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetCommentReactions.cs` |
| `GetCommentReactionsError` | `src/AmazonCodecommit/Errors/GetCommentReactionsError.cs` |

### GetDifferences

- **Auth**: `options.Sigv4`
- **Signature**: `GetDifferences(GetDifferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDifferencesError>> GetDifferencesAsResult(GetDifferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDifferencesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDifferencesRequest` | `src/AmazonCodecommit/Requests/Operations/GetDifferencesRequest.cs` |
| `XAmzTargetGetDifferences` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetDifferences.cs` |
| `GetDifferencesError` | `src/AmazonCodecommit/Errors/GetDifferencesError.cs` |

### GetFolder

- **Auth**: `options.Sigv4`
- **Signature**: `GetFolder(GetFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetFolderError>> GetFolderAsResult(GetFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFolderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFolderRequest` | `src/AmazonCodecommit/Requests/Operations/GetFolderRequest.cs` |
| `XAmzTargetGetFolder` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetFolder.cs` |
| `GetFolderError` | `src/AmazonCodecommit/Errors/GetFolderError.cs` |

### GetMergeCommit

- **Auth**: `options.Sigv4`
- **Signature**: `GetMergeCommit(GetMergeCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetMergeCommitError>> GetMergeCommitAsResult(GetMergeCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMergeCommitError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMergeCommitRequest` | `src/AmazonCodecommit/Requests/Operations/GetMergeCommitRequest.cs` |
| `XAmzTargetGetMergeCommit` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetMergeCommit.cs` |
| `GetMergeCommitError` | `src/AmazonCodecommit/Errors/GetMergeCommitError.cs` |

### GetMergeOptions

- **Auth**: `options.Sigv4`
- **Signature**: `GetMergeOptions(GetMergeOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetMergeOptionsError>> GetMergeOptionsAsResult(GetMergeOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMergeOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMergeOptionsRequest` | `src/AmazonCodecommit/Requests/Operations/GetMergeOptionsRequest.cs` |
| `XAmzTargetGetMergeOptions` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetMergeOptions.cs` |
| `GetMergeOptionsError` | `src/AmazonCodecommit/Errors/GetMergeOptionsError.cs` |

### GetPullRequestApprovalStates

- **Auth**: `options.Sigv4`
- **Signature**: `GetPullRequestApprovalStates(GetPullRequestApprovalStatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPullRequestApprovalStatesError>> GetPullRequestApprovalStatesAsResult(GetPullRequestApprovalStatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPullRequestApprovalStatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPullRequestApprovalStatesRequest` | `src/AmazonCodecommit/Requests/Operations/GetPullRequestApprovalStatesRequest.cs` |
| `XAmzTargetGetPullRequestApprovalStates` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetPullRequestApprovalStates.cs` |
| `GetPullRequestApprovalStatesError` | `src/AmazonCodecommit/Errors/GetPullRequestApprovalStatesError.cs` |

### GetPullRequestOverrideState

- **Auth**: `options.Sigv4`
- **Signature**: `GetPullRequestOverrideState(GetPullRequestOverrideStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPullRequestOverrideStateError>> GetPullRequestOverrideStateAsResult(GetPullRequestOverrideStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPullRequestOverrideStateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPullRequestOverrideStateRequest` | `src/AmazonCodecommit/Requests/Operations/GetPullRequestOverrideStateRequest.cs` |
| `XAmzTargetGetPullRequestOverrideState` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetPullRequestOverrideState.cs` |
| `GetPullRequestOverrideStateError` | `src/AmazonCodecommit/Errors/GetPullRequestOverrideStateError.cs` |

### ListAssociatedApprovalRuleTemplatesForRepository

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssociatedApprovalRuleTemplatesForRepository(ListAssociatedApprovalRuleTemplatesForRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAssociatedApprovalRuleTemplatesForRepositoryError>> ListAssociatedApprovalRuleTemplatesForRepositoryAsResult(ListAssociatedApprovalRuleTemplatesForRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssociatedApprovalRuleTemplatesForRepositoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssociatedApprovalRuleTemplatesForRepositoryRequest` | `src/AmazonCodecommit/Requests/Operations/ListAssociatedApprovalRuleTemplatesForRepositoryRequest.cs` |
| `XAmzTargetListAssociatedApprovalRuleTemplatesForRepository` | `src/AmazonCodecommit/Models/Enums/XAmzTargetListAssociatedApprovalRuleTemplatesForRepository.cs` |
| `ListAssociatedApprovalRuleTemplatesForRepositoryError` | `src/AmazonCodecommit/Errors/ListAssociatedApprovalRuleTemplatesForRepositoryError.cs` |

### ListBranches

- **Auth**: `options.Sigv4`
- **Signature**: `ListBranches(ListBranchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListBranchesError>> ListBranchesAsResult(ListBranchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBranchesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBranchesRequest` | `src/AmazonCodecommit/Requests/Operations/ListBranchesRequest.cs` |
| `XAmzTargetListBranches` | `src/AmazonCodecommit/Models/Enums/XAmzTargetListBranches.cs` |
| `ListBranchesError` | `src/AmazonCodecommit/Errors/ListBranchesError.cs` |

### ListFileCommitHistory

- **Auth**: `options.Sigv4`
- **Signature**: `ListFileCommitHistory(ListFileCommitHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListFileCommitHistoryError>> ListFileCommitHistoryAsResult(ListFileCommitHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFileCommitHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFileCommitHistoryOperationRequest` | `src/AmazonCodecommit/Requests/Operations/ListFileCommitHistoryOperationRequest.cs` |
| `XAmzTargetListFileCommitHistory` | `src/AmazonCodecommit/Models/Enums/XAmzTargetListFileCommitHistory.cs` |
| `ListFileCommitHistoryError` | `src/AmazonCodecommit/Errors/ListFileCommitHistoryError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonCodecommit/Requests/Operations/ListTagsForResourceRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonCodecommit/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonCodecommit/Errors/ListTagsForResourceError.cs` |

### MergeBranchesByFastForward

- **Auth**: `options.Sigv4`
- **Signature**: `MergeBranchesByFastForward(MergeBranchesByFastForwardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, MergeBranchesByFastForwardError>> MergeBranchesByFastForwardAsResult(MergeBranchesByFastForwardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MergeBranchesByFastForwardError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MergeBranchesByFastForwardRequest` | `src/AmazonCodecommit/Requests/Operations/MergeBranchesByFastForwardRequest.cs` |
| `XAmzTargetMergeBranchesByFastForward` | `src/AmazonCodecommit/Models/Enums/XAmzTargetMergeBranchesByFastForward.cs` |
| `MergeBranchesByFastForwardError` | `src/AmazonCodecommit/Errors/MergeBranchesByFastForwardError.cs` |

### MergeBranchesBySquash

- **Auth**: `options.Sigv4`
- **Signature**: `MergeBranchesBySquash(MergeBranchesBySquashRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, MergeBranchesBySquashError>> MergeBranchesBySquashAsResult(MergeBranchesBySquashRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MergeBranchesBySquashError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MergeBranchesBySquashRequest` | `src/AmazonCodecommit/Requests/Operations/MergeBranchesBySquashRequest.cs` |
| `XAmzTargetMergeBranchesBySquash` | `src/AmazonCodecommit/Models/Enums/XAmzTargetMergeBranchesBySquash.cs` |
| `MergeBranchesBySquashError` | `src/AmazonCodecommit/Errors/MergeBranchesBySquashError.cs` |

### MergeBranchesByThreeWay

- **Auth**: `options.Sigv4`
- **Signature**: `MergeBranchesByThreeWay(MergeBranchesByThreeWayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, MergeBranchesByThreeWayError>> MergeBranchesByThreeWayAsResult(MergeBranchesByThreeWayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MergeBranchesByThreeWayError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MergeBranchesByThreeWayRequest` | `src/AmazonCodecommit/Requests/Operations/MergeBranchesByThreeWayRequest.cs` |
| `XAmzTargetMergeBranchesByThreeWay` | `src/AmazonCodecommit/Models/Enums/XAmzTargetMergeBranchesByThreeWay.cs` |
| `MergeBranchesByThreeWayError` | `src/AmazonCodecommit/Errors/MergeBranchesByThreeWayError.cs` |

### MergePullRequestByFastForward

- **Auth**: `options.Sigv4`
- **Signature**: `MergePullRequestByFastForward(MergePullRequestByFastForwardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, MergePullRequestByFastForwardError>> MergePullRequestByFastForwardAsResult(MergePullRequestByFastForwardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MergePullRequestByFastForwardError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MergePullRequestByFastForwardRequest` | `src/AmazonCodecommit/Requests/Operations/MergePullRequestByFastForwardRequest.cs` |
| `XAmzTargetMergePullRequestByFastForward` | `src/AmazonCodecommit/Models/Enums/XAmzTargetMergePullRequestByFastForward.cs` |
| `MergePullRequestByFastForwardError` | `src/AmazonCodecommit/Errors/MergePullRequestByFastForwardError.cs` |

### MergePullRequestBySquash

- **Auth**: `options.Sigv4`
- **Signature**: `MergePullRequestBySquash(MergePullRequestBySquashRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, MergePullRequestBySquashError>> MergePullRequestBySquashAsResult(MergePullRequestBySquashRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MergePullRequestBySquashError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MergePullRequestBySquashRequest` | `src/AmazonCodecommit/Requests/Operations/MergePullRequestBySquashRequest.cs` |
| `XAmzTargetMergePullRequestBySquash` | `src/AmazonCodecommit/Models/Enums/XAmzTargetMergePullRequestBySquash.cs` |
| `MergePullRequestBySquashError` | `src/AmazonCodecommit/Errors/MergePullRequestBySquashError.cs` |

### MergePullRequestByThreeWay

- **Auth**: `options.Sigv4`
- **Signature**: `MergePullRequestByThreeWay(MergePullRequestByThreeWayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, MergePullRequestByThreeWayError>> MergePullRequestByThreeWayAsResult(MergePullRequestByThreeWayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MergePullRequestByThreeWayError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MergePullRequestByThreeWayRequest` | `src/AmazonCodecommit/Requests/Operations/MergePullRequestByThreeWayRequest.cs` |
| `XAmzTargetMergePullRequestByThreeWay` | `src/AmazonCodecommit/Models/Enums/XAmzTargetMergePullRequestByThreeWay.cs` |
| `MergePullRequestByThreeWayError` | `src/AmazonCodecommit/Errors/MergePullRequestByThreeWayError.cs` |

### OverridePullRequestApprovalRules

- **Auth**: `options.Sigv4`
- **Signature**: `OverridePullRequestApprovalRules(OverridePullRequestApprovalRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, OverridePullRequestApprovalRulesError>> OverridePullRequestApprovalRulesAsResult(OverridePullRequestApprovalRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<OverridePullRequestApprovalRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OverridePullRequestApprovalRulesRequest` | `src/AmazonCodecommit/Requests/Operations/OverridePullRequestApprovalRulesRequest.cs` |
| `XAmzTargetOverridePullRequestApprovalRules` | `src/AmazonCodecommit/Models/Enums/XAmzTargetOverridePullRequestApprovalRules.cs` |
| `OverridePullRequestApprovalRulesError` | `src/AmazonCodecommit/Errors/OverridePullRequestApprovalRulesError.cs` |

### PostCommentForComparedCommit

- **Auth**: `options.Sigv4`
- **Signature**: `PostCommentForComparedCommit(PostCommentForComparedCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PostCommentForComparedCommitError>> PostCommentForComparedCommitAsResult(PostCommentForComparedCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostCommentForComparedCommitError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostCommentForComparedCommitRequest` | `src/AmazonCodecommit/Requests/Operations/PostCommentForComparedCommitRequest.cs` |
| `XAmzTargetPostCommentForComparedCommit` | `src/AmazonCodecommit/Models/Enums/XAmzTargetPostCommentForComparedCommit.cs` |
| `PostCommentForComparedCommitError` | `src/AmazonCodecommit/Errors/PostCommentForComparedCommitError.cs` |

### PostCommentForPullRequest

- **Auth**: `options.Sigv4`
- **Signature**: `PostCommentForPullRequest(PostCommentForPullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PostCommentForPullRequestError>> PostCommentForPullRequestAsResult(PostCommentForPullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostCommentForPullRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostCommentForPullRequest` | `src/AmazonCodecommit/Requests/Operations/PostCommentForPullRequest.cs` |
| `XAmzTargetPostCommentForPullRequest` | `src/AmazonCodecommit/Models/Enums/XAmzTargetPostCommentForPullRequest.cs` |
| `PostCommentForPullRequestError` | `src/AmazonCodecommit/Errors/PostCommentForPullRequestError.cs` |

### PostCommentReply

- **Auth**: `options.Sigv4`
- **Signature**: `PostCommentReply(PostCommentReplyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PostCommentReplyError>> PostCommentReplyAsResult(PostCommentReplyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostCommentReplyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostCommentReplyRequest` | `src/AmazonCodecommit/Requests/Operations/PostCommentReplyRequest.cs` |
| `XAmzTargetPostCommentReply` | `src/AmazonCodecommit/Models/Enums/XAmzTargetPostCommentReply.cs` |
| `PostCommentReplyError` | `src/AmazonCodecommit/Errors/PostCommentReplyError.cs` |

### PutCommentReaction

- **Auth**: `options.Sigv4`
- **Signature**: `PutCommentReaction(PutCommentReactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutCommentReactionError>> PutCommentReactionAsResult(PutCommentReactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutCommentReactionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutCommentReactionRequest` | `src/AmazonCodecommit/Requests/Operations/PutCommentReactionRequest.cs` |
| `XAmzTargetPutCommentReaction` | `src/AmazonCodecommit/Models/Enums/XAmzTargetPutCommentReaction.cs` |
| `PutCommentReactionError` | `src/AmazonCodecommit/Errors/PutCommentReactionError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonCodecommit/Requests/Operations/TagResourceRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonCodecommit/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonCodecommit/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonCodecommit/Requests/Operations/UntagResourceRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonCodecommit/Errors/UntagResourceError.cs` |

### UpdateApprovalRuleTemplateContent

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApprovalRuleTemplateContent(UpdateApprovalRuleTemplateContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateApprovalRuleTemplateContentError>> UpdateApprovalRuleTemplateContentAsResult(UpdateApprovalRuleTemplateContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateApprovalRuleTemplateContentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApprovalRuleTemplateContentRequest` | `src/AmazonCodecommit/Requests/Operations/UpdateApprovalRuleTemplateContentRequest.cs` |
| `XAmzTargetUpdateApprovalRuleTemplateContent` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUpdateApprovalRuleTemplateContent.cs` |
| `UpdateApprovalRuleTemplateContentError` | `src/AmazonCodecommit/Errors/UpdateApprovalRuleTemplateContentError.cs` |

### UpdateApprovalRuleTemplateDescription

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApprovalRuleTemplateDescription(UpdateApprovalRuleTemplateDescriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateApprovalRuleTemplateDescriptionError>> UpdateApprovalRuleTemplateDescriptionAsResult(UpdateApprovalRuleTemplateDescriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateApprovalRuleTemplateDescriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApprovalRuleTemplateDescriptionRequest` | `src/AmazonCodecommit/Requests/Operations/UpdateApprovalRuleTemplateDescriptionRequest.cs` |
| `XAmzTargetUpdateApprovalRuleTemplateDescription` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUpdateApprovalRuleTemplateDescription.cs` |
| `UpdateApprovalRuleTemplateDescriptionError` | `src/AmazonCodecommit/Errors/UpdateApprovalRuleTemplateDescriptionError.cs` |

### UpdateApprovalRuleTemplateName

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApprovalRuleTemplateName(UpdateApprovalRuleTemplateNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateApprovalRuleTemplateNameError>> UpdateApprovalRuleTemplateNameAsResult(UpdateApprovalRuleTemplateNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateApprovalRuleTemplateNameError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApprovalRuleTemplateNameRequest` | `src/AmazonCodecommit/Requests/Operations/UpdateApprovalRuleTemplateNameRequest.cs` |
| `XAmzTargetUpdateApprovalRuleTemplateName` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUpdateApprovalRuleTemplateName.cs` |
| `UpdateApprovalRuleTemplateNameError` | `src/AmazonCodecommit/Errors/UpdateApprovalRuleTemplateNameError.cs` |

### UpdateDefaultBranch

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDefaultBranch(UpdateDefaultBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateDefaultBranchError>> UpdateDefaultBranchAsResult(UpdateDefaultBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDefaultBranchError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDefaultBranchRequest` | `src/AmazonCodecommit/Requests/Operations/UpdateDefaultBranchRequest.cs` |
| `XAmzTargetUpdateDefaultBranch` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUpdateDefaultBranch.cs` |
| `UpdateDefaultBranchError` | `src/AmazonCodecommit/Errors/UpdateDefaultBranchError.cs` |

### UpdatePullRequestApprovalRuleContent

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePullRequestApprovalRuleContent(UpdatePullRequestApprovalRuleContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdatePullRequestApprovalRuleContentError>> UpdatePullRequestApprovalRuleContentAsResult(UpdatePullRequestApprovalRuleContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePullRequestApprovalRuleContentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePullRequestApprovalRuleContentRequest` | `src/AmazonCodecommit/Requests/Operations/UpdatePullRequestApprovalRuleContentRequest.cs` |
| `XAmzTargetUpdatePullRequestApprovalRuleContent` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUpdatePullRequestApprovalRuleContent.cs` |
| `UpdatePullRequestApprovalRuleContentError` | `src/AmazonCodecommit/Errors/UpdatePullRequestApprovalRuleContentError.cs` |

### UpdatePullRequestApprovalState

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePullRequestApprovalState(UpdatePullRequestApprovalStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdatePullRequestApprovalStateError>> UpdatePullRequestApprovalStateAsResult(UpdatePullRequestApprovalStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePullRequestApprovalStateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePullRequestApprovalStateRequest` | `src/AmazonCodecommit/Requests/Operations/UpdatePullRequestApprovalStateRequest.cs` |
| `XAmzTargetUpdatePullRequestApprovalState` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUpdatePullRequestApprovalState.cs` |
| `UpdatePullRequestApprovalStateError` | `src/AmazonCodecommit/Errors/UpdatePullRequestApprovalStateError.cs` |

### UpdatePullRequestDescription

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePullRequestDescription(UpdatePullRequestDescriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdatePullRequestDescriptionError>> UpdatePullRequestDescriptionAsResult(UpdatePullRequestDescriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePullRequestDescriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePullRequestDescriptionRequest` | `src/AmazonCodecommit/Requests/Operations/UpdatePullRequestDescriptionRequest.cs` |
| `XAmzTargetUpdatePullRequestDescription` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUpdatePullRequestDescription.cs` |
| `UpdatePullRequestDescriptionError` | `src/AmazonCodecommit/Errors/UpdatePullRequestDescriptionError.cs` |

### UpdatePullRequestStatus

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePullRequestStatus(UpdatePullRequestStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdatePullRequestStatusError>> UpdatePullRequestStatusAsResult(UpdatePullRequestStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePullRequestStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePullRequestStatusRequest` | `src/AmazonCodecommit/Requests/Operations/UpdatePullRequestStatusRequest.cs` |
| `XAmzTargetUpdatePullRequestStatus` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUpdatePullRequestStatus.cs` |
| `UpdatePullRequestStatusError` | `src/AmazonCodecommit/Errors/UpdatePullRequestStatusError.cs` |

### UpdatePullRequestTitle

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePullRequestTitle(UpdatePullRequestTitleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdatePullRequestTitleError>> UpdatePullRequestTitleAsResult(UpdatePullRequestTitleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePullRequestTitleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePullRequestTitleRequest` | `src/AmazonCodecommit/Requests/Operations/UpdatePullRequestTitleRequest.cs` |
| `XAmzTargetUpdatePullRequestTitle` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUpdatePullRequestTitle.cs` |
| `UpdatePullRequestTitleError` | `src/AmazonCodecommit/Errors/UpdatePullRequestTitleError.cs` |

### UpdateRepositoryDescription

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRepositoryDescription(UpdateRepositoryDescriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateRepositoryDescriptionError>> UpdateRepositoryDescriptionAsResult(UpdateRepositoryDescriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRepositoryDescriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRepositoryDescriptionRequest` | `src/AmazonCodecommit/Requests/Operations/UpdateRepositoryDescriptionRequest.cs` |
| `XAmzTargetUpdateRepositoryDescription` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUpdateRepositoryDescription.cs` |
| `UpdateRepositoryDescriptionError` | `src/AmazonCodecommit/Errors/UpdateRepositoryDescriptionError.cs` |

### UpdateRepositoryEncryptionKey

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRepositoryEncryptionKey(UpdateRepositoryEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateRepositoryEncryptionKeyError>> UpdateRepositoryEncryptionKeyAsResult(UpdateRepositoryEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRepositoryEncryptionKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRepositoryEncryptionKeyRequest` | `src/AmazonCodecommit/Requests/Operations/UpdateRepositoryEncryptionKeyRequest.cs` |
| `XAmzTargetUpdateRepositoryEncryptionKey` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUpdateRepositoryEncryptionKey.cs` |
| `UpdateRepositoryEncryptionKeyError` | `src/AmazonCodecommit/Errors/UpdateRepositoryEncryptionKeyError.cs` |

### UpdateRepositoryName

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRepositoryName(UpdateRepositoryNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateRepositoryNameError>> UpdateRepositoryNameAsResult(UpdateRepositoryNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRepositoryNameError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRepositoryNameRequest` | `src/AmazonCodecommit/Requests/Operations/UpdateRepositoryNameRequest.cs` |
| `XAmzTargetUpdateRepositoryName` | `src/AmazonCodecommit/Models/Enums/XAmzTargetUpdateRepositoryName.cs` |
| `UpdateRepositoryNameError` | `src/AmazonCodecommit/Errors/UpdateRepositoryNameError.cs` |

