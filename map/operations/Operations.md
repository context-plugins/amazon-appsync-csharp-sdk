<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonAppsync/Api/Operations.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateMergedGraphqlApi

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateMergedGraphqlApi(AssociateMergedGraphqlApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SourceApiIdentifier`
- **Returns**: `AssociateMergedGraphqlApiResponse`
- **Error**: `ApiException<AssociateMergedGraphqlApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateMergedGraphqlApiRequest` | `src/AmazonAppsync/Requests/Operations/AssociateMergedGraphqlApiRequest.cs` |
| `V1SourceApisMergedApiAssociationsRequest` | `src/AmazonAppsync/Models/V1SourceApisMergedApiAssociationsRequest.cs` |
| `AssociateMergedGraphqlApiResponse` | `src/AmazonAppsync/Models/AssociateMergedGraphqlApiResponse.cs` |
| `AssociateMergedGraphqlApiError` | `src/AmazonAppsync/Errors/AssociateMergedGraphqlApiError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `LimitExceededException` | `src/AmazonAppsync/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### DisassociateMergedGraphqlApi

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateMergedGraphqlApi(DisassociateMergedGraphqlApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SourceApiIdentifier`, `AssociationId`
- **Returns**: `DisassociateMergedGraphqlApiResponse`
- **Error**: `ApiException<DisassociateMergedGraphqlApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateMergedGraphqlApiRequest` | `src/AmazonAppsync/Requests/Operations/DisassociateMergedGraphqlApiRequest.cs` |
| `DisassociateMergedGraphqlApiResponse` | `src/AmazonAppsync/Models/DisassociateMergedGraphqlApiResponse.cs` |
| `DisassociateMergedGraphqlApiError` | `src/AmazonAppsync/Errors/DisassociateMergedGraphqlApiError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### EvaluateCode

- **Auth**: `options.Sigv4`
- **Signature**: `EvaluateCode(EvaluateCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EvaluateCodeResponse`
- **Error**: `ApiException<EvaluateCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EvaluateCodeRequest` | `src/AmazonAppsync/Requests/Operations/EvaluateCodeRequest.cs` |
| `V1DataplaneEvaluatecodeRequest` | `src/AmazonAppsync/Models/V1DataplaneEvaluatecodeRequest.cs` |
| `EvaluateCodeResponse` | `src/AmazonAppsync/Models/EvaluateCodeResponse.cs` |
| `EvaluateCodeError` | `src/AmazonAppsync/Errors/EvaluateCodeError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### FlushApiCache

- **Auth**: `options.Sigv4`
- **Signature**: `FlushApiCache(FlushApiCacheRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<FlushApiCacheError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FlushApiCacheRequest` | `src/AmazonAppsync/Requests/Operations/FlushApiCacheRequest.cs` |
| `FlushApiCacheError` | `src/AmazonAppsync/Errors/FlushApiCacheError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetGraphqlApiEnvironmentVariables

- **Auth**: `options.Sigv4`
- **Signature**: `GetGraphqlApiEnvironmentVariables(GetGraphqlApiEnvironmentVariablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `GetGraphqlApiEnvironmentVariablesResponse`
- **Error**: `ApiException<GetGraphqlApiEnvironmentVariablesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGraphqlApiEnvironmentVariablesRequest` | `src/AmazonAppsync/Requests/Operations/GetGraphqlApiEnvironmentVariablesRequest.cs` |
| `GetGraphqlApiEnvironmentVariablesResponse` | `src/AmazonAppsync/Models/GetGraphqlApiEnvironmentVariablesResponse.cs` |
| `GetGraphqlApiEnvironmentVariablesError` | `src/AmazonAppsync/Errors/GetGraphqlApiEnvironmentVariablesError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetSchemaCreationStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetSchemaCreationStatus(GetSchemaCreationStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `GetSchemaCreationStatusResponse`
- **Error**: `ApiException<GetSchemaCreationStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSchemaCreationStatusRequest` | `src/AmazonAppsync/Requests/Operations/GetSchemaCreationStatusRequest.cs` |
| `GetSchemaCreationStatusResponse` | `src/AmazonAppsync/Models/GetSchemaCreationStatusResponse.cs` |
| `GetSchemaCreationStatusError` | `src/AmazonAppsync/Errors/GetSchemaCreationStatusError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### PutGraphqlApiEnvironmentVariables

- **Auth**: `options.Sigv4`
- **Signature**: `PutGraphqlApiEnvironmentVariables(PutGraphqlApiEnvironmentVariablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `PutGraphqlApiEnvironmentVariablesResponse`
- **Error**: `ApiException<PutGraphqlApiEnvironmentVariablesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutGraphqlApiEnvironmentVariablesRequest` | `src/AmazonAppsync/Requests/Operations/PutGraphqlApiEnvironmentVariablesRequest.cs` |
| `V1ApisEnvironmentVariablesRequest` | `src/AmazonAppsync/Models/V1ApisEnvironmentVariablesRequest.cs` |
| `PutGraphqlApiEnvironmentVariablesResponse` | `src/AmazonAppsync/Models/PutGraphqlApiEnvironmentVariablesResponse.cs` |
| `PutGraphqlApiEnvironmentVariablesError` | `src/AmazonAppsync/Errors/PutGraphqlApiEnvironmentVariablesError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### StartSchemaCreation

- **Auth**: `options.Sigv4`
- **Signature**: `StartSchemaCreation(StartSchemaCreationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `StartSchemaCreationResponse`
- **Error**: `ApiException<StartSchemaCreationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartSchemaCreationRequest` | `src/AmazonAppsync/Requests/Operations/StartSchemaCreationRequest.cs` |
| `V1ApisSchemacreationRequest` | `src/AmazonAppsync/Models/V1ApisSchemacreationRequest.cs` |
| `StartSchemaCreationResponse` | `src/AmazonAppsync/Models/StartSchemaCreationResponse.cs` |
| `StartSchemaCreationError` | `src/AmazonAppsync/Errors/StartSchemaCreationError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### StartSchemaMerge

- **Auth**: `options.Sigv4`
- **Signature**: `StartSchemaMerge(StartSchemaMergeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssociationId`, `MergedApiIdentifier`
- **Returns**: `StartSchemaMergeResponse`
- **Error**: `ApiException<StartSchemaMergeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartSchemaMergeRequest` | `src/AmazonAppsync/Requests/Operations/StartSchemaMergeRequest.cs` |
| `StartSchemaMergeResponse` | `src/AmazonAppsync/Models/StartSchemaMergeResponse.cs` |
| `StartSchemaMergeError` | `src/AmazonAppsync/Errors/StartSchemaMergeError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

