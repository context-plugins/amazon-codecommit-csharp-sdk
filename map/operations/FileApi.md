<!-- Generated file — do not edit; regenerated with the SDK. -->

# FileApi — operations

Accessor: `client.FileApi` · Source: `src/AmazonCodecommit/Api/FileApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteFile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFile(DeleteFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteFileError>> DeleteFileAsResult(DeleteFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFileRequest` | `src/AmazonCodecommit/Requests/FileApi/DeleteFileRequest.cs` |
| `XAmzTargetAwsCodeCommitFileApi` | `src/AmazonCodecommit/Models/Enums/XAmzTargetAwsCodeCommitFileApi.cs` |
| `DeleteFileError` | `src/AmazonCodecommit/Errors/DeleteFileError.cs` |

### GetFile

- **Auth**: `options.Sigv4`
- **Signature**: `GetFile(GetFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetFileError>> GetFileAsResult(GetFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFileRequest` | `src/AmazonCodecommit/Requests/FileApi/GetFileRequest.cs` |
| `XAmzTargetGetFile` | `src/AmazonCodecommit/Models/Enums/XAmzTargetGetFile.cs` |
| `GetFileError` | `src/AmazonCodecommit/Errors/GetFileError.cs` |

### PutFile

- **Auth**: `options.Sigv4`
- **Signature**: `PutFile(PutFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutFileError>> PutFileAsResult(PutFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutFileRequest` | `src/AmazonCodecommit/Requests/FileApi/PutFileRequest.cs` |
| `XAmzTargetPutFile` | `src/AmazonCodecommit/Models/Enums/XAmzTargetPutFile.cs` |
| `PutFileError` | `src/AmazonCodecommit/Errors/PutFileError.cs` |

