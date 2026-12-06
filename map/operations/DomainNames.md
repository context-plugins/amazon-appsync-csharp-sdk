<!-- Generated file — do not edit; regenerated with the SDK. -->

# DomainNames — operations

Accessor: `client.DomainNames` · Source: `src/AmazonAppsync/Api/DomainNames.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateApi

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateApi(AssociateApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `AssociateApiResponse`
- **Error**: `ApiException<AssociateApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateApiRequest` | `src/AmazonAppsync/Requests/DomainNames/AssociateApiRequest.cs` |
| `V1DomainnamesApiassociationRequest` | `src/AmazonAppsync/Models/V1DomainnamesApiassociationRequest.cs` |
| `AssociateApiResponse` | `src/AmazonAppsync/Models/AssociateApiResponse.cs` |
| `AssociateApiError` | `src/AmazonAppsync/Errors/AssociateApiError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### CreateDomainName

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDomainName(CreateDomainNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDomainNameResponse`
- **Error**: `ApiException<CreateDomainNameError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDomainNameRequest` | `src/AmazonAppsync/Requests/DomainNames/CreateDomainNameRequest.cs` |
| `V1DomainnamesRequest` | `src/AmazonAppsync/Models/V1DomainnamesRequest.cs` |
| `CreateDomainNameResponse` | `src/AmazonAppsync/Models/CreateDomainNameResponse.cs` |
| `CreateDomainNameError` | `src/AmazonAppsync/Errors/CreateDomainNameError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### DeleteDomainName

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDomainName(DeleteDomainNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteDomainNameError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDomainNameRequest` | `src/AmazonAppsync/Requests/DomainNames/DeleteDomainNameRequest.cs` |
| `DeleteDomainNameError` | `src/AmazonAppsync/Errors/DeleteDomainNameError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### DisassociateApi

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateApi(DisassociateApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DisassociateApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateApiRequest` | `src/AmazonAppsync/Requests/DomainNames/DisassociateApiRequest.cs` |
| `DisassociateApiError` | `src/AmazonAppsync/Errors/DisassociateApiError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetApiAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `GetApiAssociation(GetApiAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `GetApiAssociationResponse`
- **Error**: `ApiException<GetApiAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiAssociationRequest` | `src/AmazonAppsync/Requests/DomainNames/GetApiAssociationRequest.cs` |
| `GetApiAssociationResponse` | `src/AmazonAppsync/Models/GetApiAssociationResponse.cs` |
| `GetApiAssociationError` | `src/AmazonAppsync/Errors/GetApiAssociationError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetDomainName

- **Auth**: `options.Sigv4`
- **Signature**: `GetDomainName(GetDomainNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `GetDomainNameResponse`
- **Error**: `ApiException<GetDomainNameError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDomainNameRequest` | `src/AmazonAppsync/Requests/DomainNames/GetDomainNameRequest.cs` |
| `GetDomainNameResponse` | `src/AmazonAppsync/Models/GetDomainNameResponse.cs` |
| `GetDomainNameError` | `src/AmazonAppsync/Errors/GetDomainNameError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### ListDomainNames

- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainNames(ListDomainNamesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDomainNamesResponse`
- **Error**: `ApiException<ListDomainNamesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainNamesRequest` | `src/AmazonAppsync/Requests/DomainNames/ListDomainNamesRequest.cs` |
| `ListDomainNamesResponse` | `src/AmazonAppsync/Models/ListDomainNamesResponse.cs` |
| `ListDomainNamesError` | `src/AmazonAppsync/Errors/ListDomainNamesError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### UpdateDomainName

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDomainName(UpdateDomainNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `UpdateDomainNameResponse`
- **Error**: `ApiException<UpdateDomainNameError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDomainNameRequest` | `src/AmazonAppsync/Requests/DomainNames/UpdateDomainNameRequest.cs` |
| `V1DomainnamesRequestUpdateDomainName` | `src/AmazonAppsync/Models/V1DomainnamesRequestUpdateDomainName.cs` |
| `UpdateDomainNameResponse` | `src/AmazonAppsync/Models/UpdateDomainNameResponse.cs` |
| `UpdateDomainNameError` | `src/AmazonAppsync/Errors/UpdateDomainNameError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonAppsync/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

