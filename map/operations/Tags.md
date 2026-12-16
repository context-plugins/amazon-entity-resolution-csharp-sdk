<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonEntityResolution/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceOutput`
- **Result**: `Task<ApiResult<ListTagsForResourceOutput, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonEntityResolution/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceOutput` | `src/AmazonEntityResolution/Models/ListTagsForResourceOutput.cs` |
| `ListTagsForResourceError` | `src/AmazonEntityResolution/Errors/ListTagsForResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonEntityResolution/Requests/Tags/TagResourceRequest.cs` |
| `ListTagsForResourceOutput` | `src/AmazonEntityResolution/Models/ListTagsForResourceOutput.cs` |
| `TagResourceError` | `src/AmazonEntityResolution/Errors/TagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonEntityResolution/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonEntityResolution/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonEntityResolution/Errors/UntagResourceError.cs` |
| `ResourceNotFoundException` | `src/AmazonEntityResolution/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonEntityResolution/Models/InternalServerException.cs` |

