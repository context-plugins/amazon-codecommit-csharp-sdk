<!-- Generated file — do not edit; regenerated with the SDK. -->

# RepositoryTriggerApi — operations

Accessor: `client.RepositoryTriggerApi` · Source: `src/AmazonCodecommit/Api/RepositoryTriggerApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRepositoryTriggers

- **Auth**: `options.Sigv4`
- **Signature**: `GetRepositoryTriggers(GetRepositoryTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetRepositoryTriggersError>> GetRepositoryTriggersAsResult(GetRepositoryTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRepositoryTriggersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRepositoryTriggersRequest` | `src/AmazonCodecommit/Requests/RepositoryTriggerApi/GetRepositoryTriggersRequest.cs` |
| `XAmzTargetAwsCodeCommitRepositoryTriggerApi` | `src/AmazonCodecommit/Models/Enums/XAmzTargetAwsCodeCommitRepositoryTriggerApi.cs` |
| `GetRepositoryTriggersError` | `src/AmazonCodecommit/Errors/GetRepositoryTriggersError.cs` |

### PutRepositoryTriggers

- **Auth**: `options.Sigv4`
- **Signature**: `PutRepositoryTriggers(PutRepositoryTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutRepositoryTriggersError>> PutRepositoryTriggersAsResult(PutRepositoryTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutRepositoryTriggersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRepositoryTriggersRequest` | `src/AmazonCodecommit/Requests/RepositoryTriggerApi/PutRepositoryTriggersRequest.cs` |
| `XAmzTargetPutRepositoryTriggers` | `src/AmazonCodecommit/Models/Enums/XAmzTargetPutRepositoryTriggers.cs` |
| `PutRepositoryTriggersError` | `src/AmazonCodecommit/Errors/PutRepositoryTriggersError.cs` |

### TestRepositoryTriggers

- **Auth**: `options.Sigv4`
- **Signature**: `TestRepositoryTriggers(TestRepositoryTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TestRepositoryTriggersError>> TestRepositoryTriggersAsResult(TestRepositoryTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TestRepositoryTriggersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestRepositoryTriggersRequest` | `src/AmazonCodecommit/Requests/RepositoryTriggerApi/TestRepositoryTriggersRequest.cs` |
| `XAmzTargetTestRepositoryTriggers` | `src/AmazonCodecommit/Models/Enums/XAmzTargetTestRepositoryTriggers.cs` |
| `TestRepositoryTriggersError` | `src/AmazonCodecommit/Errors/TestRepositoryTriggersError.cs` |

