<!-- Generated file — do not edit; regenerated with the SDK. -->

# Types — operations

Accessor: `client.Types` · Source: `src/AmazonAppsync/Api/Types.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateType

- **Auth**: `options.Sigv4`
- **Signature**: `CreateType(CreateTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `CreateTypeResponse`
- **Error**: `ApiException<CreateTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTypeRequest` | `src/AmazonAppsync/Requests/Types/CreateTypeRequest.cs` |
| `V1ApisTypesRequest` | `src/AmazonAppsync/Models/V1ApisTypesRequest.cs` |
| `CreateTypeResponse` | `src/AmazonAppsync/Models/CreateTypeResponse.cs` |
| `CreateTypeError` | `src/AmazonAppsync/Errors/CreateTypeError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### DeleteType

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteType(DeleteTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `TypeName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTypeRequest` | `src/AmazonAppsync/Requests/Types/DeleteTypeRequest.cs` |
| `DeleteTypeError` | `src/AmazonAppsync/Errors/DeleteTypeError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetType

- **Auth**: `options.Sigv4`
- **Signature**: `GetType(GetTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `TypeName`, `Format`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `GetTypeResponse`
- **Error**: `ApiException<GetTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTypeRequest` | `src/AmazonAppsync/Requests/Types/GetTypeRequest.cs` |
| `FormatVariantQvmdos` | `src/AmazonAppsync/Models/Enums/FormatVariantQvmdos.cs` |
| `GetTypeResponse` | `src/AmazonAppsync/Models/GetTypeResponse.cs` |
| `GetTypeError` | `src/AmazonAppsync/Errors/GetTypeError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### ListTypes

- **Auth**: `options.Sigv4`
- **Signature**: `ListTypes(ListTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `Format`
- **Query params (wire ← C#)**: `format` ← `Format`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListTypesResponse`
- **Error**: `ApiException<ListTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTypesRequest` | `src/AmazonAppsync/Requests/Types/ListTypesRequest.cs` |
| `FormatVariantQvmdos` | `src/AmazonAppsync/Models/Enums/FormatVariantQvmdos.cs` |
| `ListTypesResponse` | `src/AmazonAppsync/Models/ListTypesResponse.cs` |
| `ListTypesError` | `src/AmazonAppsync/Errors/ListTypesError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### ListTypesByAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `ListTypesByAssociation(ListTypesByAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MergedApiIdentifier`, `AssociationId`, `Format`
- **Query params (wire ← C#)**: `format` ← `Format`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListTypesByAssociationResponse`
- **Error**: `ApiException<ListTypesByAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTypesByAssociationRequest` | `src/AmazonAppsync/Requests/Types/ListTypesByAssociationRequest.cs` |
| `FormatVariantQvmdos` | `src/AmazonAppsync/Models/Enums/FormatVariantQvmdos.cs` |
| `ListTypesByAssociationResponse` | `src/AmazonAppsync/Models/ListTypesByAssociationResponse.cs` |
| `ListTypesByAssociationError` | `src/AmazonAppsync/Errors/ListTypesByAssociationError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### UpdateType

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateType(UpdateTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `TypeName`
- **Returns**: `UpdateTypeResponse`
- **Error**: `ApiException<UpdateTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTypeRequest` | `src/AmazonAppsync/Requests/Types/UpdateTypeRequest.cs` |
| `V1ApisTypesRequestUpdateType` | `src/AmazonAppsync/Models/V1ApisTypesRequestUpdateType.cs` |
| `UpdateTypeResponse` | `src/AmazonAppsync/Models/UpdateTypeResponse.cs` |
| `UpdateTypeError` | `src/AmazonAppsync/Errors/UpdateTypeError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

