<!-- Generated file — do not edit; regenerated with the SDK. -->

# Functions — operations

Accessor: `client.Functions` · Source: `src/AmazonAppsync/Api/Functions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFunction

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFunction(CreateFunctionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `CreateFunctionResponse`
- **Error**: `ApiException<CreateFunctionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFunctionRequest` | `src/AmazonAppsync/Requests/Functions/CreateFunctionRequest.cs` |
| `V1ApisFunctionsRequest` | `src/AmazonAppsync/Models/V1ApisFunctionsRequest.cs` |
| `CreateFunctionResponse` | `src/AmazonAppsync/Models/CreateFunctionResponse.cs` |
| `CreateFunctionError` | `src/AmazonAppsync/Errors/CreateFunctionError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### DeleteFunction

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFunction(DeleteFunctionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `FunctionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteFunctionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFunctionRequest` | `src/AmazonAppsync/Requests/Functions/DeleteFunctionRequest.cs` |
| `DeleteFunctionError` | `src/AmazonAppsync/Errors/DeleteFunctionError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetFunction

- **Auth**: `options.Sigv4`
- **Signature**: `GetFunction(GetFunctionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `FunctionId`
- **Returns**: `GetFunctionResponse`
- **Error**: `ApiException<GetFunctionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFunctionRequest` | `src/AmazonAppsync/Requests/Functions/GetFunctionRequest.cs` |
| `GetFunctionResponse` | `src/AmazonAppsync/Models/GetFunctionResponse.cs` |
| `GetFunctionError` | `src/AmazonAppsync/Errors/GetFunctionError.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |

### ListFunctions

- **Auth**: `options.Sigv4`
- **Signature**: `ListFunctions(ListFunctionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListFunctionsResponse`
- **Error**: `ApiException<ListFunctionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFunctionsRequest` | `src/AmazonAppsync/Requests/Functions/ListFunctionsRequest.cs` |
| `ListFunctionsResponse` | `src/AmazonAppsync/Models/ListFunctionsResponse.cs` |
| `ListFunctionsError` | `src/AmazonAppsync/Errors/ListFunctionsError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### UpdateFunction

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFunction(UpdateFunctionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `FunctionId`
- **Returns**: `UpdateFunctionResponse`
- **Error**: `ApiException<UpdateFunctionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFunctionRequest` | `src/AmazonAppsync/Requests/Functions/UpdateFunctionRequest.cs` |
| `V1ApisFunctionsRequestUpdateFunction` | `src/AmazonAppsync/Models/V1ApisFunctionsRequestUpdateFunction.cs` |
| `UpdateFunctionResponse` | `src/AmazonAppsync/Models/UpdateFunctionResponse.cs` |
| `UpdateFunctionError` | `src/AmazonAppsync/Errors/UpdateFunctionError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

