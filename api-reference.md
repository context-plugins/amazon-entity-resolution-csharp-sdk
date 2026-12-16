# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonEntityResolutionClient](src/AmazonEntityResolution/AmazonEntityResolutionClient.cs)

## Idmappingworkflows

> Source: [Idmappingworkflows](src/AmazonEntityResolution/Api/Idmappingworkflows.cs)

<details>
<summary><code>Task&lt;CreateIdMappingWorkflowOutput&gt; CreateIdMappingWorkflow(CreateIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an IdMappingWorkflow object which stores the configuration of the data processing job to be run. Each IdMappingWorkflow must have a unique workflow name. To modify an existing workflow, use the UpdateIdMappingWorkflow API. Incremental processing is not supported for ID mapping workflows.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idmappingworkflows.CreateIdMappingWorkflow(new CreateIdMappingWorkflowRequest());
    // TODO: Handle 'response' of type CreateIdMappingWorkflowOutput
}
catch (ApiException<CreateIdMappingWorkflowError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Idmappingworkflows.CreateIdMappingWorkflowAsResult(new CreateIdMappingWorkflowRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateIdMappingWorkflowOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIdMappingWorkflowRequest](src/AmazonEntityResolution/Requests/Idmappingworkflows/CreateIdMappingWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateIdMappingWorkflowOutput](src/AmazonEntityResolution/Models/CreateIdMappingWorkflowOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[CreateIdMappingWorkflowError](src/AmazonEntityResolution/Errors/CreateIdMappingWorkflowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateIdMappingWorkflowOutput, CreateIdMappingWorkflowError&gt;&gt; CreateIdMappingWorkflowAsResult(CreateIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteIdMappingWorkflowOutput&gt; DeleteIdMappingWorkflow(DeleteIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the IdMappingWorkflow with a given name. This operation returns a ResourceNotFoundException if a workflow with the given name does not exist.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idmappingworkflows.DeleteIdMappingWorkflow(new DeleteIdMappingWorkflowRequest
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteIdMappingWorkflowOutput
}
catch (ApiException<DeleteIdMappingWorkflowError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Idmappingworkflows.DeleteIdMappingWorkflowAsResult(new DeleteIdMappingWorkflowRequest
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteIdMappingWorkflowOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIdMappingWorkflowRequest](src/AmazonEntityResolution/Requests/Idmappingworkflows/DeleteIdMappingWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteIdMappingWorkflowOutput](src/AmazonEntityResolution/Models/DeleteIdMappingWorkflowOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[DeleteIdMappingWorkflowError](src/AmazonEntityResolution/Errors/DeleteIdMappingWorkflowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteIdMappingWorkflowOutput, DeleteIdMappingWorkflowError&gt;&gt; DeleteIdMappingWorkflowAsResult(DeleteIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetIdMappingWorkflowOutput&gt; GetIdMappingWorkflow(GetIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the IdMappingWorkflow with a given name, if it exists.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idmappingworkflows.GetIdMappingWorkflow(new GetIdMappingWorkflowRequest
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type GetIdMappingWorkflowOutput
}
catch (ApiException<GetIdMappingWorkflowError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Idmappingworkflows.GetIdMappingWorkflowAsResult(new GetIdMappingWorkflowRequest
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetIdMappingWorkflowOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIdMappingWorkflowRequest](src/AmazonEntityResolution/Requests/Idmappingworkflows/GetIdMappingWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIdMappingWorkflowOutput](src/AmazonEntityResolution/Models/GetIdMappingWorkflowOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[GetIdMappingWorkflowError](src/AmazonEntityResolution/Errors/GetIdMappingWorkflowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetIdMappingWorkflowOutput, GetIdMappingWorkflowError&gt;&gt; GetIdMappingWorkflowAsResult(GetIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIdMappingWorkflowsOutput&gt; ListIdMappingWorkflows(ListIdMappingWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the IdMappingWorkflows that have been created for an Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idmappingworkflows.ListIdMappingWorkflows(new ListIdMappingWorkflowsRequest());
    // TODO: Handle 'response' of type ListIdMappingWorkflowsOutput
}
catch (ApiException<ListIdMappingWorkflowsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Idmappingworkflows.ListIdMappingWorkflowsAsResult(new ListIdMappingWorkflowsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListIdMappingWorkflowsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIdMappingWorkflowsRequest](src/AmazonEntityResolution/Requests/Idmappingworkflows/ListIdMappingWorkflowsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIdMappingWorkflowsOutput](src/AmazonEntityResolution/Models/ListIdMappingWorkflowsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[ListIdMappingWorkflowsError](src/AmazonEntityResolution/Errors/ListIdMappingWorkflowsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListIdMappingWorkflowsOutput, ListIdMappingWorkflowsError&gt;&gt; ListIdMappingWorkflowsAsResult(ListIdMappingWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateIdMappingWorkflowOutput&gt; UpdateIdMappingWorkflow(UpdateIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing IdMappingWorkflow. This method is identical to CreateIdMappingWorkflow, except it uses an HTTP PUT request instead of a POST request, and the IdMappingWorkflow must already exist for the method to succeed. Incremental processing is not supported for ID mapping workflows.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idmappingworkflows.UpdateIdMappingWorkflow(new UpdateIdMappingWorkflowRequest
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateIdMappingWorkflowOutput
}
catch (ApiException<UpdateIdMappingWorkflowError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Idmappingworkflows.UpdateIdMappingWorkflowAsResult(new UpdateIdMappingWorkflowRequest
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateIdMappingWorkflowOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIdMappingWorkflowRequest](src/AmazonEntityResolution/Requests/Idmappingworkflows/UpdateIdMappingWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateIdMappingWorkflowOutput](src/AmazonEntityResolution/Models/UpdateIdMappingWorkflowOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[UpdateIdMappingWorkflowError](src/AmazonEntityResolution/Errors/UpdateIdMappingWorkflowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateIdMappingWorkflowOutput, UpdateIdMappingWorkflowError&gt;&gt; UpdateIdMappingWorkflowAsResult(UpdateIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Idnamespaces

> Source: [Idnamespaces](src/AmazonEntityResolution/Api/Idnamespaces.cs)

<details>
<summary><code>Task&lt;CreateIdNamespaceOutput&gt; CreateIdNamespace(CreateIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an ID namespace object which will help customers provide metadata explaining their dataset and how to use it. Each ID namespace must have a unique name. To modify an existing ID namespace, use the UpdateIdNamespace API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idnamespaces.CreateIdNamespace(new CreateIdNamespaceRequest());
    // TODO: Handle 'response' of type CreateIdNamespaceOutput
}
catch (ApiException<CreateIdNamespaceError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Idnamespaces.CreateIdNamespaceAsResult(new CreateIdNamespaceRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateIdNamespaceOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIdNamespaceRequest](src/AmazonEntityResolution/Requests/Idnamespaces/CreateIdNamespaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateIdNamespaceOutput](src/AmazonEntityResolution/Models/CreateIdNamespaceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[CreateIdNamespaceError](src/AmazonEntityResolution/Errors/CreateIdNamespaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateIdNamespaceOutput, CreateIdNamespaceError&gt;&gt; CreateIdNamespaceAsResult(CreateIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteIdNamespaceOutput&gt; DeleteIdNamespace(DeleteIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the IdNamespace with a given name. This operation returns a ResourceNotFoundException if an ID namespace with the given name does not exist.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idnamespaces.DeleteIdNamespace(new DeleteIdNamespaceRequest
    {
        IdNamespaceName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteIdNamespaceOutput
}
catch (ApiException<DeleteIdNamespaceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Idnamespaces.DeleteIdNamespaceAsResult(new DeleteIdNamespaceRequest
{
    IdNamespaceName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteIdNamespaceOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIdNamespaceRequest](src/AmazonEntityResolution/Requests/Idnamespaces/DeleteIdNamespaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteIdNamespaceOutput](src/AmazonEntityResolution/Models/DeleteIdNamespaceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[DeleteIdNamespaceError](src/AmazonEntityResolution/Errors/DeleteIdNamespaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteIdNamespaceOutput, DeleteIdNamespaceError&gt;&gt; DeleteIdNamespaceAsResult(DeleteIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetIdNamespaceOutput&gt; GetIdNamespace(GetIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the IdNamespace with a given name, if it exists.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idnamespaces.GetIdNamespace(new GetIdNamespaceRequest
    {
        IdNamespaceName = "some example string",
    });
    // TODO: Handle 'response' of type GetIdNamespaceOutput
}
catch (ApiException<GetIdNamespaceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Idnamespaces.GetIdNamespaceAsResult(new GetIdNamespaceRequest
{
    IdNamespaceName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetIdNamespaceOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIdNamespaceRequest](src/AmazonEntityResolution/Requests/Idnamespaces/GetIdNamespaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIdNamespaceOutput](src/AmazonEntityResolution/Models/GetIdNamespaceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[GetIdNamespaceError](src/AmazonEntityResolution/Errors/GetIdNamespaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetIdNamespaceOutput, GetIdNamespaceError&gt;&gt; GetIdNamespaceAsResult(GetIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIdNamespacesOutput&gt; ListIdNamespaces(ListIdNamespacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all ID namespaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idnamespaces.ListIdNamespaces(new ListIdNamespacesRequest());
    // TODO: Handle 'response' of type ListIdNamespacesOutput
}
catch (ApiException<ListIdNamespacesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Idnamespaces.ListIdNamespacesAsResult(new ListIdNamespacesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListIdNamespacesOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIdNamespacesRequest](src/AmazonEntityResolution/Requests/Idnamespaces/ListIdNamespacesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIdNamespacesOutput](src/AmazonEntityResolution/Models/ListIdNamespacesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[ListIdNamespacesError](src/AmazonEntityResolution/Errors/ListIdNamespacesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListIdNamespacesOutput, ListIdNamespacesError&gt;&gt; ListIdNamespacesAsResult(ListIdNamespacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateIdNamespaceOutput&gt; UpdateIdNamespace(UpdateIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing ID namespace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idnamespaces.UpdateIdNamespace(new UpdateIdNamespaceRequest
    {
        IdNamespaceName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateIdNamespaceOutput
}
catch (ApiException<UpdateIdNamespaceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Idnamespaces.UpdateIdNamespaceAsResult(new UpdateIdNamespaceRequest
{
    IdNamespaceName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateIdNamespaceOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIdNamespaceRequest](src/AmazonEntityResolution/Requests/Idnamespaces/UpdateIdNamespaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateIdNamespaceOutput](src/AmazonEntityResolution/Models/UpdateIdNamespaceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[UpdateIdNamespaceError](src/AmazonEntityResolution/Errors/UpdateIdNamespaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateIdNamespaceOutput, UpdateIdNamespaceError&gt;&gt; UpdateIdNamespaceAsResult(UpdateIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Jobs

> Source: [Jobs](src/AmazonEntityResolution/Api/Jobs.cs)

<details>
<summary><code>Task&lt;GetIdMappingJobOutput&gt; GetIdMappingJob(GetIdMappingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the status, metrics, and errors (if there are any) that are associated with a job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.GetIdMappingJob(new GetIdMappingJobRequest
    {
        WorkflowName = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type GetIdMappingJobOutput
}
catch (ApiException<GetIdMappingJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.GetIdMappingJobAsResult(new GetIdMappingJobRequest
{
    WorkflowName = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetIdMappingJobOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIdMappingJobRequest](src/AmazonEntityResolution/Requests/Jobs/GetIdMappingJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIdMappingJobOutput](src/AmazonEntityResolution/Models/GetIdMappingJobOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[GetIdMappingJobError](src/AmazonEntityResolution/Errors/GetIdMappingJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetIdMappingJobOutput, GetIdMappingJobError&gt;&gt; GetIdMappingJobAsResult(GetIdMappingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMatchingJobOutput&gt; GetMatchingJob(GetMatchingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the status, metrics, and errors (if there are any) that are associated with a job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.GetMatchingJob(new GetMatchingJobRequest
    {
        WorkflowName = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type GetMatchingJobOutput
}
catch (ApiException<GetMatchingJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.GetMatchingJobAsResult(new GetMatchingJobRequest
{
    WorkflowName = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMatchingJobOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMatchingJobRequest](src/AmazonEntityResolution/Requests/Jobs/GetMatchingJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMatchingJobOutput](src/AmazonEntityResolution/Models/GetMatchingJobOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[GetMatchingJobError](src/AmazonEntityResolution/Errors/GetMatchingJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMatchingJobOutput, GetMatchingJobError&gt;&gt; GetMatchingJobAsResult(GetMatchingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIdMappingJobsOutput&gt; ListIdMappingJobs(ListIdMappingJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all ID mapping jobs for a given workflow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListIdMappingJobs(new ListIdMappingJobsRequest
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type ListIdMappingJobsOutput
}
catch (ApiException<ListIdMappingJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.ListIdMappingJobsAsResult(new ListIdMappingJobsRequest
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListIdMappingJobsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIdMappingJobsRequest](src/AmazonEntityResolution/Requests/Jobs/ListIdMappingJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIdMappingJobsOutput](src/AmazonEntityResolution/Models/ListIdMappingJobsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[ListIdMappingJobsError](src/AmazonEntityResolution/Errors/ListIdMappingJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListIdMappingJobsOutput, ListIdMappingJobsError&gt;&gt; ListIdMappingJobsAsResult(ListIdMappingJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMatchingJobsOutput&gt; ListMatchingJobs(ListMatchingJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all jobs for a given workflow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListMatchingJobs(new ListMatchingJobsRequest
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type ListMatchingJobsOutput
}
catch (ApiException<ListMatchingJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.ListMatchingJobsAsResult(new ListMatchingJobsRequest
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMatchingJobsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMatchingJobsRequest](src/AmazonEntityResolution/Requests/Jobs/ListMatchingJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMatchingJobsOutput](src/AmazonEntityResolution/Models/ListMatchingJobsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[ListMatchingJobsError](src/AmazonEntityResolution/Errors/ListMatchingJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMatchingJobsOutput, ListMatchingJobsError&gt;&gt; ListMatchingJobsAsResult(ListMatchingJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartIdMappingJobOutput&gt; StartIdMappingJob(StartIdMappingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the IdMappingJob of a workflow. The workflow must have previously been created using the CreateIdMappingWorkflow endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.StartIdMappingJob(new StartIdMappingJobRequest
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type StartIdMappingJobOutput
}
catch (ApiException<StartIdMappingJobError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.StartIdMappingJobAsResult(new StartIdMappingJobRequest
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartIdMappingJobOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartIdMappingJobRequest](src/AmazonEntityResolution/Requests/Jobs/StartIdMappingJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartIdMappingJobOutput](src/AmazonEntityResolution/Models/StartIdMappingJobOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[StartIdMappingJobError](src/AmazonEntityResolution/Errors/StartIdMappingJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartIdMappingJobOutput, StartIdMappingJobError&gt;&gt; StartIdMappingJobAsResult(StartIdMappingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartMatchingJobOutput&gt; StartMatchingJob(StartMatchingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the MatchingJob of a workflow. The workflow must have previously been created using the CreateMatchingWorkflow endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.StartMatchingJob(new StartMatchingJobRequest
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type StartMatchingJobOutput
}
catch (ApiException<StartMatchingJobError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.StartMatchingJobAsResult(new StartMatchingJobRequest
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartMatchingJobOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMatchingJobRequest](src/AmazonEntityResolution/Requests/Jobs/StartMatchingJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartMatchingJobOutput](src/AmazonEntityResolution/Models/StartMatchingJobOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[StartMatchingJobError](src/AmazonEntityResolution/Errors/StartMatchingJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartMatchingJobOutput, StartMatchingJobError&gt;&gt; StartMatchingJobAsResult(StartMatchingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Matchingworkflows

> Source: [Matchingworkflows](src/AmazonEntityResolution/Api/Matchingworkflows.cs)

<details>
<summary><code>Task&lt;CreateMatchingWorkflowOutput&gt; CreateMatchingWorkflow(CreateMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a matching workflow that defines the configuration for a data processing job. The workflow name must be unique. To modify an existing workflow, use UpdateMatchingWorkflow. For workflows where resolutionType is PROVIDER, incremental processing is not supported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Matchingworkflows.CreateMatchingWorkflow(new CreateMatchingWorkflowRequest());
    // TODO: Handle 'response' of type CreateMatchingWorkflowOutput
}
catch (ApiException<CreateMatchingWorkflowError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Matchingworkflows.CreateMatchingWorkflowAsResult(new CreateMatchingWorkflowRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateMatchingWorkflowOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMatchingWorkflowRequest](src/AmazonEntityResolution/Requests/Matchingworkflows/CreateMatchingWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMatchingWorkflowOutput](src/AmazonEntityResolution/Models/CreateMatchingWorkflowOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[CreateMatchingWorkflowError](src/AmazonEntityResolution/Errors/CreateMatchingWorkflowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateMatchingWorkflowOutput, CreateMatchingWorkflowError&gt;&gt; CreateMatchingWorkflowAsResult(CreateMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteMatchingWorkflowOutput&gt; DeleteMatchingWorkflow(DeleteMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the MatchingWorkflow with a given name. This operation returns a ResourceNotFoundException if a workflow with the given name does not exist.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Matchingworkflows.DeleteMatchingWorkflow(new DeleteMatchingWorkflowRequest
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteMatchingWorkflowOutput
}
catch (ApiException<DeleteMatchingWorkflowError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Matchingworkflows.DeleteMatchingWorkflowAsResult(new DeleteMatchingWorkflowRequest
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteMatchingWorkflowOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMatchingWorkflowRequest](src/AmazonEntityResolution/Requests/Matchingworkflows/DeleteMatchingWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteMatchingWorkflowOutput](src/AmazonEntityResolution/Models/DeleteMatchingWorkflowOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[DeleteMatchingWorkflowError](src/AmazonEntityResolution/Errors/DeleteMatchingWorkflowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteMatchingWorkflowOutput, DeleteMatchingWorkflowError&gt;&gt; DeleteMatchingWorkflowAsResult(DeleteMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMatchIdOutput&gt; GetMatchId(GetMatchIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the corresponding Match ID of a customer record if the record has been processed in a rule-based matching workflow. You can call this API as a dry run of an incremental load on the rule-based matching workflow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Matchingworkflows.GetMatchId(new GetMatchIdRequest
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type GetMatchIdOutput
}
catch (ApiException<GetMatchIdError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Matchingworkflows.GetMatchIdAsResult(new GetMatchIdRequest
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMatchIdOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMatchIdRequest](src/AmazonEntityResolution/Requests/Matchingworkflows/GetMatchIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMatchIdOutput](src/AmazonEntityResolution/Models/GetMatchIdOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[GetMatchIdError](src/AmazonEntityResolution/Errors/GetMatchIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMatchIdOutput, GetMatchIdError&gt;&gt; GetMatchIdAsResult(GetMatchIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMatchingJobOutput&gt; GetMatchingJob2(GetMatchingJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the status, metrics, and errors (if there are any) that are associated with a job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Matchingworkflows.GetMatchingJob2(new GetMatchingJob2Request
    {
        WorkflowName = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type GetMatchingJobOutput
}
catch (ApiException<GetMatchingJob2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Matchingworkflows.GetMatchingJob2AsResult(new GetMatchingJob2Request
{
    WorkflowName = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMatchingJobOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMatchingJob2Request](src/AmazonEntityResolution/Requests/Matchingworkflows/GetMatchingJob2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMatchingJobOutput](src/AmazonEntityResolution/Models/GetMatchingJobOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[GetMatchingJob2Error](src/AmazonEntityResolution/Errors/GetMatchingJob2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMatchingJobOutput, GetMatchingJob2Error&gt;&gt; GetMatchingJob2AsResult(GetMatchingJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMatchingWorkflowOutput&gt; GetMatchingWorkflow(GetMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the MatchingWorkflow with a given name, if it exists.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Matchingworkflows.GetMatchingWorkflow(new GetMatchingWorkflowRequest
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type GetMatchingWorkflowOutput
}
catch (ApiException<GetMatchingWorkflowError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Matchingworkflows.GetMatchingWorkflowAsResult(new GetMatchingWorkflowRequest
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMatchingWorkflowOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMatchingWorkflowRequest](src/AmazonEntityResolution/Requests/Matchingworkflows/GetMatchingWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMatchingWorkflowOutput](src/AmazonEntityResolution/Models/GetMatchingWorkflowOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[GetMatchingWorkflowError](src/AmazonEntityResolution/Errors/GetMatchingWorkflowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMatchingWorkflowOutput, GetMatchingWorkflowError&gt;&gt; GetMatchingWorkflowAsResult(GetMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMatchingJobsOutput&gt; ListMatchingJobs2(ListMatchingJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all jobs for a given workflow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Matchingworkflows.ListMatchingJobs2(new ListMatchingJobs2Request
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type ListMatchingJobsOutput
}
catch (ApiException<ListMatchingJobs2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Matchingworkflows.ListMatchingJobs2AsResult(new ListMatchingJobs2Request
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMatchingJobsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMatchingJobs2Request](src/AmazonEntityResolution/Requests/Matchingworkflows/ListMatchingJobs2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMatchingJobsOutput](src/AmazonEntityResolution/Models/ListMatchingJobsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[ListMatchingJobs2Error](src/AmazonEntityResolution/Errors/ListMatchingJobs2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMatchingJobsOutput, ListMatchingJobs2Error&gt;&gt; ListMatchingJobs2AsResult(ListMatchingJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMatchingWorkflowsOutput&gt; ListMatchingWorkflows(ListMatchingWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the MatchingWorkflows that have been created for an Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Matchingworkflows.ListMatchingWorkflows(new ListMatchingWorkflowsRequest());
    // TODO: Handle 'response' of type ListMatchingWorkflowsOutput
}
catch (ApiException<ListMatchingWorkflowsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Matchingworkflows.ListMatchingWorkflowsAsResult(new ListMatchingWorkflowsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMatchingWorkflowsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMatchingWorkflowsRequest](src/AmazonEntityResolution/Requests/Matchingworkflows/ListMatchingWorkflowsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMatchingWorkflowsOutput](src/AmazonEntityResolution/Models/ListMatchingWorkflowsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[ListMatchingWorkflowsError](src/AmazonEntityResolution/Errors/ListMatchingWorkflowsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMatchingWorkflowsOutput, ListMatchingWorkflowsError&gt;&gt; ListMatchingWorkflowsAsResult(ListMatchingWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartMatchingJobOutput&gt; StartMatchingJob2(StartMatchingJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the MatchingJob of a workflow. The workflow must have previously been created using the CreateMatchingWorkflow endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Matchingworkflows.StartMatchingJob2(new StartMatchingJob2Request
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type StartMatchingJobOutput
}
catch (ApiException<StartMatchingJob2Error> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Matchingworkflows.StartMatchingJob2AsResult(new StartMatchingJob2Request
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartMatchingJobOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMatchingJob2Request](src/AmazonEntityResolution/Requests/Matchingworkflows/StartMatchingJob2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartMatchingJobOutput](src/AmazonEntityResolution/Models/StartMatchingJobOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[StartMatchingJob2Error](src/AmazonEntityResolution/Errors/StartMatchingJob2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartMatchingJobOutput, StartMatchingJob2Error&gt;&gt; StartMatchingJob2AsResult(StartMatchingJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateMatchingWorkflowOutput&gt; UpdateMatchingWorkflow(UpdateMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing matching workflow. The workflow must already exist for this operation to succeed. For workflows where resolutionType is PROVIDER, incremental processing is not supported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Matchingworkflows.UpdateMatchingWorkflow(new UpdateMatchingWorkflowRequest
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateMatchingWorkflowOutput
}
catch (ApiException<UpdateMatchingWorkflowError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Matchingworkflows.UpdateMatchingWorkflowAsResult(new UpdateMatchingWorkflowRequest
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateMatchingWorkflowOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMatchingWorkflowRequest](src/AmazonEntityResolution/Requests/Matchingworkflows/UpdateMatchingWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateMatchingWorkflowOutput](src/AmazonEntityResolution/Models/UpdateMatchingWorkflowOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[UpdateMatchingWorkflowError](src/AmazonEntityResolution/Errors/UpdateMatchingWorkflowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateMatchingWorkflowOutput, UpdateMatchingWorkflowError&gt;&gt; UpdateMatchingWorkflowAsResult(UpdateMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonEntityResolution/Api/Operations.cs)

<details>
<summary><code>Task&lt;BatchDeleteUniqueIdOutput&gt; BatchDeleteUniqueId(BatchDeleteUniqueIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes multiple unique IDs in a matching workflow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchDeleteUniqueId(new BatchDeleteUniqueIdRequest
    {
        WorkflowName = "some example string",
        UniqueIds = ["some example string"],
    });
    // TODO: Handle 'response' of type BatchDeleteUniqueIdOutput
}
catch (ApiException<BatchDeleteUniqueIdError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchDeleteUniqueIdAsResult(new BatchDeleteUniqueIdRequest
{
    WorkflowName = "some example string",
    UniqueIds = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchDeleteUniqueIdOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDeleteUniqueIdRequest](src/AmazonEntityResolution/Requests/Operations/BatchDeleteUniqueIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDeleteUniqueIdOutput](src/AmazonEntityResolution/Models/BatchDeleteUniqueIdOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[BatchDeleteUniqueIdError](src/AmazonEntityResolution/Errors/BatchDeleteUniqueIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchDeleteUniqueIdOutput, BatchDeleteUniqueIdError&gt;&gt; BatchDeleteUniqueIdAsResult(BatchDeleteUniqueIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GenerateMatchIdOutput&gt; GenerateMatchId(GenerateMatchIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates or retrieves Match IDs for records using a rule-based matching workflow. When you call this operation, it processes your records against the workflow's matching rules to identify potential matches. For existing records, it retrieves their Match IDs and associated rules. For records without matches, it generates new Match IDs. The operation saves results to Amazon S3. The processing type (processingType) you choose affects both the accuracy and response time of the operation. Additional charges apply for each API call, whether made through the Entity Resolution console or directly via the API. The rule-based matching workflow must exist and be active before calling this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GenerateMatchId(new GenerateMatchIdRequest
    {
        WorkflowName = "some example string",
    });
    // TODO: Handle 'response' of type GenerateMatchIdOutput
}
catch (ApiException<GenerateMatchIdError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GenerateMatchIdAsResult(new GenerateMatchIdRequest
{
    WorkflowName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GenerateMatchIdOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GenerateMatchIdRequest](src/AmazonEntityResolution/Requests/Operations/GenerateMatchIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GenerateMatchIdOutput](src/AmazonEntityResolution/Models/GenerateMatchIdOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[GenerateMatchIdError](src/AmazonEntityResolution/Errors/GenerateMatchIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GenerateMatchIdOutput, GenerateMatchIdError&gt;&gt; GenerateMatchIdAsResult(GenerateMatchIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetProviderServiceOutput&gt; GetProviderService(GetProviderServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the ProviderService of a given name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetProviderService(new GetProviderServiceRequest
    {
        ProviderName = "some example string",
        ProviderServiceName = "some example string",
    });
    // TODO: Handle 'response' of type GetProviderServiceOutput
}
catch (ApiException<GetProviderServiceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetProviderServiceAsResult(new GetProviderServiceRequest
{
    ProviderName = "some example string",
    ProviderServiceName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetProviderServiceOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProviderServiceRequest](src/AmazonEntityResolution/Requests/Operations/GetProviderServiceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProviderServiceOutput](src/AmazonEntityResolution/Models/GetProviderServiceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[GetProviderServiceError](src/AmazonEntityResolution/Errors/GetProviderServiceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetProviderServiceOutput, GetProviderServiceError&gt;&gt; GetProviderServiceAsResult(GetProviderServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProviderServicesOutput&gt; ListProviderServices(ListProviderServicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the ProviderServices that are available in this Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListProviderServices(new ListProviderServicesRequest());
    // TODO: Handle 'response' of type ListProviderServicesOutput
}
catch (ApiException<ListProviderServicesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListProviderServicesAsResult(new ListProviderServicesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListProviderServicesOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProviderServicesRequest](src/AmazonEntityResolution/Requests/Operations/ListProviderServicesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProviderServicesOutput](src/AmazonEntityResolution/Models/ListProviderServicesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[ListProviderServicesError](src/AmazonEntityResolution/Errors/ListProviderServicesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListProviderServicesOutput, ListProviderServicesError&gt;&gt; ListProviderServicesAsResult(ListProviderServicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Policies

> Source: [Policies](src/AmazonEntityResolution/Api/Policies.cs)

<details>
<summary><code>Task&lt;AddPolicyStatementOutput&gt; AddPolicyStatement(AddPolicyStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a policy statement object. To retrieve a list of existing policy statements, use the GetPolicy API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.AddPolicyStatement(new AddPolicyStatementRequest
    {
        Arn = "some example string",
        StatementId = "some example string",
    });
    // TODO: Handle 'response' of type AddPolicyStatementOutput
}
catch (ApiException<AddPolicyStatementError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.AddPolicyStatementAsResult(new AddPolicyStatementRequest
{
    Arn = "some example string",
    StatementId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddPolicyStatementOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddPolicyStatementRequest](src/AmazonEntityResolution/Requests/Policies/AddPolicyStatementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddPolicyStatementOutput](src/AmazonEntityResolution/Models/AddPolicyStatementOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[AddPolicyStatementError](src/AmazonEntityResolution/Errors/AddPolicyStatementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddPolicyStatementOutput, AddPolicyStatementError&gt;&gt; AddPolicyStatementAsResult(AddPolicyStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePolicyStatementOutput&gt; DeletePolicyStatement(DeletePolicyStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the policy statement.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.DeletePolicyStatement(new DeletePolicyStatementRequest
    {
        Arn = "some example string",
        StatementId = "some example string",
    });
    // TODO: Handle 'response' of type DeletePolicyStatementOutput
}
catch (ApiException<DeletePolicyStatementError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.DeletePolicyStatementAsResult(new DeletePolicyStatementRequest
{
    Arn = "some example string",
    StatementId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeletePolicyStatementOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePolicyStatementRequest](src/AmazonEntityResolution/Requests/Policies/DeletePolicyStatementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePolicyStatementOutput](src/AmazonEntityResolution/Models/DeletePolicyStatementOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[DeletePolicyStatementError](src/AmazonEntityResolution/Errors/DeletePolicyStatementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeletePolicyStatementOutput, DeletePolicyStatementError&gt;&gt; DeletePolicyStatementAsResult(DeletePolicyStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyOutput&gt; GetPolicy(GetPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the resource-based policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.GetPolicy(new GetPolicyRequest { Arn = "some example string" });
    // TODO: Handle 'response' of type GetPolicyOutput
}
catch (ApiException<GetPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.GetPolicyAsResult(new GetPolicyRequest { Arn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetPolicyOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyRequest](src/AmazonEntityResolution/Requests/Policies/GetPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyOutput](src/AmazonEntityResolution/Models/GetPolicyOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[GetPolicyError](src/AmazonEntityResolution/Errors/GetPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetPolicyOutput, GetPolicyError&gt;&gt; GetPolicyAsResult(GetPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutPolicyOutput&gt; PutPolicy(PutPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the resource-based policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.PutPolicy(new PutPolicyRequest { Arn = "some example string" });
    // TODO: Handle 'response' of type PutPolicyOutput
}
catch (ApiException<PutPolicyError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.PutPolicyAsResult(new PutPolicyRequest { Arn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PutPolicyOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutPolicyRequest](src/AmazonEntityResolution/Requests/Policies/PutPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutPolicyOutput](src/AmazonEntityResolution/Models/PutPolicyOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[PutPolicyError](src/AmazonEntityResolution/Errors/PutPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PutPolicyOutput, PutPolicyError&gt;&gt; PutPolicyAsResult(PutPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Schemas

> Source: [Schemas](src/AmazonEntityResolution/Api/Schemas.cs)

<details>
<summary><code>Task&lt;CreateSchemaMappingOutput&gt; CreateSchemaMapping(CreateSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a schema mapping, which defines the schema of the input customer records table. The SchemaMapping also provides Entity Resolution with some metadata about the table, such as the attribute types of the columns and which columns to match on.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schemas.CreateSchemaMapping(new CreateSchemaMappingRequest());
    // TODO: Handle 'response' of type CreateSchemaMappingOutput
}
catch (ApiException<CreateSchemaMappingError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schemas.CreateSchemaMappingAsResult(new CreateSchemaMappingRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateSchemaMappingOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSchemaMappingRequest](src/AmazonEntityResolution/Requests/Schemas/CreateSchemaMappingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSchemaMappingOutput](src/AmazonEntityResolution/Models/CreateSchemaMappingOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[CreateSchemaMappingError](src/AmazonEntityResolution/Errors/CreateSchemaMappingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateSchemaMappingOutput, CreateSchemaMappingError&gt;&gt; CreateSchemaMappingAsResult(CreateSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteSchemaMappingOutput&gt; DeleteSchemaMapping(DeleteSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the SchemaMapping with a given name. This operation returns a ResourceNotFoundException if a schema with the given name does not exist. This operation will fail if there is a MatchingWorkflow object that references the SchemaMapping in the workflow's InputSourceConfig.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schemas.DeleteSchemaMapping(new DeleteSchemaMappingRequest
    {
        SchemaName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteSchemaMappingOutput
}
catch (ApiException<DeleteSchemaMappingError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schemas.DeleteSchemaMappingAsResult(new DeleteSchemaMappingRequest
{
    SchemaName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteSchemaMappingOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSchemaMappingRequest](src/AmazonEntityResolution/Requests/Schemas/DeleteSchemaMappingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteSchemaMappingOutput](src/AmazonEntityResolution/Models/DeleteSchemaMappingOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[DeleteSchemaMappingError](src/AmazonEntityResolution/Errors/DeleteSchemaMappingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteSchemaMappingOutput, DeleteSchemaMappingError&gt;&gt; DeleteSchemaMappingAsResult(DeleteSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSchemaMappingOutput&gt; GetSchemaMapping(GetSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the SchemaMapping of a given name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schemas.GetSchemaMapping(new GetSchemaMappingRequest
    {
        SchemaName = "some example string",
    });
    // TODO: Handle 'response' of type GetSchemaMappingOutput
}
catch (ApiException<GetSchemaMappingError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schemas.GetSchemaMappingAsResult(new GetSchemaMappingRequest
{
    SchemaName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSchemaMappingOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSchemaMappingRequest](src/AmazonEntityResolution/Requests/Schemas/GetSchemaMappingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSchemaMappingOutput](src/AmazonEntityResolution/Models/GetSchemaMappingOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[GetSchemaMappingError](src/AmazonEntityResolution/Errors/GetSchemaMappingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSchemaMappingOutput, GetSchemaMappingError&gt;&gt; GetSchemaMappingAsResult(GetSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSchemaMappingsOutput&gt; ListSchemaMappings(ListSchemaMappingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the SchemaMappings that have been created for an Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schemas.ListSchemaMappings(new ListSchemaMappingsRequest());
    // TODO: Handle 'response' of type ListSchemaMappingsOutput
}
catch (ApiException<ListSchemaMappingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schemas.ListSchemaMappingsAsResult(new ListSchemaMappingsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSchemaMappingsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSchemaMappingsRequest](src/AmazonEntityResolution/Requests/Schemas/ListSchemaMappingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSchemaMappingsOutput](src/AmazonEntityResolution/Models/ListSchemaMappingsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[ListSchemaMappingsError](src/AmazonEntityResolution/Errors/ListSchemaMappingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSchemaMappingsOutput, ListSchemaMappingsError&gt;&gt; ListSchemaMappingsAsResult(ListSchemaMappingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSchemaMappingOutput&gt; UpdateSchemaMapping(UpdateSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a schema mapping. A schema is immutable if it is being used by a workflow. Therefore, you can't update a schema mapping if it's associated with a workflow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schemas.UpdateSchemaMapping(new UpdateSchemaMappingRequest
    {
        SchemaName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateSchemaMappingOutput
}
catch (ApiException<UpdateSchemaMappingError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schemas.UpdateSchemaMappingAsResult(new UpdateSchemaMappingRequest
{
    SchemaName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateSchemaMappingOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSchemaMappingRequest](src/AmazonEntityResolution/Requests/Schemas/UpdateSchemaMappingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSchemaMappingOutput](src/AmazonEntityResolution/Models/UpdateSchemaMappingOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[UpdateSchemaMappingError](src/AmazonEntityResolution/Errors/UpdateSchemaMappingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateSchemaMappingOutput, UpdateSchemaMappingError&gt;&gt; UpdateSchemaMappingAsResult(UpdateSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonEntityResolution/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceOutput&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the tags associated with an Entity Resolution resource. In Entity Resolution, SchemaMapping, and MatchingWorkflow can be tagged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceOutput
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonEntityResolution/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceOutput](src/AmazonEntityResolution/Models/ListTagsForResourceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonEntityResolution/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceOutput, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns one or more tags (key-value pairs) to the specified Entity Resolution resource. Tags can help you organize and categorize your resources. You can also use them to scope user permissions by granting a user permission to access or change only resources with certain tag values. In Entity Resolution, SchemaMapping and MatchingWorkflow can be tagged. Tags don't have any semantic meaning to Amazon Web Services and are interpreted strictly as strings of characters. You can use the TagResource action with a resource that already has tags. If you specify a new tag key, this tag is appended to the list of tags associated with the resource. If you specify a tag key that is already associated with the resource, the new tag value that you specify replaces the previous value for that tag.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonEntityResolution/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonEntityResolution/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from the specified Entity Resolution resource. In Entity Resolution, SchemaMapping, and MatchingWorkflow can be tagged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonEntityResolution/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEntityResolution/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonEntityResolution/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

