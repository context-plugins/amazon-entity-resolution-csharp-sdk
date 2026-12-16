<!-- Generated file — do not edit; regenerated with the SDK. -->

# Schemas — operations

Accessor: `client.Schemas` · Source: `src/AmazonEntityResolution/Api/Schemas.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSchemaMapping

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSchemaMapping(CreateSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateSchemaMappingOutput`
- **Result**: `Task<ApiResult<CreateSchemaMappingOutput, CreateSchemaMappingError>> CreateSchemaMappingAsResult(CreateSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSchemaMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetExceedsLimitException([NotNullWhen(true)] out ExceedsLimitException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSchemaMappingRequest` | `src/AmazonEntityResolution/Requests/Schemas/CreateSchemaMappingRequest.cs` |
| `SchemasRequest` | `src/AmazonEntityResolution/Models/SchemasRequest.cs` |
| `CreateSchemaMappingOutput` | `src/AmazonEntityResolution/Models/CreateSchemaMappingOutput.cs` |
| `CreateSchemaMappingError` | `src/AmazonEntityResolution/Errors/CreateSchemaMappingError.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `ExceedsLimitException` | `src/AmazonEntityResolution/Models/ExceedsLimitException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### DeleteSchemaMapping

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSchemaMapping(DeleteSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SchemaName`
- **Returns**: `DeleteSchemaMappingOutput`
- **Result**: `Task<ApiResult<DeleteSchemaMappingOutput, DeleteSchemaMappingError>> DeleteSchemaMappingAsResult(DeleteSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSchemaMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSchemaMappingRequest` | `src/AmazonEntityResolution/Requests/Schemas/DeleteSchemaMappingRequest.cs` |
| `DeleteSchemaMappingOutput` | `src/AmazonEntityResolution/Models/DeleteSchemaMappingOutput.cs` |
| `DeleteSchemaMappingError` | `src/AmazonEntityResolution/Errors/DeleteSchemaMappingError.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### GetSchemaMapping

- **Auth**: `options.Sigv4`
- **Signature**: `GetSchemaMapping(GetSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SchemaName`
- **Returns**: `GetSchemaMappingOutput`
- **Result**: `Task<ApiResult<GetSchemaMappingOutput, GetSchemaMappingError>> GetSchemaMappingAsResult(GetSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSchemaMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSchemaMappingRequest` | `src/AmazonEntityResolution/Requests/Schemas/GetSchemaMappingRequest.cs` |
| `GetSchemaMappingOutput` | `src/AmazonEntityResolution/Models/GetSchemaMappingOutput.cs` |
| `GetSchemaMappingError` | `src/AmazonEntityResolution/Errors/GetSchemaMappingError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### ListSchemaMappings

- **Auth**: `options.Sigv4`
- **Signature**: `ListSchemaMappings(ListSchemaMappingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListSchemaMappingsOutput`
- **Result**: `Task<ApiResult<ListSchemaMappingsOutput, ListSchemaMappingsError>> ListSchemaMappingsAsResult(ListSchemaMappingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSchemaMappingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSchemaMappingsRequest` | `src/AmazonEntityResolution/Requests/Schemas/ListSchemaMappingsRequest.cs` |
| `ListSchemaMappingsOutput` | `src/AmazonEntityResolution/Models/ListSchemaMappingsOutput.cs` |
| `ListSchemaMappingsError` | `src/AmazonEntityResolution/Errors/ListSchemaMappingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### UpdateSchemaMapping

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSchemaMapping(UpdateSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SchemaName`
- **Returns**: `UpdateSchemaMappingOutput`
- **Result**: `Task<ApiResult<UpdateSchemaMappingOutput, UpdateSchemaMappingError>> UpdateSchemaMappingAsResult(UpdateSchemaMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSchemaMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSchemaMappingRequest` | `src/AmazonEntityResolution/Requests/Schemas/UpdateSchemaMappingRequest.cs` |
| `SchemasRequestUpdateSchemaMapping` | `src/AmazonEntityResolution/Models/SchemasRequestUpdateSchemaMapping.cs` |
| `UpdateSchemaMappingOutput` | `src/AmazonEntityResolution/Models/UpdateSchemaMappingOutput.cs` |
| `UpdateSchemaMappingError` | `src/AmazonEntityResolution/Errors/UpdateSchemaMappingError.cs` |
| `ConflictException` | `src/AmazonEntityResolution/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

