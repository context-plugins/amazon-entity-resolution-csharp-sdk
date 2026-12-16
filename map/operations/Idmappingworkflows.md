<!-- Generated file — do not edit; regenerated with the SDK. -->

# Idmappingworkflows — operations

Accessor: `client.Idmappingworkflows` · Source: `src/AmazonEntityResolution/Api/Idmappingworkflows.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIdMappingWorkflow

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIdMappingWorkflow(CreateIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateIdMappingWorkflowOutput`
- **Result**: `Task<ApiResult<CreateIdMappingWorkflowOutput, CreateIdMappingWorkflowError>> CreateIdMappingWorkflowAsResult(CreateIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateIdMappingWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetExceedsLimitException([NotNullWhen(true)] out ExceedsLimitException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIdMappingWorkflowRequest` | `src/AmazonEntityResolution/Requests/Idmappingworkflows/CreateIdMappingWorkflowRequest.cs` |
| `IdmappingworkflowsRequest` | `src/AmazonEntityResolution/Models/IdmappingworkflowsRequest.cs` |
| `CreateIdMappingWorkflowOutput` | `src/AmazonEntityResolution/Models/CreateIdMappingWorkflowOutput.cs` |
| `CreateIdMappingWorkflowError` | `src/AmazonEntityResolution/Errors/CreateIdMappingWorkflowError.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `ExceedsLimitException` | `src/AmazonEntityResolution/Models/ExceedsLimitException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### DeleteIdMappingWorkflow

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIdMappingWorkflow(DeleteIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Returns**: `DeleteIdMappingWorkflowOutput`
- **Result**: `Task<ApiResult<DeleteIdMappingWorkflowOutput, DeleteIdMappingWorkflowError>> DeleteIdMappingWorkflowAsResult(DeleteIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteIdMappingWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIdMappingWorkflowRequest` | `src/AmazonEntityResolution/Requests/Idmappingworkflows/DeleteIdMappingWorkflowRequest.cs` |
| `DeleteIdMappingWorkflowOutput` | `src/AmazonEntityResolution/Models/DeleteIdMappingWorkflowOutput.cs` |
| `DeleteIdMappingWorkflowError` | `src/AmazonEntityResolution/Errors/DeleteIdMappingWorkflowError.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### GetIdMappingWorkflow

- **Auth**: `options.Sigv4`
- **Signature**: `GetIdMappingWorkflow(GetIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Returns**: `GetIdMappingWorkflowOutput`
- **Result**: `Task<ApiResult<GetIdMappingWorkflowOutput, GetIdMappingWorkflowError>> GetIdMappingWorkflowAsResult(GetIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIdMappingWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdMappingWorkflowRequest` | `src/AmazonEntityResolution/Requests/Idmappingworkflows/GetIdMappingWorkflowRequest.cs` |
| `GetIdMappingWorkflowOutput` | `src/AmazonEntityResolution/Models/GetIdMappingWorkflowOutput.cs` |
| `GetIdMappingWorkflowError` | `src/AmazonEntityResolution/Errors/GetIdMappingWorkflowError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### ListIdMappingWorkflows

- **Auth**: `options.Sigv4`
- **Signature**: `ListIdMappingWorkflows(ListIdMappingWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListIdMappingWorkflowsOutput`
- **Result**: `Task<ApiResult<ListIdMappingWorkflowsOutput, ListIdMappingWorkflowsError>> ListIdMappingWorkflowsAsResult(ListIdMappingWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIdMappingWorkflowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIdMappingWorkflowsRequest` | `src/AmazonEntityResolution/Requests/Idmappingworkflows/ListIdMappingWorkflowsRequest.cs` |
| `ListIdMappingWorkflowsOutput` | `src/AmazonEntityResolution/Models/ListIdMappingWorkflowsOutput.cs` |
| `ListIdMappingWorkflowsError` | `src/AmazonEntityResolution/Errors/ListIdMappingWorkflowsError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### UpdateIdMappingWorkflow

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIdMappingWorkflow(UpdateIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Returns**: `UpdateIdMappingWorkflowOutput`
- **Result**: `Task<ApiResult<UpdateIdMappingWorkflowOutput, UpdateIdMappingWorkflowError>> UpdateIdMappingWorkflowAsResult(UpdateIdMappingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateIdMappingWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIdMappingWorkflowRequest` | `src/AmazonEntityResolution/Requests/Idmappingworkflows/UpdateIdMappingWorkflowRequest.cs` |
| `IdmappingworkflowsRequestUpdateIdMappingWorkflow` | `src/AmazonEntityResolution/Models/IdmappingworkflowsRequestUpdateIdMappingWorkflow.cs` |
| `UpdateIdMappingWorkflowOutput` | `src/AmazonEntityResolution/Models/UpdateIdMappingWorkflowOutput.cs` |
| `UpdateIdMappingWorkflowError` | `src/AmazonEntityResolution/Errors/UpdateIdMappingWorkflowError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

