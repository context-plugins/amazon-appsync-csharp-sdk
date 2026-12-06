<!-- Generated file — do not edit; regenerated with the SDK. -->

# Apis — operations

Accessor: `client.Apis` · Source: `src/AmazonAppsync/Api/Apis.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApi

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApi(CreateApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateApiResponse`
- **Error**: `ApiException<CreateApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApiRequest` | `src/AmazonAppsync/Requests/Apis/CreateApiRequest.cs` |
| `V2ApisRequest` | `src/AmazonAppsync/Models/V2ApisRequest.cs` |
| `CreateApiResponse` | `src/AmazonAppsync/Models/CreateApiResponse.cs` |
| `CreateApiError` | `src/AmazonAppsync/Errors/CreateApiError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAppsync/Models/ServiceQuotaExceededException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### CreateGraphqlApi

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGraphqlApi(CreateGraphqlApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateGraphqlApiResponse`
- **Error**: `ApiException<CreateGraphqlApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiLimitExceededException([NotNullWhen(true)] out ApiLimitExceededException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGraphqlApiRequest` | `src/AmazonAppsync/Requests/Apis/CreateGraphqlApiRequest.cs` |
| `V1ApisRequest` | `src/AmazonAppsync/Models/V1ApisRequest.cs` |
| `CreateGraphqlApiResponse` | `src/AmazonAppsync/Models/CreateGraphqlApiResponse.cs` |
| `CreateGraphqlApiError` | `src/AmazonAppsync/Errors/CreateGraphqlApiError.cs` |
| `ApiLimitExceededException` | `src/AmazonAppsync/Models/ApiLimitExceededException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `LimitExceededException` | `src/AmazonAppsync/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### DeleteApi

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApi(DeleteApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApiRequest` | `src/AmazonAppsync/Requests/Apis/DeleteApiRequest.cs` |
| `DeleteApiError` | `src/AmazonAppsync/Errors/DeleteApiError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### DeleteGraphqlApi

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGraphqlApi(DeleteGraphqlApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteGraphqlApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGraphqlApiRequest` | `src/AmazonAppsync/Requests/Apis/DeleteGraphqlApiRequest.cs` |
| `DeleteGraphqlApiError` | `src/AmazonAppsync/Errors/DeleteGraphqlApiError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetApi

- **Auth**: `options.Sigv4`
- **Signature**: `GetApi(GetApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `GetApiResponse`
- **Error**: `ApiException<GetApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiRequest` | `src/AmazonAppsync/Requests/Apis/GetApiRequest.cs` |
| `GetApiResponse` | `src/AmazonAppsync/Models/GetApiResponse.cs` |
| `GetApiError` | `src/AmazonAppsync/Errors/GetApiError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetGraphqlApi

- **Auth**: `options.Sigv4`
- **Signature**: `GetGraphqlApi(GetGraphqlApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `GetGraphqlApiResponse`
- **Error**: `ApiException<GetGraphqlApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGraphqlApiRequest` | `src/AmazonAppsync/Requests/Apis/GetGraphqlApiRequest.cs` |
| `GetGraphqlApiResponse` | `src/AmazonAppsync/Models/GetGraphqlApiResponse.cs` |
| `GetGraphqlApiError` | `src/AmazonAppsync/Errors/GetGraphqlApiError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### ListApis

- **Auth**: `options.Sigv4`
- **Signature**: `ListApis(ListApisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListApisResponse`
- **Error**: `ApiException<ListApisError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApisRequest` | `src/AmazonAppsync/Requests/Apis/ListApisRequest.cs` |
| `ListApisResponse` | `src/AmazonAppsync/Models/ListApisResponse.cs` |
| `ListApisError` | `src/AmazonAppsync/Errors/ListApisError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### ListGraphqlApis

- **Auth**: `options.Sigv4`
- **Signature**: `ListGraphqlApis(ListGraphqlApisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `apiType` ← `ApiType`, `owner` ← `Owner`
- **Returns**: `ListGraphqlApisResponse`
- **Error**: `ApiException<ListGraphqlApisError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGraphqlApisRequest` | `src/AmazonAppsync/Requests/Apis/ListGraphqlApisRequest.cs` |
| `ApiTypeListGraphqlApis` | `src/AmazonAppsync/Models/Enums/ApiTypeListGraphqlApis.cs` |
| `Owner` | `src/AmazonAppsync/Models/Enums/Owner.cs` |
| `ListGraphqlApisResponse` | `src/AmazonAppsync/Models/ListGraphqlApisResponse.cs` |
| `ListGraphqlApisError` | `src/AmazonAppsync/Errors/ListGraphqlApisError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### UpdateApi

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApi(UpdateApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `UpdateApiResponse`
- **Error**: `ApiException<UpdateApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApiRequest` | `src/AmazonAppsync/Requests/Apis/UpdateApiRequest.cs` |
| `V2ApisRequestUpdateApi` | `src/AmazonAppsync/Models/V2ApisRequestUpdateApi.cs` |
| `UpdateApiResponse` | `src/AmazonAppsync/Models/UpdateApiResponse.cs` |
| `UpdateApiError` | `src/AmazonAppsync/Errors/UpdateApiError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### UpdateGraphqlApi

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGraphqlApi(UpdateGraphqlApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `UpdateGraphqlApiResponse`
- **Error**: `ApiException<UpdateGraphqlApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGraphqlApiRequest` | `src/AmazonAppsync/Requests/Apis/UpdateGraphqlApiRequest.cs` |
| `V1ApisRequestUpdateGraphqlApi` | `src/AmazonAppsync/Models/V1ApisRequestUpdateGraphqlApi.cs` |
| `UpdateGraphqlApiResponse` | `src/AmazonAppsync/Models/UpdateGraphqlApiResponse.cs` |
| `UpdateGraphqlApiError` | `src/AmazonAppsync/Errors/UpdateGraphqlApiError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

