<!-- Generated file — do not edit; regenerated with the SDK. -->

# Jobs — operations

Accessor: `client.Jobs` · Source: `src/AmazonEntityResolution/Api/Jobs.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetIdMappingJob

- **Auth**: `options.Sigv4`
- **Signature**: `GetIdMappingJob(GetIdMappingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`, `JobId`
- **Returns**: `GetIdMappingJobOutput`
- **Result**: `Task<ApiResult<GetIdMappingJobOutput, GetIdMappingJobError>> GetIdMappingJobAsResult(GetIdMappingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIdMappingJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdMappingJobRequest` | `src/AmazonEntityResolution/Requests/Jobs/GetIdMappingJobRequest.cs` |
| `GetIdMappingJobOutput` | `src/AmazonEntityResolution/Models/GetIdMappingJobOutput.cs` |
| `GetIdMappingJobError` | `src/AmazonEntityResolution/Errors/GetIdMappingJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### GetMatchingJob

- **Auth**: `options.Sigv4`
- **Signature**: `GetMatchingJob(GetMatchingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`, `JobId`
- **Returns**: `GetMatchingJobOutput`
- **Result**: `Task<ApiResult<GetMatchingJobOutput, GetMatchingJobError>> GetMatchingJobAsResult(GetMatchingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMatchingJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMatchingJobRequest` | `src/AmazonEntityResolution/Requests/Jobs/GetMatchingJobRequest.cs` |
| `GetMatchingJobOutput` | `src/AmazonEntityResolution/Models/GetMatchingJobOutput.cs` |
| `GetMatchingJobError` | `src/AmazonEntityResolution/Errors/GetMatchingJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### ListIdMappingJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListIdMappingJobs(ListIdMappingJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListIdMappingJobsOutput`
- **Result**: `Task<ApiResult<ListIdMappingJobsOutput, ListIdMappingJobsError>> ListIdMappingJobsAsResult(ListIdMappingJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIdMappingJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIdMappingJobsRequest` | `src/AmazonEntityResolution/Requests/Jobs/ListIdMappingJobsRequest.cs` |
| `ListIdMappingJobsOutput` | `src/AmazonEntityResolution/Models/ListIdMappingJobsOutput.cs` |
| `ListIdMappingJobsError` | `src/AmazonEntityResolution/Errors/ListIdMappingJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### ListMatchingJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListMatchingJobs(ListMatchingJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListMatchingJobsOutput`
- **Result**: `Task<ApiResult<ListMatchingJobsOutput, ListMatchingJobsError>> ListMatchingJobsAsResult(ListMatchingJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMatchingJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMatchingJobsRequest` | `src/AmazonEntityResolution/Requests/Jobs/ListMatchingJobsRequest.cs` |
| `ListMatchingJobsOutput` | `src/AmazonEntityResolution/Models/ListMatchingJobsOutput.cs` |
| `ListMatchingJobsError` | `src/AmazonEntityResolution/Errors/ListMatchingJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### StartIdMappingJob

- **Auth**: `options.Sigv4`
- **Signature**: `StartIdMappingJob(StartIdMappingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Returns**: `StartIdMappingJobOutput`
- **Result**: `Task<ApiResult<StartIdMappingJobOutput, StartIdMappingJobError>> StartIdMappingJobAsResult(StartIdMappingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartIdMappingJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetExceedsLimitException([NotNullWhen(true)] out ExceedsLimitException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartIdMappingJobRequest` | `src/AmazonEntityResolution/Requests/Jobs/StartIdMappingJobRequest.cs` |
| `IdmappingworkflowsJobsRequest` | `src/AmazonEntityResolution/Models/IdmappingworkflowsJobsRequest.cs` |
| `StartIdMappingJobOutput` | `src/AmazonEntityResolution/Models/StartIdMappingJobOutput.cs` |
| `StartIdMappingJobError` | `src/AmazonEntityResolution/Errors/StartIdMappingJobError.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `ExceedsLimitException` | `src/AmazonEntityResolution/Models/ExceedsLimitException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### StartMatchingJob

- **Auth**: `options.Sigv4`
- **Signature**: `StartMatchingJob(StartMatchingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Returns**: `StartMatchingJobOutput`
- **Result**: `Task<ApiResult<StartMatchingJobOutput, StartMatchingJobError>> StartMatchingJobAsResult(StartMatchingJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMatchingJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetExceedsLimitException([NotNullWhen(true)] out ExceedsLimitException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMatchingJobRequest` | `src/AmazonEntityResolution/Requests/Jobs/StartMatchingJobRequest.cs` |
| `StartMatchingJobOutput` | `src/AmazonEntityResolution/Models/StartMatchingJobOutput.cs` |
| `StartMatchingJobError` | `src/AmazonEntityResolution/Errors/StartMatchingJobError.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `ExceedsLimitException` | `src/AmazonEntityResolution/Models/ExceedsLimitException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

