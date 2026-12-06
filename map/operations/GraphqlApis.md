<!-- Generated file — do not edit; regenerated with the SDK. -->

# GraphqlApis — operations

Accessor: `client.GraphqlApis` · Source: `src/AmazonAppsync/Api/GraphqlApis.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGraphqlApi2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGraphqlApi2(CreateGraphqlApi2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateGraphqlApiResponse`
- **Error**: `ApiException<CreateGraphqlApi2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetApiLimitExceededException([NotNullWhen(true)] out ApiLimitExceededException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGraphqlApi2Request` | `src/AmazonAppsync/Requests/GraphqlApis/CreateGraphqlApi2Request.cs` |
| `V1ApisRequest` | `src/AmazonAppsync/Models/V1ApisRequest.cs` |
| `CreateGraphqlApiResponse` | `src/AmazonAppsync/Models/CreateGraphqlApiResponse.cs` |
| `CreateGraphqlApi2Error` | `src/AmazonAppsync/Errors/CreateGraphqlApi2Error.cs` |
| `ApiLimitExceededException` | `src/AmazonAppsync/Models/ApiLimitExceededException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `LimitExceededException` | `src/AmazonAppsync/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### DeleteGraphqlApi2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGraphqlApi2(DeleteGraphqlApi2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteGraphqlApi2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGraphqlApi2Request` | `src/AmazonAppsync/Requests/GraphqlApis/DeleteGraphqlApi2Request.cs` |
| `DeleteGraphqlApi2Error` | `src/AmazonAppsync/Errors/DeleteGraphqlApi2Error.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### EvaluateMappingTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `EvaluateMappingTemplate(EvaluateMappingTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EvaluateMappingTemplateResponse`
- **Error**: `ApiException<EvaluateMappingTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EvaluateMappingTemplateRequest` | `src/AmazonAppsync/Requests/GraphqlApis/EvaluateMappingTemplateRequest.cs` |
| `V1DataplaneEvaluatetemplateRequest` | `src/AmazonAppsync/Models/V1DataplaneEvaluatetemplateRequest.cs` |
| `EvaluateMappingTemplateResponse` | `src/AmazonAppsync/Models/EvaluateMappingTemplateResponse.cs` |
| `EvaluateMappingTemplateError` | `src/AmazonAppsync/Errors/EvaluateMappingTemplateError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetGraphqlApi2

- **Auth**: `options.Sigv4`
- **Signature**: `GetGraphqlApi2(GetGraphqlApi2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `GetGraphqlApiResponse`
- **Error**: `ApiException<GetGraphqlApi2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGraphqlApi2Request` | `src/AmazonAppsync/Requests/GraphqlApis/GetGraphqlApi2Request.cs` |
| `GetGraphqlApiResponse` | `src/AmazonAppsync/Models/GetGraphqlApiResponse.cs` |
| `GetGraphqlApi2Error` | `src/AmazonAppsync/Errors/GetGraphqlApi2Error.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### ListGraphqlApis2

- **Auth**: `options.Sigv4`
- **Signature**: `ListGraphqlApis2(ListGraphqlApis2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `apiType` ← `ApiType`, `owner` ← `Owner`
- **Returns**: `ListGraphqlApisResponse`
- **Error**: `ApiException<ListGraphqlApis2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGraphqlApis2Request` | `src/AmazonAppsync/Requests/GraphqlApis/ListGraphqlApis2Request.cs` |
| `ApiTypeListGraphqlApis` | `src/AmazonAppsync/Models/Enums/ApiTypeListGraphqlApis.cs` |
| `Owner` | `src/AmazonAppsync/Models/Enums/Owner.cs` |
| `ListGraphqlApisResponse` | `src/AmazonAppsync/Models/ListGraphqlApisResponse.cs` |
| `ListGraphqlApis2Error` | `src/AmazonAppsync/Errors/ListGraphqlApis2Error.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### UpdateGraphqlApi2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGraphqlApi2(UpdateGraphqlApi2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `UpdateGraphqlApiResponse`
- **Error**: `ApiException<UpdateGraphqlApi2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGraphqlApi2Request` | `src/AmazonAppsync/Requests/GraphqlApis/UpdateGraphqlApi2Request.cs` |
| `V1ApisRequestUpdateGraphqlApi` | `src/AmazonAppsync/Models/V1ApisRequestUpdateGraphqlApi.cs` |
| `UpdateGraphqlApiResponse` | `src/AmazonAppsync/Models/UpdateGraphqlApiResponse.cs` |
| `UpdateGraphqlApi2Error` | `src/AmazonAppsync/Errors/UpdateGraphqlApi2Error.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

