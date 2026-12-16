<!-- Generated file — do not edit; regenerated with the SDK. -->

# Policies — operations

Accessor: `client.Policies` · Source: `src/AmazonEntityResolution/Api/Policies.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddPolicyStatement

- **Auth**: `options.Sigv4`
- **Signature**: `AddPolicyStatement(AddPolicyStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`, `StatementId`
- **Returns**: `AddPolicyStatementOutput`
- **Result**: `Task<ApiResult<AddPolicyStatementOutput, AddPolicyStatementError>> AddPolicyStatementAsResult(AddPolicyStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddPolicyStatementError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddPolicyStatementRequest` | `src/AmazonEntityResolution/Requests/Policies/AddPolicyStatementRequest.cs` |
| `PoliciesRequest` | `src/AmazonEntityResolution/Models/PoliciesRequest.cs` |
| `AddPolicyStatementOutput` | `src/AmazonEntityResolution/Models/AddPolicyStatementOutput.cs` |
| `AddPolicyStatementError` | `src/AmazonEntityResolution/Errors/AddPolicyStatementError.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### DeletePolicyStatement

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePolicyStatement(DeletePolicyStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`, `StatementId`
- **Returns**: `DeletePolicyStatementOutput`
- **Result**: `Task<ApiResult<DeletePolicyStatementOutput, DeletePolicyStatementError>> DeletePolicyStatementAsResult(DeletePolicyStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePolicyStatementError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePolicyStatementRequest` | `src/AmazonEntityResolution/Requests/Policies/DeletePolicyStatementRequest.cs` |
| `DeletePolicyStatementOutput` | `src/AmazonEntityResolution/Models/DeletePolicyStatementOutput.cs` |
| `DeletePolicyStatementError` | `src/AmazonEntityResolution/Errors/DeletePolicyStatementError.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### GetPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetPolicy(GetPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `GetPolicyOutput`
- **Result**: `Task<ApiResult<GetPolicyOutput, GetPolicyError>> GetPolicyAsResult(GetPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicyRequest` | `src/AmazonEntityResolution/Requests/Policies/GetPolicyRequest.cs` |
| `GetPolicyOutput` | `src/AmazonEntityResolution/Models/GetPolicyOutput.cs` |
| `GetPolicyError` | `src/AmazonEntityResolution/Errors/GetPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### PutPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutPolicy(PutPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `PutPolicyOutput`
- **Result**: `Task<ApiResult<PutPolicyOutput, PutPolicyError>> PutPolicyAsResult(PutPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutPolicyRequest` | `src/AmazonEntityResolution/Requests/Policies/PutPolicyRequest.cs` |
| `PoliciesRequestPutPolicy` | `src/AmazonEntityResolution/Models/PoliciesRequestPutPolicy.cs` |
| `PutPolicyOutput` | `src/AmazonEntityResolution/Models/PutPolicyOutput.cs` |
| `PutPolicyError` | `src/AmazonEntityResolution/Errors/PutPolicyError.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

