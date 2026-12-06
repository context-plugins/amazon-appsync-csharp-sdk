<!-- Generated file — do not edit; regenerated with the SDK. -->

# Resolvers — operations

Accessor: `client.Resolvers` · Source: `src/AmazonAppsync/Api/Resolvers.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateResolver

- **Auth**: `options.Sigv4`
- **Signature**: `CreateResolver(CreateResolverRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `TypeName`
- **Returns**: `CreateResolverResponse`
- **Error**: `ApiException<CreateResolverError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateResolverRequest` | `src/AmazonAppsync/Requests/Resolvers/CreateResolverRequest.cs` |
| `V1ApisTypesResolversRequest` | `src/AmazonAppsync/Models/V1ApisTypesResolversRequest.cs` |
| `CreateResolverResponse` | `src/AmazonAppsync/Models/CreateResolverResponse.cs` |
| `CreateResolverError` | `src/AmazonAppsync/Errors/CreateResolverError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### DeleteResolver

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResolver(DeleteResolverRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `TypeName`, `FieldName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteResolverError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResolverRequest` | `src/AmazonAppsync/Requests/Resolvers/DeleteResolverRequest.cs` |
| `DeleteResolverError` | `src/AmazonAppsync/Errors/DeleteResolverError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetResolver

- **Auth**: `options.Sigv4`
- **Signature**: `GetResolver(GetResolverRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `TypeName`, `FieldName`
- **Returns**: `GetResolverResponse`
- **Error**: `ApiException<GetResolverError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResolverRequest` | `src/AmazonAppsync/Requests/Resolvers/GetResolverRequest.cs` |
| `GetResolverResponse` | `src/AmazonAppsync/Models/GetResolverResponse.cs` |
| `GetResolverError` | `src/AmazonAppsync/Errors/GetResolverError.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |

### ListResolvers

- **Auth**: `options.Sigv4`
- **Signature**: `ListResolvers(ListResolversRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `TypeName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListResolversResponse`
- **Error**: `ApiException<ListResolversError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResolversRequest` | `src/AmazonAppsync/Requests/Resolvers/ListResolversRequest.cs` |
| `ListResolversResponse` | `src/AmazonAppsync/Models/ListResolversResponse.cs` |
| `ListResolversError` | `src/AmazonAppsync/Errors/ListResolversError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### ListResolversByFunction

- **Auth**: `options.Sigv4`
- **Signature**: `ListResolversByFunction(ListResolversByFunctionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `FunctionId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListResolversByFunctionResponse`
- **Error**: `ApiException<ListResolversByFunctionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResolversByFunctionRequest` | `src/AmazonAppsync/Requests/Resolvers/ListResolversByFunctionRequest.cs` |
| `ListResolversByFunctionResponse` | `src/AmazonAppsync/Models/ListResolversByFunctionResponse.cs` |
| `ListResolversByFunctionError` | `src/AmazonAppsync/Errors/ListResolversByFunctionError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### UpdateResolver

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateResolver(UpdateResolverRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `TypeName`, `FieldName`
- **Returns**: `UpdateResolverResponse`
- **Error**: `ApiException<UpdateResolverError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateResolverRequest` | `src/AmazonAppsync/Requests/Resolvers/UpdateResolverRequest.cs` |
| `V1ApisTypesResolversFieldNameRequest` | `src/AmazonAppsync/Models/V1ApisTypesResolversFieldNameRequest.cs` |
| `UpdateResolverResponse` | `src/AmazonAppsync/Models/UpdateResolverResponse.cs` |
| `UpdateResolverError` | `src/AmazonAppsync/Errors/UpdateResolverError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

