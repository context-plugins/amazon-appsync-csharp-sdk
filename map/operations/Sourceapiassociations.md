<!-- Generated file — do not edit; regenerated with the SDK. -->

# Sourceapiassociations — operations

Accessor: `client.Sourceapiassociations` · Source: `src/AmazonAppsync/Api/Sourceapiassociations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateSourceGraphqlApi

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateSourceGraphqlApi(AssociateSourceGraphqlApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MergedApiIdentifier`
- **Returns**: `AssociateSourceGraphqlApiResponse`
- **Error**: `ApiException<AssociateSourceGraphqlApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateSourceGraphqlApiRequest` | `src/AmazonAppsync/Requests/Sourceapiassociations/AssociateSourceGraphqlApiRequest.cs` |
| `V1MergedApisSourceApiAssociationsRequest` | `src/AmazonAppsync/Models/V1MergedApisSourceApiAssociationsRequest.cs` |
| `AssociateSourceGraphqlApiResponse` | `src/AmazonAppsync/Models/AssociateSourceGraphqlApiResponse.cs` |
| `AssociateSourceGraphqlApiError` | `src/AmazonAppsync/Errors/AssociateSourceGraphqlApiError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `LimitExceededException` | `src/AmazonAppsync/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### DisassociateSourceGraphqlApi

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateSourceGraphqlApi(DisassociateSourceGraphqlApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MergedApiIdentifier`, `AssociationId`
- **Returns**: `DisassociateSourceGraphqlApiResponse`
- **Error**: `ApiException<DisassociateSourceGraphqlApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateSourceGraphqlApiRequest` | `src/AmazonAppsync/Requests/Sourceapiassociations/DisassociateSourceGraphqlApiRequest.cs` |
| `DisassociateSourceGraphqlApiResponse` | `src/AmazonAppsync/Models/DisassociateSourceGraphqlApiResponse.cs` |
| `DisassociateSourceGraphqlApiError` | `src/AmazonAppsync/Errors/DisassociateSourceGraphqlApiError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### GetSourceApiAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `GetSourceApiAssociation(GetSourceApiAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MergedApiIdentifier`, `AssociationId`
- **Returns**: `GetSourceApiAssociationResponse`
- **Error**: `ApiException<GetSourceApiAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSourceApiAssociationRequest` | `src/AmazonAppsync/Requests/Sourceapiassociations/GetSourceApiAssociationRequest.cs` |
| `GetSourceApiAssociationResponse` | `src/AmazonAppsync/Models/GetSourceApiAssociationResponse.cs` |
| `GetSourceApiAssociationError` | `src/AmazonAppsync/Errors/GetSourceApiAssociationError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### ListSourceApiAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListSourceApiAssociations(ListSourceApiAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApiId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListSourceApiAssociationsResponse`
- **Error**: `ApiException<ListSourceApiAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSourceApiAssociationsRequest` | `src/AmazonAppsync/Requests/Sourceapiassociations/ListSourceApiAssociationsRequest.cs` |
| `ListSourceApiAssociationsResponse` | `src/AmazonAppsync/Models/ListSourceApiAssociationsResponse.cs` |
| `ListSourceApiAssociationsError` | `src/AmazonAppsync/Errors/ListSourceApiAssociationsError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

### UpdateSourceApiAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSourceApiAssociation(UpdateSourceApiAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssociationId`, `MergedApiIdentifier`
- **Returns**: `UpdateSourceApiAssociationResponse`
- **Error**: `ApiException<UpdateSourceApiAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSourceApiAssociationRequest` | `src/AmazonAppsync/Requests/Sourceapiassociations/UpdateSourceApiAssociationRequest.cs` |
| `V1MergedApisSourceApiAssociationsRequestUpdateSourceApiAssociation` | `src/AmazonAppsync/Models/V1MergedApisSourceApiAssociationsRequestUpdateSourceApiAssociation.cs` |
| `UpdateSourceApiAssociationResponse` | `src/AmazonAppsync/Models/UpdateSourceApiAssociationResponse.cs` |
| `UpdateSourceApiAssociationError` | `src/AmazonAppsync/Errors/UpdateSourceApiAssociationError.cs` |
| `BadRequestException` | `src/AmazonAppsync/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAppsync/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAppsync/Models/NotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonAppsync/Models/ConcurrentModificationException.cs` |
| `InternalFailureException` | `src/AmazonAppsync/Models/InternalFailureException.cs` |

