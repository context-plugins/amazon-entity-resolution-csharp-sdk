<!-- Generated file — do not edit; regenerated with the SDK. -->

# Idnamespaces — operations

Accessor: `client.Idnamespaces` · Source: `src/AmazonEntityResolution/Api/Idnamespaces.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIdNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIdNamespace(CreateIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateIdNamespaceOutput`
- **Result**: `Task<ApiResult<CreateIdNamespaceOutput, CreateIdNamespaceError>> CreateIdNamespaceAsResult(CreateIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateIdNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetExceedsLimitException([NotNullWhen(true)] out ExceedsLimitException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIdNamespaceRequest` | `src/AmazonEntityResolution/Requests/Idnamespaces/CreateIdNamespaceRequest.cs` |
| `IdnamespacesRequest` | `src/AmazonEntityResolution/Models/IdnamespacesRequest.cs` |
| `CreateIdNamespaceOutput` | `src/AmazonEntityResolution/Models/CreateIdNamespaceOutput.cs` |
| `CreateIdNamespaceError` | `src/AmazonEntityResolution/Errors/CreateIdNamespaceError.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `ExceedsLimitException` | `src/AmazonEntityResolution/Models/ExceedsLimitException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### DeleteIdNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIdNamespace(DeleteIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdNamespaceName`
- **Returns**: `DeleteIdNamespaceOutput`
- **Result**: `Task<ApiResult<DeleteIdNamespaceOutput, DeleteIdNamespaceError>> DeleteIdNamespaceAsResult(DeleteIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteIdNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIdNamespaceRequest` | `src/AmazonEntityResolution/Requests/Idnamespaces/DeleteIdNamespaceRequest.cs` |
| `DeleteIdNamespaceOutput` | `src/AmazonEntityResolution/Models/DeleteIdNamespaceOutput.cs` |
| `DeleteIdNamespaceError` | `src/AmazonEntityResolution/Errors/DeleteIdNamespaceError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### GetIdNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `GetIdNamespace(GetIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdNamespaceName`
- **Returns**: `GetIdNamespaceOutput`
- **Result**: `Task<ApiResult<GetIdNamespaceOutput, GetIdNamespaceError>> GetIdNamespaceAsResult(GetIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIdNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdNamespaceRequest` | `src/AmazonEntityResolution/Requests/Idnamespaces/GetIdNamespaceRequest.cs` |
| `GetIdNamespaceOutput` | `src/AmazonEntityResolution/Models/GetIdNamespaceOutput.cs` |
| `GetIdNamespaceError` | `src/AmazonEntityResolution/Errors/GetIdNamespaceError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### ListIdNamespaces

- **Auth**: `options.Sigv4`
- **Signature**: `ListIdNamespaces(ListIdNamespacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListIdNamespacesOutput`
- **Result**: `Task<ApiResult<ListIdNamespacesOutput, ListIdNamespacesError>> ListIdNamespacesAsResult(ListIdNamespacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIdNamespacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIdNamespacesRequest` | `src/AmazonEntityResolution/Requests/Idnamespaces/ListIdNamespacesRequest.cs` |
| `ListIdNamespacesOutput` | `src/AmazonEntityResolution/Models/ListIdNamespacesOutput.cs` |
| `ListIdNamespacesError` | `src/AmazonEntityResolution/Errors/ListIdNamespacesError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### UpdateIdNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIdNamespace(UpdateIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdNamespaceName`
- **Returns**: `UpdateIdNamespaceOutput`
- **Result**: `Task<ApiResult<UpdateIdNamespaceOutput, UpdateIdNamespaceError>> UpdateIdNamespaceAsResult(UpdateIdNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateIdNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIdNamespaceRequest` | `src/AmazonEntityResolution/Requests/Idnamespaces/UpdateIdNamespaceRequest.cs` |
| `IdnamespacesRequestUpdateIdNamespace` | `src/AmazonEntityResolution/Models/IdnamespacesRequestUpdateIdNamespace.cs` |
| `UpdateIdNamespaceOutput` | `src/AmazonEntityResolution/Models/UpdateIdNamespaceOutput.cs` |
| `UpdateIdNamespaceError` | `src/AmazonEntityResolution/Errors/UpdateIdNamespaceError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

