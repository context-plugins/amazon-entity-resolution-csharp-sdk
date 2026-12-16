<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonEntityResolution/Api/Operations.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchDeleteUniqueId

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteUniqueId(BatchDeleteUniqueIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`, `UniqueIds`
- **Returns**: `BatchDeleteUniqueIdOutput`
- **Result**: `Task<ApiResult<BatchDeleteUniqueIdOutput, BatchDeleteUniqueIdError>> BatchDeleteUniqueIdAsResult(BatchDeleteUniqueIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDeleteUniqueIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteUniqueIdRequest` | `src/AmazonEntityResolution/Requests/Operations/BatchDeleteUniqueIdRequest.cs` |
| `BatchDeleteUniqueIdOutput` | `src/AmazonEntityResolution/Models/BatchDeleteUniqueIdOutput.cs` |
| `BatchDeleteUniqueIdError` | `src/AmazonEntityResolution/Errors/BatchDeleteUniqueIdError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### GenerateMatchId

- **Auth**: `options.Sigv4`
- **Signature**: `GenerateMatchId(GenerateMatchIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowName`
- **Returns**: `GenerateMatchIdOutput`
- **Result**: `Task<ApiResult<GenerateMatchIdOutput, GenerateMatchIdError>> GenerateMatchIdAsResult(GenerateMatchIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GenerateMatchIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GenerateMatchIdRequest` | `src/AmazonEntityResolution/Requests/Operations/GenerateMatchIdRequest.cs` |
| `MatchingworkflowsGenerateMatchesRequest` | `src/AmazonEntityResolution/Models/MatchingworkflowsGenerateMatchesRequest.cs` |
| `GenerateMatchIdOutput` | `src/AmazonEntityResolution/Models/GenerateMatchIdOutput.cs` |
| `GenerateMatchIdError` | `src/AmazonEntityResolution/Errors/GenerateMatchIdError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### GetProviderService

- **Auth**: `options.Sigv4`
- **Signature**: `GetProviderService(GetProviderServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProviderName`, `ProviderServiceName`
- **Returns**: `GetProviderServiceOutput`
- **Result**: `Task<ApiResult<GetProviderServiceOutput, GetProviderServiceError>> GetProviderServiceAsResult(GetProviderServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetProviderServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProviderServiceRequest` | `src/AmazonEntityResolution/Requests/Operations/GetProviderServiceRequest.cs` |
| `GetProviderServiceOutput` | `src/AmazonEntityResolution/Models/GetProviderServiceOutput.cs` |
| `GetProviderServiceError` | `src/AmazonEntityResolution/Errors/GetProviderServiceError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### ListProviderServices

- **Auth**: `options.Sigv4`
- **Signature**: `ListProviderServices(ListProviderServicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `providerName` ← `ProviderName`
- **Returns**: `ListProviderServicesOutput`
- **Result**: `Task<ApiResult<ListProviderServicesOutput, ListProviderServicesError>> ListProviderServicesAsResult(ListProviderServicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProviderServicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProviderServicesRequest` | `src/AmazonEntityResolution/Requests/Operations/ListProviderServicesRequest.cs` |
| `ListProviderServicesOutput` | `src/AmazonEntityResolution/Models/ListProviderServicesOutput.cs` |
| `ListProviderServicesError` | `src/AmazonEntityResolution/Errors/ListProviderServicesError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonEntityResolution/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonEntityResolution/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

