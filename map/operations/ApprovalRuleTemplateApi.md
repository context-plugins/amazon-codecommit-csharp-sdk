<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApprovalRuleTemplateApi — operations

Accessor: `client.ApprovalRuleTemplateApi` · Source: `src/AmazonCodecommit/Api/ApprovalRuleTemplateApi.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateApprovalRuleTemplateWithRepository

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateApprovalRuleTemplateWithRepository(AssociateApprovalRuleTemplateWithRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateApprovalRuleTemplateWithRepositoryError>> AssociateApprovalRuleTemplateWithRepositoryAsResult(AssociateApprovalRuleTemplateWithRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateApprovalRuleTemplateWithRepositoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateApprovalRuleTemplateWithRepositoryRequest` | `src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/AssociateApprovalRuleTemplateWithRepositoryRequest.cs` |
| `XAmzTarget` | `src/AmazonCodecommit/Models/Enums/XAmzTarget.cs` |
| `AssociateApprovalRuleTemplateWithRepositoryError` | `src/AmazonCodecommit/Errors/AssociateApprovalRuleTemplateWithRepositoryError.cs` |

### BatchAssociateApprovalRuleTemplateWithRepositories

- **Auth**: `options.Sigv4`
- **Signature**: `BatchAssociateApprovalRuleTemplateWithRepositories(BatchAssociateApprovalRuleTemplateWithRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchAssociateApprovalRuleTemplateWithRepositoriesApiError>> BatchAssociateApprovalRuleTemplateWithRepositoriesAsResult(BatchAssociateApprovalRuleTemplateWithRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchAssociateApprovalRuleTemplateWithRepositoriesApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchAssociateApprovalRuleTemplateWithRepositoriesRequest` | `src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/BatchAssociateApprovalRuleTemplateWithRepositoriesRequest.cs` |
| `XAmzTargetBatchAssociateApprovalRuleTemplateWithRepositories` | `src/AmazonCodecommit/Models/Enums/XAmzTargetBatchAssociateApprovalRuleTemplateWithRepositories.cs` |
| `BatchAssociateApprovalRuleTemplateWithRepositoriesApiError` | `src/AmazonCodecommit/Errors/BatchAssociateApprovalRuleTemplateWithRepositoriesApiError.cs` |

### BatchDisassociateApprovalRuleTemplateFromRepositories

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDisassociateApprovalRuleTemplateFromRepositories(BatchDisassociateApprovalRuleTemplateFromRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchDisassociateApprovalRuleTemplateFromRepositoriesApiError>> BatchDisassociateApprovalRuleTemplateFromRepositoriesAsResult(BatchDisassociateApprovalRuleTemplateFromRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDisassociateApprovalRuleTemplateFromRepositoriesApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDisassociateApprovalRuleTemplateFromRepositoriesRequest` | `src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/BatchDisassociateApprovalRuleTemplateFromRepositoriesRequest.cs` |
| `XAmzTargetBatchDisassociateApprovalRuleTemplateFromRepositories` | `src/AmazonCodecommit/Models/Enums/XAmzTargetBatchDisassociateApprovalRuleTemplateFromRepositories.cs` |
| `BatchDisassociateApprovalRuleTemplateFromRepositoriesApiError` | `src/AmazonCodecommit/Errors/BatchDisassociateApprovalRuleTemplateFromRepositoriesApiError.cs` |

### CreateApprovalRuleTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApprovalRuleTemplate(CreateApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateApprovalRuleTemplateError>> CreateApprovalRuleTemplateAsResult(CreateApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateApprovalRuleTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApprovalRuleTemplateRequest` | `src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/CreateApprovalRuleTemplateRequest.cs` |
| `XAmzTargetCreateApprovalRuleTemplate` | `src/AmazonCodecommit/Models/Enums/XAmzTargetCreateApprovalRuleTemplate.cs` |
| `CreateApprovalRuleTemplateError` | `src/AmazonCodecommit/Errors/CreateApprovalRuleTemplateError.cs` |

### DeleteApprovalRuleTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApprovalRuleTemplate(DeleteApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteApprovalRuleTemplateError>> DeleteApprovalRuleTemplateAsResult(DeleteApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteApprovalRuleTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApprovalRuleTemplateRequest` | `src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/DeleteApprovalRuleTemplateRequest.cs` |
| `XAmzTargetDeleteApprovalRuleTemplate` | `src/AmazonCodecommit/Models/Enums/XAmzTargetDeleteApprovalRuleTemplate.cs` |
| `DeleteApprovalRuleTemplateError` | `src/AmazonCodecommit/Errors/DeleteApprovalRuleTemplateError.cs` |

### DisassociateApprovalRuleTemplateFromRepository

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateApprovalRuleTemplateFromRepository(DisassociateApprovalRuleTemplateFromRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisassociateApprovalRuleTemplateFromRepositoryError>> DisassociateApprovalRuleTemplateFromRepositoryAsResult(DisassociateApprovalRuleTemplateFromRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateApprovalRuleTemplateFromRepositoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateApprovalRuleTemplateFromRepositoryRequest` | `src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/DisassociateApprovalRuleTemplateFromRepositoryRequest.cs` |
| `XAmzTargetDisassociateApprovalRuleTemplateFromRepository` | `src/AmazonCodecommit/Models/Enums/XAmzTargetDisassociateApprovalRuleTemplateFromRepository.cs` |
| `DisassociateApprovalRuleTemplateFromRepositoryError` | `src/AmazonCodecommit/Errors/DisassociateApprovalRuleTemplateFromRepositoryError.cs` |

### GetApprovalRuleTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `GetApprovalRuleTemplate(GetApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetApprovalRuleTemplateError>> GetApprovalRuleTemplateAsResult(GetApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetApprovalRuleTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApprovalRuleTemplateRequest` | `src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/GetApprovalRuleTemplateRequest.cs` |
| `XAmzTargetGetApprovalRuleTemplate` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetApprovalRuleTemplate.cs` |
| `GetApprovalRuleTemplateError` | `src/AmazonCodecommit/Errors/GetApprovalRuleTemplateError.cs` |

### ListApprovalRuleTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `ListApprovalRuleTemplates(ListApprovalRuleTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListApprovalRuleTemplatesError>> ListApprovalRuleTemplatesAsResult(ListApprovalRuleTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListApprovalRuleTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApprovalRuleTemplatesRequest` | `src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/ListApprovalRuleTemplatesRequest.cs` |
| `XAmzTargetListApprovalRuleTemplates` | `src/AmazonCodecommit/Models/Enums/XAmzTargetListApprovalRuleTemplates.cs` |
| `ListApprovalRuleTemplatesError` | `src/AmazonCodecommit/Errors/ListApprovalRuleTemplatesError.cs` |

