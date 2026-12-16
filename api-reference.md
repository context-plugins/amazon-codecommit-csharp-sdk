# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCodecommitClient](src/AmazonCodecommit/AmazonCodecommitClient.cs)

## ApprovalRuleTemplateApi

> Source: [ApprovalRuleTemplateApi](src/AmazonCodecommit/Api/ApprovalRuleTemplateApi.cs)

<details>
<summary><code>Task AssociateApprovalRuleTemplateWithRepository(AssociateApprovalRuleTemplateWithRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an association between an approval rule template and a specified repository. Then, the next time a pull request is created in the repository where the destination reference (if specified) matches the destination reference (branch) for the pull request, an approval rule that matches the template conditions is automatically created for that pull request. If no destination references are specified in the template, an approval rule that matches the template contents is created for all pull requests in that repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApprovalRuleTemplateApi.AssociateApprovalRuleTemplateWithRepository(
        new AssociateApprovalRuleTemplateWithRepositoryRequest
        {
            XAmzTarget = XAmzTarget.CodeCommit20150413AssociateApprovalRuleTemplateWithRepository,
        });
}
catch (ApiException<AssociateApprovalRuleTemplateWithRepositoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApprovalRuleTemplateApi.AssociateApprovalRuleTemplateWithRepositoryAsResult(
    new AssociateApprovalRuleTemplateWithRepositoryRequest
    {
        XAmzTarget = XAmzTarget.CodeCommit20150413AssociateApprovalRuleTemplateWithRepository,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateApprovalRuleTemplateWithRepositoryRequest](src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/AssociateApprovalRuleTemplateWithRepositoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[AssociateApprovalRuleTemplateWithRepositoryError](src/AmazonCodecommit/Errors/AssociateApprovalRuleTemplateWithRepositoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssociateApprovalRuleTemplateWithRepositoryError&gt;&gt; AssociateApprovalRuleTemplateWithRepositoryAsResult(AssociateApprovalRuleTemplateWithRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchAssociateApprovalRuleTemplateWithRepositories(BatchAssociateApprovalRuleTemplateWithRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an association between an approval rule template and one or more specified repositories.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApprovalRuleTemplateApi.BatchAssociateApprovalRuleTemplateWithRepositories(
        new BatchAssociateApprovalRuleTemplateWithRepositoriesRequest
        {
            XAmzTarget = XAmzTargetBatchAssociateApprovalRuleTemplateWithRepositories.CodeCommit20150413BatchAssociateApprovalRuleTemplateWithRepositories,
        });
}
catch (ApiException<BatchAssociateApprovalRuleTemplateWithRepositoriesApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApprovalRuleTemplateApi.BatchAssociateApprovalRuleTemplateWithRepositoriesAsResult(
    new BatchAssociateApprovalRuleTemplateWithRepositoriesRequest
    {
        XAmzTarget = XAmzTargetBatchAssociateApprovalRuleTemplateWithRepositories.CodeCommit20150413BatchAssociateApprovalRuleTemplateWithRepositories,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchAssociateApprovalRuleTemplateWithRepositoriesRequest](src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/BatchAssociateApprovalRuleTemplateWithRepositoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[BatchAssociateApprovalRuleTemplateWithRepositoriesApiError](src/AmazonCodecommit/Errors/BatchAssociateApprovalRuleTemplateWithRepositoriesApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchAssociateApprovalRuleTemplateWithRepositoriesApiError&gt;&gt; BatchAssociateApprovalRuleTemplateWithRepositoriesAsResult(BatchAssociateApprovalRuleTemplateWithRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchDisassociateApprovalRuleTemplateFromRepositories(BatchDisassociateApprovalRuleTemplateFromRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the association between an approval rule template and one or more specified repositories.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApprovalRuleTemplateApi.BatchDisassociateApprovalRuleTemplateFromRepositories(
        new BatchDisassociateApprovalRuleTemplateFromRepositoriesRequest
        {
            XAmzTarget = XAmzTargetBatchDisassociateApprovalRuleTemplateFromRepositories.CodeCommit20150413BatchDisassociateApprovalRuleTemplateFromRepositories,
        });
}
catch (ApiException<BatchDisassociateApprovalRuleTemplateFromRepositoriesApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApprovalRuleTemplateApi.BatchDisassociateApprovalRuleTemplateFromRepositoriesAsResult(
    new BatchDisassociateApprovalRuleTemplateFromRepositoriesRequest
    {
        XAmzTarget = XAmzTargetBatchDisassociateApprovalRuleTemplateFromRepositories.CodeCommit20150413BatchDisassociateApprovalRuleTemplateFromRepositories,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDisassociateApprovalRuleTemplateFromRepositoriesRequest](src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/BatchDisassociateApprovalRuleTemplateFromRepositoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[BatchDisassociateApprovalRuleTemplateFromRepositoriesApiError](src/AmazonCodecommit/Errors/BatchDisassociateApprovalRuleTemplateFromRepositoriesApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchDisassociateApprovalRuleTemplateFromRepositoriesApiError&gt;&gt; BatchDisassociateApprovalRuleTemplateFromRepositoriesAsResult(BatchDisassociateApprovalRuleTemplateFromRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateApprovalRuleTemplate(CreateApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a template for approval rules that can then be associated with one or more repositories in your Amazon Web Services account. When you associate a template with a repository, CodeCommit creates an approval rule that matches the conditions of the template for all pull requests that meet the conditions of the template. For more information, see AssociateApprovalRuleTemplateWithRepository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApprovalRuleTemplateApi.CreateApprovalRuleTemplate(new CreateApprovalRuleTemplateRequest
    {
        XAmzTarget = XAmzTargetCreateApprovalRuleTemplate.CodeCommit20150413CreateApprovalRuleTemplate,
    });
}
catch (ApiException<CreateApprovalRuleTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApprovalRuleTemplateApi.CreateApprovalRuleTemplateAsResult(
    new CreateApprovalRuleTemplateRequest
    {
        XAmzTarget = XAmzTargetCreateApprovalRuleTemplate.CodeCommit20150413CreateApprovalRuleTemplate,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApprovalRuleTemplateRequest](src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/CreateApprovalRuleTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[CreateApprovalRuleTemplateError](src/AmazonCodecommit/Errors/CreateApprovalRuleTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateApprovalRuleTemplateError&gt;&gt; CreateApprovalRuleTemplateAsResult(CreateApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApprovalRuleTemplate(DeleteApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified approval rule template. Deleting a template does not remove approval rules on pull requests already created with the template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApprovalRuleTemplateApi.DeleteApprovalRuleTemplate(new DeleteApprovalRuleTemplateRequest
    {
        XAmzTarget = XAmzTargetDeleteApprovalRuleTemplate.CodeCommit20150413DeleteApprovalRuleTemplate,
    });
}
catch (ApiException<DeleteApprovalRuleTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApprovalRuleTemplateApi.DeleteApprovalRuleTemplateAsResult(
    new DeleteApprovalRuleTemplateRequest
    {
        XAmzTarget = XAmzTargetDeleteApprovalRuleTemplate.CodeCommit20150413DeleteApprovalRuleTemplate,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApprovalRuleTemplateRequest](src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/DeleteApprovalRuleTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[DeleteApprovalRuleTemplateError](src/AmazonCodecommit/Errors/DeleteApprovalRuleTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteApprovalRuleTemplateError&gt;&gt; DeleteApprovalRuleTemplateAsResult(DeleteApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateApprovalRuleTemplateFromRepository(DisassociateApprovalRuleTemplateFromRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the association between a template and a repository so that approval rules based on the template are not automatically created when pull requests are created in the specified repository. This does not delete any approval rules previously created for pull requests through the template association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApprovalRuleTemplateApi.DisassociateApprovalRuleTemplateFromRepository(
        new DisassociateApprovalRuleTemplateFromRepositoryRequest
        {
            XAmzTarget = XAmzTargetDisassociateApprovalRuleTemplateFromRepository.CodeCommit20150413DisassociateApprovalRuleTemplateFromRepository,
        });
}
catch (ApiException<DisassociateApprovalRuleTemplateFromRepositoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApprovalRuleTemplateApi.DisassociateApprovalRuleTemplateFromRepositoryAsResult(
    new DisassociateApprovalRuleTemplateFromRepositoryRequest
    {
        XAmzTarget = XAmzTargetDisassociateApprovalRuleTemplateFromRepository.CodeCommit20150413DisassociateApprovalRuleTemplateFromRepository,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateApprovalRuleTemplateFromRepositoryRequest](src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/DisassociateApprovalRuleTemplateFromRepositoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[DisassociateApprovalRuleTemplateFromRepositoryError](src/AmazonCodecommit/Errors/DisassociateApprovalRuleTemplateFromRepositoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisassociateApprovalRuleTemplateFromRepositoryError&gt;&gt; DisassociateApprovalRuleTemplateFromRepositoryAsResult(DisassociateApprovalRuleTemplateFromRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetApprovalRuleTemplate(GetApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a specified approval rule template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApprovalRuleTemplateApi.GetApprovalRuleTemplate(new GetApprovalRuleTemplateRequest
    {
        XAmzTarget = XAmzTargetGetApprovalRuleTemplate.CodeCommit20150413GetApprovalRuleTemplate,
    });
}
catch (ApiException<GetApprovalRuleTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApprovalRuleTemplateApi.GetApprovalRuleTemplateAsResult(new GetApprovalRuleTemplateRequest
{
    XAmzTarget = XAmzTargetGetApprovalRuleTemplate.CodeCommit20150413GetApprovalRuleTemplate,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApprovalRuleTemplateRequest](src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/GetApprovalRuleTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetApprovalRuleTemplateError](src/AmazonCodecommit/Errors/GetApprovalRuleTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetApprovalRuleTemplateError&gt;&gt; GetApprovalRuleTemplateAsResult(GetApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApprovalRuleTemplates(ListApprovalRuleTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all approval rule templates in the specified Amazon Web Services Region in your Amazon Web Services account. If an Amazon Web Services Region is not specified, the Amazon Web Services Region where you are signed in is used.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApprovalRuleTemplateApi.ListApprovalRuleTemplates(new ListApprovalRuleTemplatesRequest
    {
        XAmzTarget = XAmzTargetListApprovalRuleTemplates.CodeCommit20150413ListApprovalRuleTemplates,
    });
}
catch (ApiException<ListApprovalRuleTemplatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApprovalRuleTemplateApi.ListApprovalRuleTemplatesAsResult(new ListApprovalRuleTemplatesRequest
{
    XAmzTarget = XAmzTargetListApprovalRuleTemplates.CodeCommit20150413ListApprovalRuleTemplates,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApprovalRuleTemplatesRequest](src/AmazonCodecommit/Requests/ApprovalRuleTemplateApi/ListApprovalRuleTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[ListApprovalRuleTemplatesError](src/AmazonCodecommit/Errors/ListApprovalRuleTemplatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListApprovalRuleTemplatesError&gt;&gt; ListApprovalRuleTemplatesAsResult(ListApprovalRuleTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Branch

> Source: [Branch](src/AmazonCodecommit/Api/Branch.cs)

<details>
<summary><code>Task CreateBranch(CreateBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a branch in a repository and points the branch to a commit. Calling the create branch operation does not set a repository's default branch. To do this, call the update default branch operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Branch.CreateBranch(new CreateBranchRequest
    {
        XAmzTarget = XAmzTargetAwsCodeCommitBranchApi.CodeCommit20150413CreateBranch,
    });
}
catch (ApiException<CreateBranchError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Branch.CreateBranchAsResult(new CreateBranchRequest
{
    XAmzTarget = XAmzTargetAwsCodeCommitBranchApi.CodeCommit20150413CreateBranch,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBranchRequest](src/AmazonCodecommit/Requests/Branch/CreateBranchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[CreateBranchError](src/AmazonCodecommit/Errors/CreateBranchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateBranchError&gt;&gt; CreateBranchAsResult(CreateBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteBranch(DeleteBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a branch from a repository, unless that branch is the default branch for the repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Branch.DeleteBranch(new DeleteBranchRequest
    {
        XAmzTarget = XAmzTargetDeleteBranch.CodeCommit20150413DeleteBranch,
    });
}
catch (ApiException<DeleteBranchError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Branch.DeleteBranchAsResult(new DeleteBranchRequest
{
    XAmzTarget = XAmzTargetDeleteBranch.CodeCommit20150413DeleteBranch,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBranchRequest](src/AmazonCodecommit/Requests/Branch/DeleteBranchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[DeleteBranchError](src/AmazonCodecommit/Errors/DeleteBranchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteBranchError&gt;&gt; DeleteBranchAsResult(DeleteBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetBranch(GetBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a repository branch, including its name and the last commit ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Branch.GetBranch(new GetBranchRequest
    {
        XAmzTarget = XAmzTargetGetBranch.CodeCommit20150413GetBranch,
    });
}
catch (ApiException<GetBranchError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Branch.GetBranchAsResult(new GetBranchRequest
{
    XAmzTarget = XAmzTargetGetBranch.CodeCommit20150413GetBranch,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBranchRequest](src/AmazonCodecommit/Requests/Branch/GetBranchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetBranchError](src/AmazonCodecommit/Errors/GetBranchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetBranchError&gt;&gt; GetBranchAsResult(GetBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CommentApi

> Source: [CommentApi](src/AmazonCodecommit/Api/CommentApi.cs)

<details>
<summary><code>Task GetComment(GetCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the content of a comment made on a change, file, or commit in a repository. Reaction counts might include numbers from user identities who were deleted after the reaction was made. For a count of reactions from active identities, use GetCommentReactions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CommentApi.GetComment(new GetCommentRequest
    {
        XAmzTarget = XAmzTargetAwsCodeCommitCommentApi.CodeCommit20150413GetComment,
    });
}
catch (ApiException<GetCommentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CommentApi.GetCommentAsResult(new GetCommentRequest
{
    XAmzTarget = XAmzTargetAwsCodeCommitCommentApi.CodeCommit20150413GetComment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCommentRequest](src/AmazonCodecommit/Requests/CommentApi/GetCommentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetCommentError](src/AmazonCodecommit/Errors/GetCommentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetCommentError&gt;&gt; GetCommentAsResult(GetCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCommentsForComparedCommit(GetCommentsForComparedCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about comments made on the comparison between two commits. Reaction counts might include numbers from user identities who were deleted after the reaction was made. For a count of reactions from active identities, use GetCommentReactions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CommentApi.GetCommentsForComparedCommit(new GetCommentsForComparedCommitRequest
    {
        XAmzTarget = XAmzTargetGetCommentsForComparedCommit.CodeCommit20150413GetCommentsForComparedCommit,
    });
}
catch (ApiException<GetCommentsForComparedCommitError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CommentApi.GetCommentsForComparedCommitAsResult(new GetCommentsForComparedCommitRequest
{
    XAmzTarget = XAmzTargetGetCommentsForComparedCommit.CodeCommit20150413GetCommentsForComparedCommit,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCommentsForComparedCommitRequest](src/AmazonCodecommit/Requests/CommentApi/GetCommentsForComparedCommitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetCommentsForComparedCommitError](src/AmazonCodecommit/Errors/GetCommentsForComparedCommitError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetCommentsForComparedCommitError&gt;&gt; GetCommentsForComparedCommitAsResult(GetCommentsForComparedCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCommentsForPullRequest(GetCommentsForPullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns comments made on a pull request. Reaction counts might include numbers from user identities who were deleted after the reaction was made. For a count of reactions from active identities, use GetCommentReactions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CommentApi.GetCommentsForPullRequest(new GetCommentsForPullRequest
    {
        XAmzTarget = XAmzTargetGetCommentsForPullRequest.CodeCommit20150413GetCommentsForPullRequest,
    });
}
catch (ApiException<GetCommentsForPullRequestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CommentApi.GetCommentsForPullRequestAsResult(new GetCommentsForPullRequest
{
    XAmzTarget = XAmzTargetGetCommentsForPullRequest.CodeCommit20150413GetCommentsForPullRequest,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCommentsForPullRequest](src/AmazonCodecommit/Requests/CommentApi/GetCommentsForPullRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetCommentsForPullRequestError](src/AmazonCodecommit/Errors/GetCommentsForPullRequestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetCommentsForPullRequestError&gt;&gt; GetCommentsForPullRequestAsResult(GetCommentsForPullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateComment(UpdateCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replaces the contents of a comment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CommentApi.UpdateComment(new UpdateCommentRequest
    {
        XAmzTarget = XAmzTargetUpdateComment.CodeCommit20150413UpdateComment,
    });
}
catch (ApiException<UpdateCommentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CommentApi.UpdateCommentAsResult(new UpdateCommentRequest
{
    XAmzTarget = XAmzTargetUpdateComment.CodeCommit20150413UpdateComment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCommentRequest](src/AmazonCodecommit/Requests/CommentApi/UpdateCommentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UpdateCommentError](src/AmazonCodecommit/Errors/UpdateCommentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateCommentError&gt;&gt; UpdateCommentAsResult(UpdateCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CommitApi

> Source: [CommitApi](src/AmazonCodecommit/Api/CommitApi.cs)

<details>
<summary><code>Task BatchGetCommits(BatchGetCommitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the contents of one or more commits in a repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CommitApi.BatchGetCommits(new BatchGetCommitsRequest
    {
        XAmzTarget = XAmzTargetAwsCodeCommitCommitApi.CodeCommit20150413BatchGetCommits,
    });
}
catch (ApiException<BatchGetCommitsApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CommitApi.BatchGetCommitsAsResult(new BatchGetCommitsRequest
{
    XAmzTarget = XAmzTargetAwsCodeCommitCommitApi.CodeCommit20150413BatchGetCommits,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetCommitsRequest](src/AmazonCodecommit/Requests/CommitApi/BatchGetCommitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[BatchGetCommitsApiError](src/AmazonCodecommit/Errors/BatchGetCommitsApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetCommitsApiError&gt;&gt; BatchGetCommitsAsResult(BatchGetCommitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateCommit(CreateCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a commit for a repository on the tip of a specified branch.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CommitApi.CreateCommit(new CreateCommitRequest
    {
        XAmzTarget = XAmzTargetCreateCommit.CodeCommit20150413CreateCommit,
    });
}
catch (ApiException<CreateCommitError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CommitApi.CreateCommitAsResult(new CreateCommitRequest
{
    XAmzTarget = XAmzTargetCreateCommit.CodeCommit20150413CreateCommit,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCommitRequest](src/AmazonCodecommit/Requests/CommitApi/CreateCommitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[CreateCommitError](src/AmazonCodecommit/Errors/CreateCommitError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateCommitError&gt;&gt; CreateCommitAsResult(CreateCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCommit(GetCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a commit, including commit message and committer information.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CommitApi.GetCommit(new GetCommitRequest
    {
        XAmzTarget = XAmzTargetGetCommit.CodeCommit20150413GetCommit,
    });
}
catch (ApiException<GetCommitError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CommitApi.GetCommitAsResult(new GetCommitRequest
{
    XAmzTarget = XAmzTargetGetCommit.CodeCommit20150413GetCommit,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCommitRequest](src/AmazonCodecommit/Requests/CommitApi/GetCommitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetCommitError](src/AmazonCodecommit/Errors/GetCommitError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetCommitError&gt;&gt; GetCommitAsResult(GetCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## FileApi

> Source: [FileApi](src/AmazonCodecommit/Api/FileApi.cs)

<details>
<summary><code>Task DeleteFile(DeleteFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified file from a specified branch. A commit is created on the branch that contains the revision. The file still exists in the commits earlier to the commit that contains the deletion.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.FileApi.DeleteFile(new DeleteFileRequest
    {
        XAmzTarget = XAmzTargetAwsCodeCommitFileApi.CodeCommit20150413DeleteFile,
    });
}
catch (ApiException<DeleteFileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FileApi.DeleteFileAsResult(new DeleteFileRequest
{
    XAmzTarget = XAmzTargetAwsCodeCommitFileApi.CodeCommit20150413DeleteFile,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFileRequest](src/AmazonCodecommit/Requests/FileApi/DeleteFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[DeleteFileError](src/AmazonCodecommit/Errors/DeleteFileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteFileError&gt;&gt; DeleteFileAsResult(DeleteFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetFile(GetFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the base-64 encoded contents of a specified file and its metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.FileApi.GetFile(new GetFileRequest { XAmzTarget = XAmzTargetGetFile.CodeCommit20150413GetFile });
}
catch (ApiException<GetFileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FileApi.GetFileAsResult(new GetFileRequest
{
    XAmzTarget = XAmzTargetGetFile.CodeCommit20150413GetFile,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFileRequest](src/AmazonCodecommit/Requests/FileApi/GetFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetFileError](src/AmazonCodecommit/Errors/GetFileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetFileError&gt;&gt; GetFileAsResult(GetFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutFile(PutFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or updates a file in a branch in an CodeCommit repository, and generates a commit for the addition in the specified branch.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.FileApi.PutFile(new PutFileRequest { XAmzTarget = XAmzTargetPutFile.CodeCommit20150413PutFile });
}
catch (ApiException<PutFileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FileApi.PutFileAsResult(new PutFileRequest
{
    XAmzTarget = XAmzTargetPutFile.CodeCommit20150413PutFile,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutFileRequest](src/AmazonCodecommit/Requests/FileApi/PutFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[PutFileError](src/AmazonCodecommit/Errors/PutFileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutFileError&gt;&gt; PutFileAsResult(PutFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MergeConflict

> Source: [MergeConflict](src/AmazonCodecommit/Api/MergeConflict.cs)

<details>
<summary><code>Task BatchDescribeMergeConflicts(BatchDescribeMergeConflictsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about one or more merge conflicts in the attempted merge of two commit specifiers using the squash or three-way merge strategy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MergeConflict.BatchDescribeMergeConflicts(new BatchDescribeMergeConflictsRequest
    {
        XAmzTarget = XAmzTargetAwsCodeCommitMergeConflictApi.CodeCommit20150413BatchDescribeMergeConflicts,
    });
}
catch (ApiException<BatchDescribeMergeConflictsApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MergeConflict.BatchDescribeMergeConflictsAsResult(new BatchDescribeMergeConflictsRequest
{
    XAmzTarget = XAmzTargetAwsCodeCommitMergeConflictApi.CodeCommit20150413BatchDescribeMergeConflicts,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDescribeMergeConflictsRequest](src/AmazonCodecommit/Requests/MergeConflict/BatchDescribeMergeConflictsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[BatchDescribeMergeConflictsApiError](src/AmazonCodecommit/Errors/BatchDescribeMergeConflictsApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchDescribeMergeConflictsApiError&gt;&gt; BatchDescribeMergeConflictsAsResult(BatchDescribeMergeConflictsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMergeConflicts(DescribeMergeConflictsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about one or more merge conflicts in the attempted merge of two commit specifiers using the squash or three-way merge strategy. If the merge option for the attempted merge is specified as FAST_FORWARD_MERGE, an exception is thrown.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MergeConflict.DescribeMergeConflicts(new DescribeMergeConflictsRequest
    {
        XAmzTarget = XAmzTargetDescribeMergeConflicts.CodeCommit20150413DescribeMergeConflicts,
    });
}
catch (ApiException<DescribeMergeConflictsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MergeConflict.DescribeMergeConflictsAsResult(new DescribeMergeConflictsRequest
{
    XAmzTarget = XAmzTargetDescribeMergeConflicts.CodeCommit20150413DescribeMergeConflicts,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMergeConflictsRequest](src/AmazonCodecommit/Requests/MergeConflict/DescribeMergeConflictsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[DescribeMergeConflictsError](src/AmazonCodecommit/Errors/DescribeMergeConflictsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeMergeConflictsError&gt;&gt; DescribeMergeConflictsAsResult(DescribeMergeConflictsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetMergeConflicts(GetMergeConflictsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about merge conflicts between the before and after commit IDs for a pull request in a repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MergeConflict.GetMergeConflicts(new GetMergeConflictsRequest
    {
        XAmzTarget = XAmzTargetGetMergeConflicts.CodeCommit20150413GetMergeConflicts,
    });
}
catch (ApiException<GetMergeConflictsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MergeConflict.GetMergeConflictsAsResult(new GetMergeConflictsRequest
{
    XAmzTarget = XAmzTargetGetMergeConflicts.CodeCommit20150413GetMergeConflicts,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMergeConflictsRequest](src/AmazonCodecommit/Requests/MergeConflict/GetMergeConflictsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetMergeConflictsError](src/AmazonCodecommit/Errors/GetMergeConflictsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetMergeConflictsError&gt;&gt; GetMergeConflictsAsResult(GetMergeConflictsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonCodecommit/Api/Operations.cs)

<details>
<summary><code>Task CreatePullRequestApprovalRule(CreatePullRequestApprovalRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an approval rule for a pull request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreatePullRequestApprovalRule(new CreatePullRequestApprovalRuleRequest
    {
        XAmzTarget = XAmzTargetCreatePullRequestApprovalRule.CodeCommit20150413CreatePullRequestApprovalRule,
    });
}
catch (ApiException<CreatePullRequestApprovalRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreatePullRequestApprovalRuleAsResult(new CreatePullRequestApprovalRuleRequest
{
    XAmzTarget = XAmzTargetCreatePullRequestApprovalRule.CodeCommit20150413CreatePullRequestApprovalRule,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePullRequestApprovalRuleRequest](src/AmazonCodecommit/Requests/Operations/CreatePullRequestApprovalRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[CreatePullRequestApprovalRuleError](src/AmazonCodecommit/Errors/CreatePullRequestApprovalRuleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreatePullRequestApprovalRuleError&gt;&gt; CreatePullRequestApprovalRuleAsResult(CreatePullRequestApprovalRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateUnreferencedMergeCommit(CreateUnreferencedMergeCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an unreferenced commit that represents the result of merging two branches using a specified merge strategy. This can help you determine the outcome of a potential merge. This API cannot be used with the fast-forward merge strategy because that strategy does not create a merge commit. This unreferenced merge commit can only be accessed using the GetCommit API or through git commands such as git fetch. To retrieve this commit, you must specify its commit ID or otherwise reference it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreateUnreferencedMergeCommit(new CreateUnreferencedMergeCommitRequest
    {
        XAmzTarget = XAmzTargetCreateUnreferencedMergeCommit.CodeCommit20150413CreateUnreferencedMergeCommit,
    });
}
catch (ApiException<CreateUnreferencedMergeCommitError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateUnreferencedMergeCommitAsResult(new CreateUnreferencedMergeCommitRequest
{
    XAmzTarget = XAmzTargetCreateUnreferencedMergeCommit.CodeCommit20150413CreateUnreferencedMergeCommit,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateUnreferencedMergeCommitRequest](src/AmazonCodecommit/Requests/Operations/CreateUnreferencedMergeCommitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[CreateUnreferencedMergeCommitError](src/AmazonCodecommit/Errors/CreateUnreferencedMergeCommitError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateUnreferencedMergeCommitError&gt;&gt; CreateUnreferencedMergeCommitAsResult(CreateUnreferencedMergeCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCommentContent(DeleteCommentContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the content of a comment made on a change, file, or commit in a repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteCommentContent(new DeleteCommentContentRequest
    {
        XAmzTarget = XAmzTargetDeleteCommentContent.CodeCommit20150413DeleteCommentContent,
    });
}
catch (ApiException<DeleteCommentContentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteCommentContentAsResult(new DeleteCommentContentRequest
{
    XAmzTarget = XAmzTargetDeleteCommentContent.CodeCommit20150413DeleteCommentContent,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCommentContentRequest](src/AmazonCodecommit/Requests/Operations/DeleteCommentContentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[DeleteCommentContentError](src/AmazonCodecommit/Errors/DeleteCommentContentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteCommentContentError&gt;&gt; DeleteCommentContentAsResult(DeleteCommentContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePullRequestApprovalRule(DeletePullRequestApprovalRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an approval rule from a specified pull request. Approval rules can be deleted from a pull request only if the pull request is open, and if the approval rule was created specifically for a pull request and not generated from an approval rule template associated with the repository where the pull request was created. You cannot delete an approval rule from a merged or closed pull request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeletePullRequestApprovalRule(new DeletePullRequestApprovalRuleRequest
    {
        XAmzTarget = XAmzTargetDeletePullRequestApprovalRule.CodeCommit20150413DeletePullRequestApprovalRule,
    });
}
catch (ApiException<DeletePullRequestApprovalRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeletePullRequestApprovalRuleAsResult(new DeletePullRequestApprovalRuleRequest
{
    XAmzTarget = XAmzTargetDeletePullRequestApprovalRule.CodeCommit20150413DeletePullRequestApprovalRule,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePullRequestApprovalRuleRequest](src/AmazonCodecommit/Requests/Operations/DeletePullRequestApprovalRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[DeletePullRequestApprovalRuleError](src/AmazonCodecommit/Errors/DeletePullRequestApprovalRuleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeletePullRequestApprovalRuleError&gt;&gt; DeletePullRequestApprovalRuleAsResult(DeletePullRequestApprovalRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribePullRequestEvents(DescribePullRequestEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about one or more pull request events.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribePullRequestEvents(new DescribePullRequestEventsRequest
    {
        XAmzTarget = XAmzTargetDescribePullRequestEvents.CodeCommit20150413DescribePullRequestEvents,
    });
}
catch (ApiException<DescribePullRequestEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribePullRequestEventsAsResult(new DescribePullRequestEventsRequest
{
    XAmzTarget = XAmzTargetDescribePullRequestEvents.CodeCommit20150413DescribePullRequestEvents,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePullRequestEventsRequest](src/AmazonCodecommit/Requests/Operations/DescribePullRequestEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[DescribePullRequestEventsError](src/AmazonCodecommit/Errors/DescribePullRequestEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribePullRequestEventsError&gt;&gt; DescribePullRequestEventsAsResult(DescribePullRequestEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EvaluatePullRequestApprovalRules(EvaluatePullRequestApprovalRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Evaluates whether a pull request has met all the conditions specified in its associated approval rules.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.EvaluatePullRequestApprovalRules(new EvaluatePullRequestApprovalRulesRequest
    {
        XAmzTarget = XAmzTargetAwsCodeCommitOperationsApi.CodeCommit20150413EvaluatePullRequestApprovalRules,
    });
}
catch (ApiException<EvaluatePullRequestApprovalRulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.EvaluatePullRequestApprovalRulesAsResult(
    new EvaluatePullRequestApprovalRulesRequest
    {
        XAmzTarget = XAmzTargetAwsCodeCommitOperationsApi.CodeCommit20150413EvaluatePullRequestApprovalRules,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EvaluatePullRequestApprovalRulesRequest](src/AmazonCodecommit/Requests/Operations/EvaluatePullRequestApprovalRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[EvaluatePullRequestApprovalRulesError](src/AmazonCodecommit/Errors/EvaluatePullRequestApprovalRulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, EvaluatePullRequestApprovalRulesError&gt;&gt; EvaluatePullRequestApprovalRulesAsResult(EvaluatePullRequestApprovalRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetBlob(GetBlobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the base-64 encoded content of an individual blob in a repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetBlob(new GetBlobRequest { XAmzTarget = XAmzTargetGetBlob.CodeCommit20150413GetBlob });
}
catch (ApiException<GetBlobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetBlobAsResult(new GetBlobRequest
{
    XAmzTarget = XAmzTargetGetBlob.CodeCommit20150413GetBlob,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBlobRequest](src/AmazonCodecommit/Requests/Operations/GetBlobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetBlobError](src/AmazonCodecommit/Errors/GetBlobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetBlobError&gt;&gt; GetBlobAsResult(GetBlobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetBlobDifferences(GetBlobDifferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a structured, line-level diff between two blob versions in a repository. The diff is returned as an ordered list of hunks, where each hunk represents a contiguous run of changed lines together with any surrounding unchanged context lines. Results are paginated. Use MaxResults and NextToken to retrieve additional pages. For the typical usage workflow, see GetDifferences.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetBlobDifferences(new GetBlobDifferencesRequest
    {
        XAmzTarget = XAmzTargetGetBlobDifferences.CodeCommit20150413GetBlobDifferences,
    });
}
catch (ApiException<GetBlobDifferencesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetBlobDifferencesAsResult(new GetBlobDifferencesRequest
{
    XAmzTarget = XAmzTargetGetBlobDifferences.CodeCommit20150413GetBlobDifferences,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBlobDifferencesRequest](src/AmazonCodecommit/Requests/Operations/GetBlobDifferencesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetBlobDifferencesError](src/AmazonCodecommit/Errors/GetBlobDifferencesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetBlobDifferencesError&gt;&gt; GetBlobDifferencesAsResult(GetBlobDifferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCommentReactions(GetCommentReactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about reactions to a specified comment ID. Reactions from users who have been deleted will not be included in the count.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetCommentReactions(new GetCommentReactionsRequest
    {
        XAmzTarget = XAmzTargetGetCommentReactions.CodeCommit20150413GetCommentReactions,
    });
}
catch (ApiException<GetCommentReactionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetCommentReactionsAsResult(new GetCommentReactionsRequest
{
    XAmzTarget = XAmzTargetGetCommentReactions.CodeCommit20150413GetCommentReactions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCommentReactionsRequest](src/AmazonCodecommit/Requests/Operations/GetCommentReactionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetCommentReactionsError](src/AmazonCodecommit/Errors/GetCommentReactionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetCommentReactionsError&gt;&gt; GetCommentReactionsAsResult(GetCommentReactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDifferences(GetDifferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the differences in a valid commit specifier (such as a branch, tag, HEAD, commit ID, or other fully qualified reference). Results can be limited to a specified path. For line-level diff details, pass the beforeBlob.blobId and afterBlob.blobId values from a Difference object to GetBlobDifferences.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetDifferences(new GetDifferencesRequest
    {
        XAmzTarget = XAmzTargetGetDifferences.CodeCommit20150413GetDifferences,
    });
}
catch (ApiException<GetDifferencesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetDifferencesAsResult(new GetDifferencesRequest
{
    XAmzTarget = XAmzTargetGetDifferences.CodeCommit20150413GetDifferences,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDifferencesRequest](src/AmazonCodecommit/Requests/Operations/GetDifferencesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetDifferencesError](src/AmazonCodecommit/Errors/GetDifferencesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDifferencesError&gt;&gt; GetDifferencesAsResult(GetDifferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetFolder(GetFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the contents of a specified folder in a repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetFolder(new GetFolderRequest
    {
        XAmzTarget = XAmzTargetGetFolder.CodeCommit20150413GetFolder,
    });
}
catch (ApiException<GetFolderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetFolderAsResult(new GetFolderRequest
{
    XAmzTarget = XAmzTargetGetFolder.CodeCommit20150413GetFolder,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFolderRequest](src/AmazonCodecommit/Requests/Operations/GetFolderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetFolderError](src/AmazonCodecommit/Errors/GetFolderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetFolderError&gt;&gt; GetFolderAsResult(GetFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetMergeCommit(GetMergeCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a specified merge commit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetMergeCommit(new GetMergeCommitRequest
    {
        XAmzTarget = XAmzTargetGetMergeCommit.CodeCommit20150413GetMergeCommit,
    });
}
catch (ApiException<GetMergeCommitError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetMergeCommitAsResult(new GetMergeCommitRequest
{
    XAmzTarget = XAmzTargetGetMergeCommit.CodeCommit20150413GetMergeCommit,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMergeCommitRequest](src/AmazonCodecommit/Requests/Operations/GetMergeCommitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetMergeCommitError](src/AmazonCodecommit/Errors/GetMergeCommitError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetMergeCommitError&gt;&gt; GetMergeCommitAsResult(GetMergeCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetMergeOptions(GetMergeOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the merge options available for merging two specified branches. For details about why a merge option is not available, use GetMergeConflicts or DescribeMergeConflicts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetMergeOptions(new GetMergeOptionsRequest
    {
        XAmzTarget = XAmzTargetGetMergeOptions.CodeCommit20150413GetMergeOptions,
    });
}
catch (ApiException<GetMergeOptionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetMergeOptionsAsResult(new GetMergeOptionsRequest
{
    XAmzTarget = XAmzTargetGetMergeOptions.CodeCommit20150413GetMergeOptions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMergeOptionsRequest](src/AmazonCodecommit/Requests/Operations/GetMergeOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetMergeOptionsError](src/AmazonCodecommit/Errors/GetMergeOptionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetMergeOptionsError&gt;&gt; GetMergeOptionsAsResult(GetMergeOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPullRequestApprovalStates(GetPullRequestApprovalStatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the approval states for a specified pull request. Approval states only apply to pull requests that have one or more approval rules applied to them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetPullRequestApprovalStates(new GetPullRequestApprovalStatesRequest
    {
        XAmzTarget = XAmzTargetGetPullRequestApprovalStates.CodeCommit20150413GetPullRequestApprovalStates,
    });
}
catch (ApiException<GetPullRequestApprovalStatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetPullRequestApprovalStatesAsResult(new GetPullRequestApprovalStatesRequest
{
    XAmzTarget = XAmzTargetGetPullRequestApprovalStates.CodeCommit20150413GetPullRequestApprovalStates,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPullRequestApprovalStatesRequest](src/AmazonCodecommit/Requests/Operations/GetPullRequestApprovalStatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetPullRequestApprovalStatesError](src/AmazonCodecommit/Errors/GetPullRequestApprovalStatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPullRequestApprovalStatesError&gt;&gt; GetPullRequestApprovalStatesAsResult(GetPullRequestApprovalStatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPullRequestOverrideState(GetPullRequestOverrideStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about whether approval rules have been set aside (overridden) for a pull request, and if so, the Amazon Resource Name (ARN) of the user or identity that overrode the rules and their requirements for the pull request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetPullRequestOverrideState(new GetPullRequestOverrideStateRequest
    {
        XAmzTarget = XAmzTargetGetPullRequestOverrideState.CodeCommit20150413GetPullRequestOverrideState,
    });
}
catch (ApiException<GetPullRequestOverrideStateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetPullRequestOverrideStateAsResult(new GetPullRequestOverrideStateRequest
{
    XAmzTarget = XAmzTargetGetPullRequestOverrideState.CodeCommit20150413GetPullRequestOverrideState,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPullRequestOverrideStateRequest](src/AmazonCodecommit/Requests/Operations/GetPullRequestOverrideStateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetPullRequestOverrideStateError](src/AmazonCodecommit/Errors/GetPullRequestOverrideStateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPullRequestOverrideStateError&gt;&gt; GetPullRequestOverrideStateAsResult(GetPullRequestOverrideStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAssociatedApprovalRuleTemplatesForRepository(ListAssociatedApprovalRuleTemplatesForRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all approval rule templates that are associated with a specified repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAssociatedApprovalRuleTemplatesForRepository(
        new ListAssociatedApprovalRuleTemplatesForRepositoryRequest
        {
            XAmzTarget = XAmzTargetListAssociatedApprovalRuleTemplatesForRepository.CodeCommit20150413ListAssociatedApprovalRuleTemplatesForRepository,
        });
}
catch (ApiException<ListAssociatedApprovalRuleTemplatesForRepositoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAssociatedApprovalRuleTemplatesForRepositoryAsResult(
    new ListAssociatedApprovalRuleTemplatesForRepositoryRequest
    {
        XAmzTarget = XAmzTargetListAssociatedApprovalRuleTemplatesForRepository.CodeCommit20150413ListAssociatedApprovalRuleTemplatesForRepository,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssociatedApprovalRuleTemplatesForRepositoryRequest](src/AmazonCodecommit/Requests/Operations/ListAssociatedApprovalRuleTemplatesForRepositoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[ListAssociatedApprovalRuleTemplatesForRepositoryError](src/AmazonCodecommit/Errors/ListAssociatedApprovalRuleTemplatesForRepositoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAssociatedApprovalRuleTemplatesForRepositoryError&gt;&gt; ListAssociatedApprovalRuleTemplatesForRepositoryAsResult(ListAssociatedApprovalRuleTemplatesForRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListBranches(ListBranchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more branches in a repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListBranches(new ListBranchesRequest
    {
        XAmzTarget = XAmzTargetListBranches.CodeCommit20150413ListBranches,
    });
}
catch (ApiException<ListBranchesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListBranchesAsResult(new ListBranchesRequest
{
    XAmzTarget = XAmzTargetListBranches.CodeCommit20150413ListBranches,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBranchesRequest](src/AmazonCodecommit/Requests/Operations/ListBranchesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[ListBranchesError](src/AmazonCodecommit/Errors/ListBranchesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListBranchesError&gt;&gt; ListBranchesAsResult(ListBranchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListFileCommitHistory(ListFileCommitHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of commits and changes to a specified file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListFileCommitHistory(new ListFileCommitHistoryOperationRequest
    {
        XAmzTarget = XAmzTargetListFileCommitHistory.CodeCommit20150413ListFileCommitHistory,
    });
}
catch (ApiException<ListFileCommitHistoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListFileCommitHistoryAsResult(new ListFileCommitHistoryOperationRequest
{
    XAmzTarget = XAmzTargetListFileCommitHistory.CodeCommit20150413ListFileCommitHistory,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFileCommitHistoryOperationRequest](src/AmazonCodecommit/Requests/Operations/ListFileCommitHistoryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[ListFileCommitHistoryError](src/AmazonCodecommit/Errors/ListFileCommitHistoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListFileCommitHistoryError&gt;&gt; ListFileCommitHistoryAsResult(ListFileCommitHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about Amazon Web Servicestags for a specified Amazon Resource Name (ARN) in CodeCommit. For a list of valid resources in CodeCommit, see CodeCommit Resources and Operations in the CodeCommit User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTagsForResource(new ListTagsForResourceRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.CodeCommit20150413ListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    XAmzTarget = XAmzTargetListTagsForResource.CodeCommit20150413ListTagsForResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonCodecommit/Requests/Operations/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonCodecommit/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task MergeBranchesByFastForward(MergeBranchesByFastForwardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Merges two branches using the fast-forward merge strategy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.MergeBranchesByFastForward(new MergeBranchesByFastForwardRequest
    {
        XAmzTarget = XAmzTargetMergeBranchesByFastForward.CodeCommit20150413MergeBranchesByFastForward,
    });
}
catch (ApiException<MergeBranchesByFastForwardError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.MergeBranchesByFastForwardAsResult(new MergeBranchesByFastForwardRequest
{
    XAmzTarget = XAmzTargetMergeBranchesByFastForward.CodeCommit20150413MergeBranchesByFastForward,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MergeBranchesByFastForwardRequest](src/AmazonCodecommit/Requests/Operations/MergeBranchesByFastForwardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[MergeBranchesByFastForwardError](src/AmazonCodecommit/Errors/MergeBranchesByFastForwardError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, MergeBranchesByFastForwardError&gt;&gt; MergeBranchesByFastForwardAsResult(MergeBranchesByFastForwardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task MergeBranchesBySquash(MergeBranchesBySquashRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Merges two branches using the squash merge strategy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.MergeBranchesBySquash(new MergeBranchesBySquashRequest
    {
        XAmzTarget = XAmzTargetMergeBranchesBySquash.CodeCommit20150413MergeBranchesBySquash,
    });
}
catch (ApiException<MergeBranchesBySquashError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.MergeBranchesBySquashAsResult(new MergeBranchesBySquashRequest
{
    XAmzTarget = XAmzTargetMergeBranchesBySquash.CodeCommit20150413MergeBranchesBySquash,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MergeBranchesBySquashRequest](src/AmazonCodecommit/Requests/Operations/MergeBranchesBySquashRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[MergeBranchesBySquashError](src/AmazonCodecommit/Errors/MergeBranchesBySquashError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, MergeBranchesBySquashError&gt;&gt; MergeBranchesBySquashAsResult(MergeBranchesBySquashRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task MergeBranchesByThreeWay(MergeBranchesByThreeWayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Merges two specified branches using the three-way merge strategy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.MergeBranchesByThreeWay(new MergeBranchesByThreeWayRequest
    {
        XAmzTarget = XAmzTargetMergeBranchesByThreeWay.CodeCommit20150413MergeBranchesByThreeWay,
    });
}
catch (ApiException<MergeBranchesByThreeWayError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.MergeBranchesByThreeWayAsResult(new MergeBranchesByThreeWayRequest
{
    XAmzTarget = XAmzTargetMergeBranchesByThreeWay.CodeCommit20150413MergeBranchesByThreeWay,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MergeBranchesByThreeWayRequest](src/AmazonCodecommit/Requests/Operations/MergeBranchesByThreeWayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[MergeBranchesByThreeWayError](src/AmazonCodecommit/Errors/MergeBranchesByThreeWayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, MergeBranchesByThreeWayError&gt;&gt; MergeBranchesByThreeWayAsResult(MergeBranchesByThreeWayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task MergePullRequestByFastForward(MergePullRequestByFastForwardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attempts to merge the source commit of a pull request into the specified destination branch for that pull request at the specified commit using the fast-forward merge strategy. If the merge is successful, it closes the pull request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.MergePullRequestByFastForward(new MergePullRequestByFastForwardRequest
    {
        XAmzTarget = XAmzTargetMergePullRequestByFastForward.CodeCommit20150413MergePullRequestByFastForward,
    });
}
catch (ApiException<MergePullRequestByFastForwardError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.MergePullRequestByFastForwardAsResult(new MergePullRequestByFastForwardRequest
{
    XAmzTarget = XAmzTargetMergePullRequestByFastForward.CodeCommit20150413MergePullRequestByFastForward,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MergePullRequestByFastForwardRequest](src/AmazonCodecommit/Requests/Operations/MergePullRequestByFastForwardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[MergePullRequestByFastForwardError](src/AmazonCodecommit/Errors/MergePullRequestByFastForwardError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, MergePullRequestByFastForwardError&gt;&gt; MergePullRequestByFastForwardAsResult(MergePullRequestByFastForwardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task MergePullRequestBySquash(MergePullRequestBySquashRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attempts to merge the source commit of a pull request into the specified destination branch for that pull request at the specified commit using the squash merge strategy. If the merge is successful, it closes the pull request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.MergePullRequestBySquash(new MergePullRequestBySquashRequest
    {
        XAmzTarget = XAmzTargetMergePullRequestBySquash.CodeCommit20150413MergePullRequestBySquash,
    });
}
catch (ApiException<MergePullRequestBySquashError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.MergePullRequestBySquashAsResult(new MergePullRequestBySquashRequest
{
    XAmzTarget = XAmzTargetMergePullRequestBySquash.CodeCommit20150413MergePullRequestBySquash,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MergePullRequestBySquashRequest](src/AmazonCodecommit/Requests/Operations/MergePullRequestBySquashRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[MergePullRequestBySquashError](src/AmazonCodecommit/Errors/MergePullRequestBySquashError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, MergePullRequestBySquashError&gt;&gt; MergePullRequestBySquashAsResult(MergePullRequestBySquashRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task MergePullRequestByThreeWay(MergePullRequestByThreeWayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attempts to merge the source commit of a pull request into the specified destination branch for that pull request at the specified commit using the three-way merge strategy. If the merge is successful, it closes the pull request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.MergePullRequestByThreeWay(new MergePullRequestByThreeWayRequest
    {
        XAmzTarget = XAmzTargetMergePullRequestByThreeWay.CodeCommit20150413MergePullRequestByThreeWay,
    });
}
catch (ApiException<MergePullRequestByThreeWayError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.MergePullRequestByThreeWayAsResult(new MergePullRequestByThreeWayRequest
{
    XAmzTarget = XAmzTargetMergePullRequestByThreeWay.CodeCommit20150413MergePullRequestByThreeWay,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MergePullRequestByThreeWayRequest](src/AmazonCodecommit/Requests/Operations/MergePullRequestByThreeWayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[MergePullRequestByThreeWayError](src/AmazonCodecommit/Errors/MergePullRequestByThreeWayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, MergePullRequestByThreeWayError&gt;&gt; MergePullRequestByThreeWayAsResult(MergePullRequestByThreeWayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task OverridePullRequestApprovalRules(OverridePullRequestApprovalRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets aside (overrides) all approval rule requirements for a specified pull request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.OverridePullRequestApprovalRules(new OverridePullRequestApprovalRulesRequest
    {
        XAmzTarget = XAmzTargetOverridePullRequestApprovalRules.CodeCommit20150413OverridePullRequestApprovalRules,
    });
}
catch (ApiException<OverridePullRequestApprovalRulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.OverridePullRequestApprovalRulesAsResult(
    new OverridePullRequestApprovalRulesRequest
    {
        XAmzTarget = XAmzTargetOverridePullRequestApprovalRules.CodeCommit20150413OverridePullRequestApprovalRules,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OverridePullRequestApprovalRulesRequest](src/AmazonCodecommit/Requests/Operations/OverridePullRequestApprovalRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[OverridePullRequestApprovalRulesError](src/AmazonCodecommit/Errors/OverridePullRequestApprovalRulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, OverridePullRequestApprovalRulesError&gt;&gt; OverridePullRequestApprovalRulesAsResult(OverridePullRequestApprovalRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PostCommentForComparedCommit(PostCommentForComparedCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Posts a comment on the comparison between two commits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PostCommentForComparedCommit(new PostCommentForComparedCommitRequest
    {
        XAmzTarget = XAmzTargetPostCommentForComparedCommit.CodeCommit20150413PostCommentForComparedCommit,
    });
}
catch (ApiException<PostCommentForComparedCommitError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PostCommentForComparedCommitAsResult(new PostCommentForComparedCommitRequest
{
    XAmzTarget = XAmzTargetPostCommentForComparedCommit.CodeCommit20150413PostCommentForComparedCommit,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostCommentForComparedCommitRequest](src/AmazonCodecommit/Requests/Operations/PostCommentForComparedCommitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[PostCommentForComparedCommitError](src/AmazonCodecommit/Errors/PostCommentForComparedCommitError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PostCommentForComparedCommitError&gt;&gt; PostCommentForComparedCommitAsResult(PostCommentForComparedCommitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PostCommentForPullRequest(PostCommentForPullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Posts a comment on a pull request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PostCommentForPullRequest(new PostCommentForPullRequest
    {
        XAmzTarget = XAmzTargetPostCommentForPullRequest.CodeCommit20150413PostCommentForPullRequest,
    });
}
catch (ApiException<PostCommentForPullRequestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PostCommentForPullRequestAsResult(new PostCommentForPullRequest
{
    XAmzTarget = XAmzTargetPostCommentForPullRequest.CodeCommit20150413PostCommentForPullRequest,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostCommentForPullRequest](src/AmazonCodecommit/Requests/Operations/PostCommentForPullRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[PostCommentForPullRequestError](src/AmazonCodecommit/Errors/PostCommentForPullRequestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PostCommentForPullRequestError&gt;&gt; PostCommentForPullRequestAsResult(PostCommentForPullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PostCommentReply(PostCommentReplyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Posts a comment in reply to an existing comment on a comparison between commits or a pull request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PostCommentReply(new PostCommentReplyRequest
    {
        XAmzTarget = XAmzTargetPostCommentReply.CodeCommit20150413PostCommentReply,
    });
}
catch (ApiException<PostCommentReplyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PostCommentReplyAsResult(new PostCommentReplyRequest
{
    XAmzTarget = XAmzTargetPostCommentReply.CodeCommit20150413PostCommentReply,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostCommentReplyRequest](src/AmazonCodecommit/Requests/Operations/PostCommentReplyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[PostCommentReplyError](src/AmazonCodecommit/Errors/PostCommentReplyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PostCommentReplyError&gt;&gt; PostCommentReplyAsResult(PostCommentReplyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutCommentReaction(PutCommentReactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or updates a reaction to a specified comment for the user whose identity is used to make the request. You can only add or update a reaction for yourself. You cannot add, modify, or delete a reaction for another user.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutCommentReaction(new PutCommentReactionRequest
    {
        XAmzTarget = XAmzTargetPutCommentReaction.CodeCommit20150413PutCommentReaction,
    });
}
catch (ApiException<PutCommentReactionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutCommentReactionAsResult(new PutCommentReactionRequest
{
    XAmzTarget = XAmzTargetPutCommentReaction.CodeCommit20150413PutCommentReaction,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutCommentReactionRequest](src/AmazonCodecommit/Requests/Operations/PutCommentReactionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[PutCommentReactionError](src/AmazonCodecommit/Errors/PutCommentReactionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutCommentReactionError&gt;&gt; PutCommentReactionAsResult(PutCommentReactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or updates tags for a resource in CodeCommit. For a list of valid resources in CodeCommit, see CodeCommit Resources and Operations in the CodeCommit User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResource(new TagResourceRequest
    {
        XAmzTarget = XAmzTargetTagResource.CodeCommit20150413TagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.TagResourceAsResult(new TagResourceRequest
{
    XAmzTarget = XAmzTargetTagResource.CodeCommit20150413TagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonCodecommit/Requests/Operations/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonCodecommit/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags for a resource in CodeCommit. For a list of valid resources in CodeCommit, see CodeCommit Resources and Operations in the CodeCommit User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource(new UntagResourceRequest
    {
        XAmzTarget = XAmzTargetUntagResource.CodeCommit20150413UntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UntagResourceAsResult(new UntagResourceRequest
{
    XAmzTarget = XAmzTargetUntagResource.CodeCommit20150413UntagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonCodecommit/Requests/Operations/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonCodecommit/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateApprovalRuleTemplateContent(UpdateApprovalRuleTemplateContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the content of an approval rule template. You can change the number of required approvals, the membership of the approval rule, and whether an approval pool is defined.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateApprovalRuleTemplateContent(new UpdateApprovalRuleTemplateContentRequest
    {
        XAmzTarget = XAmzTargetUpdateApprovalRuleTemplateContent.CodeCommit20150413UpdateApprovalRuleTemplateContent,
    });
}
catch (ApiException<UpdateApprovalRuleTemplateContentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateApprovalRuleTemplateContentAsResult(
    new UpdateApprovalRuleTemplateContentRequest
    {
        XAmzTarget = XAmzTargetUpdateApprovalRuleTemplateContent.CodeCommit20150413UpdateApprovalRuleTemplateContent,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApprovalRuleTemplateContentRequest](src/AmazonCodecommit/Requests/Operations/UpdateApprovalRuleTemplateContentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UpdateApprovalRuleTemplateContentError](src/AmazonCodecommit/Errors/UpdateApprovalRuleTemplateContentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateApprovalRuleTemplateContentError&gt;&gt; UpdateApprovalRuleTemplateContentAsResult(UpdateApprovalRuleTemplateContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateApprovalRuleTemplateDescription(UpdateApprovalRuleTemplateDescriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the description for a specified approval rule template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateApprovalRuleTemplateDescription(new UpdateApprovalRuleTemplateDescriptionRequest
    {
        XAmzTarget = XAmzTargetUpdateApprovalRuleTemplateDescription.CodeCommit20150413UpdateApprovalRuleTemplateDescription,
    });
}
catch (ApiException<UpdateApprovalRuleTemplateDescriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateApprovalRuleTemplateDescriptionAsResult(
    new UpdateApprovalRuleTemplateDescriptionRequest
    {
        XAmzTarget = XAmzTargetUpdateApprovalRuleTemplateDescription.CodeCommit20150413UpdateApprovalRuleTemplateDescription,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApprovalRuleTemplateDescriptionRequest](src/AmazonCodecommit/Requests/Operations/UpdateApprovalRuleTemplateDescriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UpdateApprovalRuleTemplateDescriptionError](src/AmazonCodecommit/Errors/UpdateApprovalRuleTemplateDescriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateApprovalRuleTemplateDescriptionError&gt;&gt; UpdateApprovalRuleTemplateDescriptionAsResult(UpdateApprovalRuleTemplateDescriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateApprovalRuleTemplateName(UpdateApprovalRuleTemplateNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the name of a specified approval rule template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateApprovalRuleTemplateName(new UpdateApprovalRuleTemplateNameRequest
    {
        XAmzTarget = XAmzTargetUpdateApprovalRuleTemplateName.CodeCommit20150413UpdateApprovalRuleTemplateName,
    });
}
catch (ApiException<UpdateApprovalRuleTemplateNameError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateApprovalRuleTemplateNameAsResult(new UpdateApprovalRuleTemplateNameRequest
{
    XAmzTarget = XAmzTargetUpdateApprovalRuleTemplateName.CodeCommit20150413UpdateApprovalRuleTemplateName,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApprovalRuleTemplateNameRequest](src/AmazonCodecommit/Requests/Operations/UpdateApprovalRuleTemplateNameRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UpdateApprovalRuleTemplateNameError](src/AmazonCodecommit/Errors/UpdateApprovalRuleTemplateNameError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateApprovalRuleTemplateNameError&gt;&gt; UpdateApprovalRuleTemplateNameAsResult(UpdateApprovalRuleTemplateNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDefaultBranch(UpdateDefaultBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets or changes the default branch name for the specified repository. If you use this operation to change the default branch name to the current default branch name, a success message is returned even though the default branch did not change.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateDefaultBranch(new UpdateDefaultBranchRequest
    {
        XAmzTarget = XAmzTargetUpdateDefaultBranch.CodeCommit20150413UpdateDefaultBranch,
    });
}
catch (ApiException<UpdateDefaultBranchError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateDefaultBranchAsResult(new UpdateDefaultBranchRequest
{
    XAmzTarget = XAmzTargetUpdateDefaultBranch.CodeCommit20150413UpdateDefaultBranch,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDefaultBranchRequest](src/AmazonCodecommit/Requests/Operations/UpdateDefaultBranchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UpdateDefaultBranchError](src/AmazonCodecommit/Errors/UpdateDefaultBranchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateDefaultBranchError&gt;&gt; UpdateDefaultBranchAsResult(UpdateDefaultBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdatePullRequestApprovalRuleContent(UpdatePullRequestApprovalRuleContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the structure of an approval rule created specifically for a pull request. For example, you can change the number of required approvers and the approval pool for approvers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdatePullRequestApprovalRuleContent(new UpdatePullRequestApprovalRuleContentRequest
    {
        XAmzTarget = XAmzTargetUpdatePullRequestApprovalRuleContent.CodeCommit20150413UpdatePullRequestApprovalRuleContent,
    });
}
catch (ApiException<UpdatePullRequestApprovalRuleContentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdatePullRequestApprovalRuleContentAsResult(
    new UpdatePullRequestApprovalRuleContentRequest
    {
        XAmzTarget = XAmzTargetUpdatePullRequestApprovalRuleContent.CodeCommit20150413UpdatePullRequestApprovalRuleContent,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePullRequestApprovalRuleContentRequest](src/AmazonCodecommit/Requests/Operations/UpdatePullRequestApprovalRuleContentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UpdatePullRequestApprovalRuleContentError](src/AmazonCodecommit/Errors/UpdatePullRequestApprovalRuleContentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdatePullRequestApprovalRuleContentError&gt;&gt; UpdatePullRequestApprovalRuleContentAsResult(UpdatePullRequestApprovalRuleContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdatePullRequestApprovalState(UpdatePullRequestApprovalStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the state of a user's approval on a pull request. The user is derived from the signed-in account when the request is made.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdatePullRequestApprovalState(new UpdatePullRequestApprovalStateRequest
    {
        XAmzTarget = XAmzTargetUpdatePullRequestApprovalState.CodeCommit20150413UpdatePullRequestApprovalState,
    });
}
catch (ApiException<UpdatePullRequestApprovalStateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdatePullRequestApprovalStateAsResult(new UpdatePullRequestApprovalStateRequest
{
    XAmzTarget = XAmzTargetUpdatePullRequestApprovalState.CodeCommit20150413UpdatePullRequestApprovalState,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePullRequestApprovalStateRequest](src/AmazonCodecommit/Requests/Operations/UpdatePullRequestApprovalStateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UpdatePullRequestApprovalStateError](src/AmazonCodecommit/Errors/UpdatePullRequestApprovalStateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdatePullRequestApprovalStateError&gt;&gt; UpdatePullRequestApprovalStateAsResult(UpdatePullRequestApprovalStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdatePullRequestDescription(UpdatePullRequestDescriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replaces the contents of the description of a pull request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdatePullRequestDescription(new UpdatePullRequestDescriptionRequest
    {
        XAmzTarget = XAmzTargetUpdatePullRequestDescription.CodeCommit20150413UpdatePullRequestDescription,
    });
}
catch (ApiException<UpdatePullRequestDescriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdatePullRequestDescriptionAsResult(new UpdatePullRequestDescriptionRequest
{
    XAmzTarget = XAmzTargetUpdatePullRequestDescription.CodeCommit20150413UpdatePullRequestDescription,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePullRequestDescriptionRequest](src/AmazonCodecommit/Requests/Operations/UpdatePullRequestDescriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UpdatePullRequestDescriptionError](src/AmazonCodecommit/Errors/UpdatePullRequestDescriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdatePullRequestDescriptionError&gt;&gt; UpdatePullRequestDescriptionAsResult(UpdatePullRequestDescriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdatePullRequestStatus(UpdatePullRequestStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of a pull request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdatePullRequestStatus(new UpdatePullRequestStatusRequest
    {
        XAmzTarget = XAmzTargetUpdatePullRequestStatus.CodeCommit20150413UpdatePullRequestStatus,
    });
}
catch (ApiException<UpdatePullRequestStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdatePullRequestStatusAsResult(new UpdatePullRequestStatusRequest
{
    XAmzTarget = XAmzTargetUpdatePullRequestStatus.CodeCommit20150413UpdatePullRequestStatus,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePullRequestStatusRequest](src/AmazonCodecommit/Requests/Operations/UpdatePullRequestStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UpdatePullRequestStatusError](src/AmazonCodecommit/Errors/UpdatePullRequestStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdatePullRequestStatusError&gt;&gt; UpdatePullRequestStatusAsResult(UpdatePullRequestStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdatePullRequestTitle(UpdatePullRequestTitleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replaces the title of a pull request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdatePullRequestTitle(new UpdatePullRequestTitleRequest
    {
        XAmzTarget = XAmzTargetUpdatePullRequestTitle.CodeCommit20150413UpdatePullRequestTitle,
    });
}
catch (ApiException<UpdatePullRequestTitleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdatePullRequestTitleAsResult(new UpdatePullRequestTitleRequest
{
    XAmzTarget = XAmzTargetUpdatePullRequestTitle.CodeCommit20150413UpdatePullRequestTitle,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePullRequestTitleRequest](src/AmazonCodecommit/Requests/Operations/UpdatePullRequestTitleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UpdatePullRequestTitleError](src/AmazonCodecommit/Errors/UpdatePullRequestTitleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdatePullRequestTitleError&gt;&gt; UpdatePullRequestTitleAsResult(UpdatePullRequestTitleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateRepositoryDescription(UpdateRepositoryDescriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets or changes the comment or description for a repository. The description field for a repository accepts all HTML characters and all valid Unicode characters. Applications that do not HTML-encode the description and display it in a webpage can expose users to potentially malicious code. Make sure that you HTML-encode the description field in any application that uses this API to display the repository description on a webpage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateRepositoryDescription(new UpdateRepositoryDescriptionRequest
    {
        XAmzTarget = XAmzTargetUpdateRepositoryDescription.CodeCommit20150413UpdateRepositoryDescription,
    });
}
catch (ApiException<UpdateRepositoryDescriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateRepositoryDescriptionAsResult(new UpdateRepositoryDescriptionRequest
{
    XAmzTarget = XAmzTargetUpdateRepositoryDescription.CodeCommit20150413UpdateRepositoryDescription,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRepositoryDescriptionRequest](src/AmazonCodecommit/Requests/Operations/UpdateRepositoryDescriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UpdateRepositoryDescriptionError](src/AmazonCodecommit/Errors/UpdateRepositoryDescriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateRepositoryDescriptionError&gt;&gt; UpdateRepositoryDescriptionAsResult(UpdateRepositoryDescriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateRepositoryEncryptionKey(UpdateRepositoryEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the Key Management Service encryption key used to encrypt and decrypt a CodeCommit repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateRepositoryEncryptionKey(new UpdateRepositoryEncryptionKeyRequest
    {
        XAmzTarget = XAmzTargetUpdateRepositoryEncryptionKey.CodeCommit20150413UpdateRepositoryEncryptionKey,
    });
}
catch (ApiException<UpdateRepositoryEncryptionKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateRepositoryEncryptionKeyAsResult(new UpdateRepositoryEncryptionKeyRequest
{
    XAmzTarget = XAmzTargetUpdateRepositoryEncryptionKey.CodeCommit20150413UpdateRepositoryEncryptionKey,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRepositoryEncryptionKeyRequest](src/AmazonCodecommit/Requests/Operations/UpdateRepositoryEncryptionKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UpdateRepositoryEncryptionKeyError](src/AmazonCodecommit/Errors/UpdateRepositoryEncryptionKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateRepositoryEncryptionKeyError&gt;&gt; UpdateRepositoryEncryptionKeyAsResult(UpdateRepositoryEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateRepositoryName(UpdateRepositoryNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Renames a repository. The repository name must be unique across the calling Amazon Web Services account. Repository names are limited to 100 alphanumeric, dash, and underscore characters, and cannot include certain characters. The suffix .git is prohibited. For more information about the limits on repository names, see Quotas in the CodeCommit User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateRepositoryName(new UpdateRepositoryNameRequest
    {
        XAmzTarget = XAmzTargetUpdateRepositoryName.CodeCommit20150413UpdateRepositoryName,
    });
}
catch (ApiException<UpdateRepositoryNameError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateRepositoryNameAsResult(new UpdateRepositoryNameRequest
{
    XAmzTarget = XAmzTargetUpdateRepositoryName.CodeCommit20150413UpdateRepositoryName,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRepositoryNameRequest](src/AmazonCodecommit/Requests/Operations/UpdateRepositoryNameRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[UpdateRepositoryNameError](src/AmazonCodecommit/Errors/UpdateRepositoryNameError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateRepositoryNameError&gt;&gt; UpdateRepositoryNameAsResult(UpdateRepositoryNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PullRequestApi

> Source: [PullRequestApi](src/AmazonCodecommit/Api/PullRequestApi.cs)

<details>
<summary><code>Task CreatePullRequest(CreatePullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a pull request in the specified repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PullRequestApi.CreatePullRequest(new CreatePullRequest
    {
        XAmzTarget = XAmzTargetAwsCodeCommitPullRequestApi.CodeCommit20150413CreatePullRequest,
    });
}
catch (ApiException<CreatePullRequestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PullRequestApi.CreatePullRequestAsResult(new CreatePullRequest
{
    XAmzTarget = XAmzTargetAwsCodeCommitPullRequestApi.CodeCommit20150413CreatePullRequest,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePullRequest](src/AmazonCodecommit/Requests/PullRequestApi/CreatePullRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[CreatePullRequestError](src/AmazonCodecommit/Errors/CreatePullRequestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreatePullRequestError&gt;&gt; CreatePullRequestAsResult(CreatePullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPullRequest(GetPullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a pull request in a specified repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PullRequestApi.GetPullRequest(new GetPullRequest
    {
        XAmzTarget = XAmzTargetGetPullRequest.CodeCommit20150413GetPullRequest,
    });
}
catch (ApiException<GetPullRequestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PullRequestApi.GetPullRequestAsResult(new GetPullRequest
{
    XAmzTarget = XAmzTargetGetPullRequest.CodeCommit20150413GetPullRequest,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPullRequest](src/AmazonCodecommit/Requests/PullRequestApi/GetPullRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetPullRequestError](src/AmazonCodecommit/Errors/GetPullRequestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPullRequestError&gt;&gt; GetPullRequestAsResult(GetPullRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPullRequests(ListPullRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of pull requests for a specified repository. The return list can be refined by pull request status or pull request author ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PullRequestApi.ListPullRequests(new ListPullRequestsRequest
    {
        XAmzTarget = XAmzTargetListPullRequests.CodeCommit20150413ListPullRequests,
    });
}
catch (ApiException<ListPullRequestsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PullRequestApi.ListPullRequestsAsResult(new ListPullRequestsRequest
{
    XAmzTarget = XAmzTargetListPullRequests.CodeCommit20150413ListPullRequests,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPullRequestsRequest](src/AmazonCodecommit/Requests/PullRequestApi/ListPullRequestsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[ListPullRequestsError](src/AmazonCodecommit/Errors/ListPullRequestsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListPullRequestsError&gt;&gt; ListPullRequestsAsResult(ListPullRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Repository

> Source: [Repository](src/AmazonCodecommit/Api/Repository.cs)

<details>
<summary><code>Task BatchGetRepositories(BatchGetRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about one or more repositories. The description field for a repository accepts all HTML characters and all valid Unicode characters. Applications that do not HTML-encode the description and display it in a webpage can expose users to potentially malicious code. Make sure that you HTML-encode the description field in any application that uses this API to display the repository description on a webpage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Repository.BatchGetRepositories(new BatchGetRepositoriesRequest
    {
        XAmzTarget = XAmzTargetAwsCodeCommitRepositoryApi.CodeCommit20150413BatchGetRepositories,
    });
}
catch (ApiException<BatchGetRepositoriesApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Repository.BatchGetRepositoriesAsResult(new BatchGetRepositoriesRequest
{
    XAmzTarget = XAmzTargetAwsCodeCommitRepositoryApi.CodeCommit20150413BatchGetRepositories,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetRepositoriesRequest](src/AmazonCodecommit/Requests/Repository/BatchGetRepositoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[BatchGetRepositoriesApiError](src/AmazonCodecommit/Errors/BatchGetRepositoriesApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetRepositoriesApiError&gt;&gt; BatchGetRepositoriesAsResult(BatchGetRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateRepository(CreateRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new, empty repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Repository.CreateRepository(new CreateRepositoryRequest
    {
        XAmzTarget = XAmzTargetCreateRepository.CodeCommit20150413CreateRepository,
    });
}
catch (ApiException<CreateRepositoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Repository.CreateRepositoryAsResult(new CreateRepositoryRequest
{
    XAmzTarget = XAmzTargetCreateRepository.CodeCommit20150413CreateRepository,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRepositoryRequest](src/AmazonCodecommit/Requests/Repository/CreateRepositoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[CreateRepositoryError](src/AmazonCodecommit/Errors/CreateRepositoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateRepositoryError&gt;&gt; CreateRepositoryAsResult(CreateRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteRepository(DeleteRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a repository. If a specified repository was already deleted, a null repository ID is returned. Deleting a repository also deletes all associated objects and metadata. After a repository is deleted, all future push calls to the deleted repository fail.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Repository.DeleteRepository(new DeleteRepositoryRequest
    {
        XAmzTarget = XAmzTargetDeleteRepository.CodeCommit20150413DeleteRepository,
    });
}
catch (ApiException<DeleteRepositoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Repository.DeleteRepositoryAsResult(new DeleteRepositoryRequest
{
    XAmzTarget = XAmzTargetDeleteRepository.CodeCommit20150413DeleteRepository,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRepositoryRequest](src/AmazonCodecommit/Requests/Repository/DeleteRepositoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[DeleteRepositoryError](src/AmazonCodecommit/Errors/DeleteRepositoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteRepositoryError&gt;&gt; DeleteRepositoryAsResult(DeleteRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRepository(GetRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a repository. The description field for a repository accepts all HTML characters and all valid Unicode characters. Applications that do not HTML-encode the description and display it in a webpage can expose users to potentially malicious code. Make sure that you HTML-encode the description field in any application that uses this API to display the repository description on a webpage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Repository.GetRepository(new GetRepositoryRequest
    {
        XAmzTarget = XAmzTargetGetRepository.CodeCommit20150413GetRepository,
    });
}
catch (ApiException<GetRepositoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Repository.GetRepositoryAsResult(new GetRepositoryRequest
{
    XAmzTarget = XAmzTargetGetRepository.CodeCommit20150413GetRepository,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRepositoryRequest](src/AmazonCodecommit/Requests/Repository/GetRepositoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetRepositoryError](src/AmazonCodecommit/Errors/GetRepositoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetRepositoryError&gt;&gt; GetRepositoryAsResult(GetRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRepositories(ListRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more repositories.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Repository.ListRepositories(new ListRepositoriesRequest
    {
        XAmzTarget = XAmzTargetListRepositories.CodeCommit20150413ListRepositories,
    });
}
catch (ApiException<ListRepositoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Repository.ListRepositoriesAsResult(new ListRepositoriesRequest
{
    XAmzTarget = XAmzTargetListRepositories.CodeCommit20150413ListRepositories,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRepositoriesRequest](src/AmazonCodecommit/Requests/Repository/ListRepositoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[ListRepositoriesError](src/AmazonCodecommit/Errors/ListRepositoriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListRepositoriesError&gt;&gt; ListRepositoriesAsResult(ListRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRepositoriesForApprovalRuleTemplate(ListRepositoriesForApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all repositories associated with the specified approval rule template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Repository.ListRepositoriesForApprovalRuleTemplate(new ListRepositoriesForApprovalRuleTemplateRequest
    {
        XAmzTarget = XAmzTargetListRepositoriesForApprovalRuleTemplate.CodeCommit20150413ListRepositoriesForApprovalRuleTemplate,
    });
}
catch (ApiException<ListRepositoriesForApprovalRuleTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Repository.ListRepositoriesForApprovalRuleTemplateAsResult(
    new ListRepositoriesForApprovalRuleTemplateRequest
    {
        XAmzTarget = XAmzTargetListRepositoriesForApprovalRuleTemplate.CodeCommit20150413ListRepositoriesForApprovalRuleTemplate,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRepositoriesForApprovalRuleTemplateRequest](src/AmazonCodecommit/Requests/Repository/ListRepositoriesForApprovalRuleTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[ListRepositoriesForApprovalRuleTemplateError](src/AmazonCodecommit/Errors/ListRepositoriesForApprovalRuleTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListRepositoriesForApprovalRuleTemplateError&gt;&gt; ListRepositoriesForApprovalRuleTemplateAsResult(ListRepositoriesForApprovalRuleTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RepositoryTriggerApi

> Source: [RepositoryTriggerApi](src/AmazonCodecommit/Api/RepositoryTriggerApi.cs)

<details>
<summary><code>Task GetRepositoryTriggers(GetRepositoryTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about triggers configured for a repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RepositoryTriggerApi.GetRepositoryTriggers(new GetRepositoryTriggersRequest
    {
        XAmzTarget = XAmzTargetAwsCodeCommitRepositoryTriggerApi.CodeCommit20150413GetRepositoryTriggers,
    });
}
catch (ApiException<GetRepositoryTriggersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RepositoryTriggerApi.GetRepositoryTriggersAsResult(new GetRepositoryTriggersRequest
{
    XAmzTarget = XAmzTargetAwsCodeCommitRepositoryTriggerApi.CodeCommit20150413GetRepositoryTriggers,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRepositoryTriggersRequest](src/AmazonCodecommit/Requests/RepositoryTriggerApi/GetRepositoryTriggersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[GetRepositoryTriggersError](src/AmazonCodecommit/Errors/GetRepositoryTriggersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetRepositoryTriggersError&gt;&gt; GetRepositoryTriggersAsResult(GetRepositoryTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutRepositoryTriggers(PutRepositoryTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replaces all triggers for a repository. Used to create or delete triggers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RepositoryTriggerApi.PutRepositoryTriggers(new PutRepositoryTriggersRequest
    {
        XAmzTarget = XAmzTargetPutRepositoryTriggers.CodeCommit20150413PutRepositoryTriggers,
    });
}
catch (ApiException<PutRepositoryTriggersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RepositoryTriggerApi.PutRepositoryTriggersAsResult(new PutRepositoryTriggersRequest
{
    XAmzTarget = XAmzTargetPutRepositoryTriggers.CodeCommit20150413PutRepositoryTriggers,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRepositoryTriggersRequest](src/AmazonCodecommit/Requests/RepositoryTriggerApi/PutRepositoryTriggersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[PutRepositoryTriggersError](src/AmazonCodecommit/Errors/PutRepositoryTriggersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutRepositoryTriggersError&gt;&gt; PutRepositoryTriggersAsResult(PutRepositoryTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TestRepositoryTriggers(TestRepositoryTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tests the functionality of repository triggers by sending information to the trigger target. If real data is available in the repository, the test sends data from the last commit. If no data is available, sample data is generated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RepositoryTriggerApi.TestRepositoryTriggers(new TestRepositoryTriggersRequest
    {
        XAmzTarget = XAmzTargetTestRepositoryTriggers.CodeCommit20150413TestRepositoryTriggers,
    });
}
catch (ApiException<TestRepositoryTriggersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RepositoryTriggerApi.TestRepositoryTriggersAsResult(new TestRepositoryTriggersRequest
{
    XAmzTarget = XAmzTargetTestRepositoryTriggers.CodeCommit20150413TestRepositoryTriggers,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestRepositoryTriggersRequest](src/AmazonCodecommit/Requests/RepositoryTriggerApi/TestRepositoryTriggersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodecommit/Core/Exceptions/ApiException.cs)&lt;[TestRepositoryTriggersError](src/AmazonCodecommit/Errors/TestRepositoryTriggersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TestRepositoryTriggersError&gt;&gt; TestRepositoryTriggersAsResult(TestRepositoryTriggersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

