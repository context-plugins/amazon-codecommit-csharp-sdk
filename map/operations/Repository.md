<!-- Generated file — do not edit; regenerated with the SDK. -->

# Repository — operations

Accessor: `client.Repository` · Source: `src/AmazonCodecommit/Api/Repository.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetRepositories

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetRepositories(BatchGetRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetRepositoriesApiError>> BatchGetRepositoriesAsResult(BatchGetRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetRepositoriesApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetRepositoriesRequest` | `src/AmazonCodecommit/Requests/Repository/BatchGetRepositoriesRequest.cs` |
| `XAmzTargetAwsCodeCommitRepositoryApi` | `src/AmazonCodecommit/Models/Enums/XAmzTargetAwsCodeCommitRepositoryApi.cs` |
| `BatchGetRepositoriesApiError` | `src/AmazonCodecommit/Errors/BatchGetRepositoriesApiError.cs` |

### CreateRepository

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRepository(CreateRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateRepositoryError>> CreateRepositoryAsResult(CreateRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRepositoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRepositoryRequest` | `src/AmazonCodecommit/Requests/Repository/CreateRepositoryRequest.cs` |
| `XAmzTargetCreateRepository` | `src/AmazonCodecommit/Models/Enums/XAmzTargetCreateRepository.cs` |
| `CreateRepositoryError` | `src/AmazonCodecommit/Errors/CreateRepositoryError.cs` |

### DeleteRepository

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRepository(DeleteRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteRepositoryError>> DeleteRepositoryAsResult(DeleteRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRepositoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRepositoryRequest` | `src/AmazonCodecommit/Requests/Repository/DeleteRepositoryRequest.cs` |
| `XAmzTargetDeleteRepository` | `src/AmazonCodecommit/Models/Enums/XAmzTargetDeleteRepository.cs` |
| `DeleteRepositoryError` | `src/AmazonCodecommit/Errors/DeleteRepositoryError.cs` |

### GetRepository

- **Auth**: `options.Sigv4`
- **Signature**: `GetRepository(GetRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetRepositoryError>> GetRepositoryAsResult(GetRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRepositoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRepositoryRequest` | `src/AmazonCodecommit/Requests/Repository/GetRepositoryRequest.cs` |
| `XAmzTargetGetRepository` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetRepository.cs` |
| `GetRepositoryError` | `src/AmazonCodecommit/Errors/GetRepositoryError.cs` |

### ListRepositories

- **Auth**: `options.Sigv4`
- **Signature**: `ListRepositories(ListRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListRepositoriesError>> ListRepositoriesAsResult(ListRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRepositoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRepositoriesRequest` | `src/AmazonCodecommit/Requests/Repository/ListRepositoriesRequest.cs` |
| `XAmzTargetListRepositories` | `src/AmazonCodecommit/Models/Enums/XAmzTargetListRepositories.cs` |
| `ListRepositoriesError` | `src/AmazonCodecommit/Errors/ListRepositoriesError.cs` |

### ListRepositoriesForApprovalRuleTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `ListRepositoriesForApprovalRuleTemplate(ListRepositoriesForApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListRepositoriesForApprovalRuleTemplateError>> ListRepositoriesForApprovalRuleTemplateAsResult(ListRepositoriesForApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRepositoriesForApprovalRuleTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRepositoriesForApprovalRuleTemplateRequest` | `src/AmazonCodecommit/Requests/Repository/ListRepositoriesForApprovalRuleTemplateRequest.cs` |
| `XAmzTargetListRepositoriesForApprovalRuleTemplate` | `src/AmazonCodecommit/Models/Enums/XAmzTargetListRepositoriesForApprovalRuleTemplate.cs` |
| `ListRepositoriesForApprovalRuleTemplateError` | `src/AmazonCodecommit/Errors/ListRepositoriesForApprovalRuleTemplateError.cs` |

