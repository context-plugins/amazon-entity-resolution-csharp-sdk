<!-- Generated file — do not edit; regenerated with the SDK. -->

# Matchingworkflows — operations

Accessor: `client.Matchingworkflows` · Source: `src/AmazonEntityResolution/Api/Matchingworkflows.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMatchingWorkflow

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMatchingWorkflow(CreateMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateMatchingWorkflowOutput`
- **Result**: `Task<ApiResult<CreateMatchingWorkflowOutput, CreateMatchingWorkflowError>> CreateMatchingWorkflowAsResult(CreateMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMatchingWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetExceedsLimitException([NotNullWhen(true)] out ExceedsLimitException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMatchingWorkflowRequest` | `src/AmazonEntityResolution/Requests/Matchingworkflows/CreateMatchingWorkflowRequest.cs` |
| `MatchingworkflowsRequest` | `src/AmazonEntityResolution/Models/MatchingworkflowsRequest.cs` |
| `CreateMatchingWorkflowOutput` | `src/AmazonEntityResolution/Models/CreateMatchingWorkflowOutput.cs` |
| `CreateMatchingWorkflowError` | `src/AmazonEntityResolution/Errors/CreateMatchingWorkflowError.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `ExceedsLimitException` | `src/AmazonEntityResolution/Models/ExceedsLimitException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### DeleteMatchingWorkflow

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMatchingWorkflow(DeleteMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Returns**: `DeleteMatchingWorkflowOutput`
- **Result**: `Task<ApiResult<DeleteMatchingWorkflowOutput, DeleteMatchingWorkflowError>> DeleteMatchingWorkflowAsResult(DeleteMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMatchingWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMatchingWorkflowRequest` | `src/AmazonEntityResolution/Requests/Matchingworkflows/DeleteMatchingWorkflowRequest.cs` |
| `DeleteMatchingWorkflowOutput` | `src/AmazonEntityResolution/Models/DeleteMatchingWorkflowOutput.cs` |
| `DeleteMatchingWorkflowError` | `src/AmazonEntityResolution/Errors/DeleteMatchingWorkflowError.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### GetMatchId

- **Auth**: `options.Sigv4`
- **Signature**: `GetMatchId(GetMatchIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Returns**: `GetMatchIdOutput`
- **Result**: `Task<ApiResult<GetMatchIdOutput, GetMatchIdError>> GetMatchIdAsResult(GetMatchIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMatchIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMatchIdRequest` | `src/AmazonEntityResolution/Requests/Matchingworkflows/GetMatchIdRequest.cs` |
| `MatchingworkflowsMatchesRequest` | `src/AmazonEntityResolution/Models/MatchingworkflowsMatchesRequest.cs` |
| `GetMatchIdOutput` | `src/AmazonEntityResolution/Models/GetMatchIdOutput.cs` |
| `GetMatchIdError` | `src/AmazonEntityResolution/Errors/GetMatchIdError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### GetMatchingJob2

- **Auth**: `options.Sigv4`
- **Signature**: `GetMatchingJob2(GetMatchingJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`, `JobId`
- **Returns**: `GetMatchingJobOutput`
- **Result**: `Task<ApiResult<GetMatchingJobOutput, GetMatchingJob2Error>> GetMatchingJob2AsResult(GetMatchingJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMatchingJob2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMatchingJob2Request` | `src/AmazonEntityResolution/Requests/Matchingworkflows/GetMatchingJob2Request.cs` |
| `GetMatchingJobOutput` | `src/AmazonEntityResolution/Models/GetMatchingJobOutput.cs` |
| `GetMatchingJob2Error` | `src/AmazonEntityResolution/Errors/GetMatchingJob2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### GetMatchingWorkflow

- **Auth**: `options.Sigv4`
- **Signature**: `GetMatchingWorkflow(GetMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Returns**: `GetMatchingWorkflowOutput`
- **Result**: `Task<ApiResult<GetMatchingWorkflowOutput, GetMatchingWorkflowError>> GetMatchingWorkflowAsResult(GetMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMatchingWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMatchingWorkflowRequest` | `src/AmazonEntityResolution/Requests/Matchingworkflows/GetMatchingWorkflowRequest.cs` |
| `GetMatchingWorkflowOutput` | `src/AmazonEntityResolution/Models/GetMatchingWorkflowOutput.cs` |
| `GetMatchingWorkflowError` | `src/AmazonEntityResolution/Errors/GetMatchingWorkflowError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### ListMatchingJobs2

- **Auth**: `options.Sigv4`
- **Signature**: `ListMatchingJobs2(ListMatchingJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListMatchingJobsOutput`
- **Result**: `Task<ApiResult<ListMatchingJobsOutput, ListMatchingJobs2Error>> ListMatchingJobs2AsResult(ListMatchingJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMatchingJobs2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMatchingJobs2Request` | `src/AmazonEntityResolution/Requests/Matchingworkflows/ListMatchingJobs2Request.cs` |
| `ListMatchingJobsOutput` | `src/AmazonEntityResolution/Models/ListMatchingJobsOutput.cs` |
| `ListMatchingJobs2Error` | `src/AmazonEntityResolution/Errors/ListMatchingJobs2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### ListMatchingWorkflows

- **Auth**: `options.Sigv4`
- **Signature**: `ListMatchingWorkflows(ListMatchingWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListMatchingWorkflowsOutput`
- **Result**: `Task<ApiResult<ListMatchingWorkflowsOutput, ListMatchingWorkflowsError>> ListMatchingWorkflowsAsResult(ListMatchingWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMatchingWorkflowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMatchingWorkflowsRequest` | `src/AmazonEntityResolution/Requests/Matchingworkflows/ListMatchingWorkflowsRequest.cs` |
| `ListMatchingWorkflowsOutput` | `src/AmazonEntityResolution/Models/ListMatchingWorkflowsOutput.cs` |
| `ListMatchingWorkflowsError` | `src/AmazonEntityResolution/Errors/ListMatchingWorkflowsError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### StartMatchingJob2

- **Auth**: `options.Sigv4`
- **Signature**: `StartMatchingJob2(StartMatchingJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Returns**: `StartMatchingJobOutput`
- **Result**: `Task<ApiResult<StartMatchingJobOutput, StartMatchingJob2Error>> StartMatchingJob2AsResult(StartMatchingJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMatchingJob2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetExceedsLimitException([NotNullWhen(true)] out ExceedsLimitException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMatchingJob2Request` | `src/AmazonEntityResolution/Requests/Matchingworkflows/StartMatchingJob2Request.cs` |
| `StartMatchingJobOutput` | `src/AmazonEntityResolution/Models/StartMatchingJobOutput.cs` |
| `StartMatchingJob2Error` | `src/AmazonEntityResolution/Errors/StartMatchingJob2Error.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `ExceedsLimitException` | `src/AmazonEntityResolution/Models/ExceedsLimitException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### UpdateMatchingWorkflow

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMatchingWorkflow(UpdateMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Returns**: `UpdateMatchingWorkflowOutput`
- **Result**: `Task<ApiResult<UpdateMatchingWorkflowOutput, UpdateMatchingWorkflowError>> UpdateMatchingWorkflowAsResult(UpdateMatchingWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMatchingWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMatchingWorkflowRequest` | `src/AmazonEntityResolution/Requests/Matchingworkflows/UpdateMatchingWorkflowRequest.cs` |
| `MatchingworkflowsRequestUpdateMatchingWorkflow` | `src/AmazonEntityResolution/Models/MatchingworkflowsRequestUpdateMatchingWorkflow.cs` |
| `UpdateMatchingWorkflowOutput` | `src/AmazonEntityResolution/Models/UpdateMatchingWorkflowOutput.cs` |
| `UpdateMatchingWorkflowError` | `src/AmazonEntityResolution/Errors/UpdateMatchingWorkflowError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

