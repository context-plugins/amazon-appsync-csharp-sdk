<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApiKeys — operations

Accessor: `client.ApiKeys` · Source: `src/AmazonAppsync/Api/ApiKeys.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApiKey

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApiKey(CreateApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `CreateApiKeyResponse`
- **Error**: `ApiException<CreateApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiKeyLimitExceededException([NotNullWhen(true)] out ApiKeyLimitExceededException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApiKeyRequest` | `src/AmazonAppsync/Requests/ApiKeys/CreateApiKeyRequest.cs` |
| `V1ApisApikeysRequest` | `src/AmazonAppsync/Models/V1ApisApikeysRequest.cs` |
| `CreateApiKeyResponse` | `src/AmazonAppsync/Models/CreateApiKeyResponse.cs` |
| `CreateApiKeyError` | `src/AmazonAppsync/Errors/CreateApiKeyError.cs` |
| `ApiKeyLimitExceededException` | `src/AmazonAppsync/Models/ApiKeyLimitExceededException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAppsync/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### DeleteApiKey

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApiKey(DeleteApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApiKeyRequest` | `src/AmazonAppsync/Requests/ApiKeys/DeleteApiKeyRequest.cs` |
| `DeleteApiKeyError` | `src/AmazonAppsync/Errors/DeleteApiKeyError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### ListApiKeys

- **Auth**: `options.Sigv4`
- **Signature**: `ListApiKeys(ListApiKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListApiKeysResponse`
- **Error**: `ApiException<ListApiKeysError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApiKeysRequest` | `src/AmazonAppsync/Requests/ApiKeys/ListApiKeysRequest.cs` |
| `ListApiKeysResponse` | `src/AmazonAppsync/Models/ListApiKeysResponse.cs` |
| `ListApiKeysError` | `src/AmazonAppsync/Errors/ListApiKeysError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### UpdateApiKey

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApiKey(UpdateApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `Id`
- **Returns**: `UpdateApiKeyResponse`
- **Error**: `ApiException<UpdateApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiKeyValidityOutOfBoundsException([NotNullWhen(true)] out ApiKeyValidityOutOfBoundsException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApiKeyRequest` | `src/AmazonAppsync/Requests/ApiKeys/UpdateApiKeyRequest.cs` |
| `V1ApisApikeysRequestUpdateApiKey` | `src/AmazonAppsync/Models/V1ApisApikeysRequestUpdateApiKey.cs` |
| `UpdateApiKeyResponse` | `src/AmazonAppsync/Models/UpdateApiKeyResponse.cs` |
| `UpdateApiKeyError` | `src/AmazonAppsync/Errors/UpdateApiKeyError.cs` |
| `ApiKeyValidityOutOfBoundsException` | `src/AmazonAppsync/Models/ApiKeyValidityOutOfBoundsException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAppsync/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

