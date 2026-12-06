<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataSources — operations

Accessor: `client.DataSources` · Source: `src/AmazonAppsync/Api/DataSources.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataSource

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataSource(CreateDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `CreateDataSourceResponse`
- **Error**: `ApiException<CreateDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataSourceRequest` | `src/AmazonAppsync/Requests/DataSources/CreateDataSourceRequest.cs` |
| `V1ApisDatasourcesRequest` | `src/AmazonAppsync/Models/V1ApisDatasourcesRequest.cs` |
| `CreateDataSourceResponse` | `src/AmazonAppsync/Models/CreateDataSourceResponse.cs` |
| `CreateDataSourceError` | `src/AmazonAppsync/Errors/CreateDataSourceError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### DeleteDataSource

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataSource(DeleteDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataSourceRequest` | `src/AmazonAppsync/Requests/DataSources/DeleteDataSourceRequest.cs` |
| `DeleteDataSourceError` | `src/AmazonAppsync/Errors/DeleteDataSourceError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetDataSource

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataSource(GetDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `Name`
- **Returns**: `GetDataSourceResponse`
- **Error**: `ApiException<GetDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataSourceRequest` | `src/AmazonAppsync/Requests/DataSources/GetDataSourceRequest.cs` |
| `GetDataSourceResponse` | `src/AmazonAppsync/Models/GetDataSourceResponse.cs` |
| `GetDataSourceError` | `src/AmazonAppsync/Errors/GetDataSourceError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetDataSourceIntrospection

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataSourceIntrospection(GetDataSourceIntrospectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IntrospectionId`
- **Query params (wire ← C#)**: `includeModelsSDL` ← `IncludeModelsSdl`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `GetDataSourceIntrospectionResponse`
- **Error**: `ApiException<GetDataSourceIntrospectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataSourceIntrospectionRequest` | `src/AmazonAppsync/Requests/DataSources/GetDataSourceIntrospectionRequest.cs` |
| `GetDataSourceIntrospectionResponse` | `src/AmazonAppsync/Models/GetDataSourceIntrospectionResponse.cs` |
| `GetDataSourceIntrospectionError` | `src/AmazonAppsync/Errors/GetDataSourceIntrospectionError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### ListDataSources

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataSources(ListDataSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDataSourcesResponse`
- **Error**: `ApiException<ListDataSourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataSourcesRequest` | `src/AmazonAppsync/Requests/DataSources/ListDataSourcesRequest.cs` |
| `ListDataSourcesResponse` | `src/AmazonAppsync/Models/ListDataSourcesResponse.cs` |
| `ListDataSourcesError` | `src/AmazonAppsync/Errors/ListDataSourcesError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### StartDataSourceIntrospection

- **Auth**: `options.Sigv4`
- **Signature**: `StartDataSourceIntrospection(StartDataSourceIntrospectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartDataSourceIntrospectionResponse`
- **Error**: `ApiException<StartDataSourceIntrospectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDataSourceIntrospectionRequest` | `src/AmazonAppsync/Requests/DataSources/StartDataSourceIntrospectionRequest.cs` |
| `V1DatasourcesIntrospectionsRequest` | `src/AmazonAppsync/Models/V1DatasourcesIntrospectionsRequest.cs` |
| `StartDataSourceIntrospectionResponse` | `src/AmazonAppsync/Models/StartDataSourceIntrospectionResponse.cs` |
| `StartDataSourceIntrospectionError` | `src/AmazonAppsync/Errors/StartDataSourceIntrospectionError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### UpdateDataSource

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataSource(UpdateDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `Name`
- **Returns**: `UpdateDataSourceResponse`
- **Error**: `ApiException<UpdateDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDataSourceRequest` | `src/AmazonAppsync/Requests/DataSources/UpdateDataSourceRequest.cs` |
| `V1ApisDatasourcesRequestUpdateDataSource` | `src/AmazonAppsync/Models/V1ApisDatasourcesRequestUpdateDataSource.cs` |
| `UpdateDataSourceResponse` | `src/AmazonAppsync/Models/UpdateDataSourceResponse.cs` |
| `UpdateDataSourceError` | `src/AmazonAppsync/Errors/UpdateDataSourceError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

