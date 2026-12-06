<!-- Generated file — do not edit; regenerated with the SDK. -->

# Channelnamespaces — operations

Accessor: `client.Channelnamespaces` · Source: `src/AmazonAppsync/Api/Channelnamespaces.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateChannelNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `CreateChannelNamespace(CreateChannelNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Returns**: `CreateChannelNamespaceResponse`
- **Error**: `ApiException<CreateChannelNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateChannelNamespaceRequest` | `src/AmazonAppsync/Requests/Channelnamespaces/CreateChannelNamespaceRequest.cs` |
| `V2ApisChannelNamespacesRequest` | `src/AmazonAppsync/Models/V2ApisChannelNamespacesRequest.cs` |
| `CreateChannelNamespaceResponse` | `src/AmazonAppsync/Models/CreateChannelNamespaceResponse.cs` |
| `CreateChannelNamespaceError` | `src/AmazonAppsync/Errors/CreateChannelNamespaceError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAppsync/Models/ServiceQuotaExceededException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### DeleteChannelNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteChannelNamespace(DeleteChannelNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteChannelNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteChannelNamespaceRequest` | `src/AmazonAppsync/Requests/Channelnamespaces/DeleteChannelNamespaceRequest.cs` |
| `DeleteChannelNamespaceError` | `src/AmazonAppsync/Errors/DeleteChannelNamespaceError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetChannelNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `GetChannelNamespace(GetChannelNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `Name`
- **Returns**: `GetChannelNamespaceResponse`
- **Error**: `ApiException<GetChannelNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetChannelNamespaceRequest` | `src/AmazonAppsync/Requests/Channelnamespaces/GetChannelNamespaceRequest.cs` |
| `GetChannelNamespaceResponse` | `src/AmazonAppsync/Models/GetChannelNamespaceResponse.cs` |
| `GetChannelNamespaceError` | `src/AmazonAppsync/Errors/GetChannelNamespaceError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### ListChannelNamespaces

- **Auth**: `options.Sigv4`
- **Signature**: `ListChannelNamespaces(ListChannelNamespacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListChannelNamespacesResponse`
- **Error**: `ApiException<ListChannelNamespacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListChannelNamespacesRequest` | `src/AmazonAppsync/Requests/Channelnamespaces/ListChannelNamespacesRequest.cs` |
| `ListChannelNamespacesResponse` | `src/AmazonAppsync/Models/ListChannelNamespacesResponse.cs` |
| `ListChannelNamespacesError` | `src/AmazonAppsync/Errors/ListChannelNamespacesError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### UpdateChannelNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateChannelNamespace(UpdateChannelNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`, `Name`
- **Returns**: `UpdateChannelNamespaceResponse`
- **Error**: `ApiException<UpdateChannelNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateChannelNamespaceRequest` | `src/AmazonAppsync/Requests/Channelnamespaces/UpdateChannelNamespaceRequest.cs` |
| `V2ApisChannelNamespacesRequestUpdateChannelNamespace` | `src/AmazonAppsync/Models/V2ApisChannelNamespacesRequestUpdateChannelNamespace.cs` |
| `UpdateChannelNamespaceResponse` | `src/AmazonAppsync/Models/UpdateChannelNamespaceResponse.cs` |
| `UpdateChannelNamespaceError` | `src/AmazonAppsync/Errors/UpdateChannelNamespaceError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

