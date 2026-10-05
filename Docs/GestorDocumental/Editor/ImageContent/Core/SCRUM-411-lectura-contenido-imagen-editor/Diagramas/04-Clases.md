# Clases y dependencias reales

## Convención

- `[CODE]`: tipo compilado registrado en `diagram-contract.json`.
- `[EXTERNAL]`: infraestructura externa al caso de uso (`BaseEmpresa`).
- `[CONCEPT]`: no se representa como clase.

```mermaid
classDiagram
    class Controller["[CODE] SolicitaEditorImageContentController"]
    class ClaimService["[CODE] IClaimValidationService"]
    class ServiceContract["[CODE] IServiceSolicitaEditorImageContent"]
    class Service["[CODE] ServiceSolicitaEditorImageContent"]
    class ServiceResult["[CODE] EditorImageContentResult"]
    class RepositoryContract["[CODE] ISolicitaEditorImageContentRepository"]
    class Repository["[CODE] SolicitaEditorImageContentRepository"]
    class RepositoryResult["[CODE] EditorImageContentRepositoryResult"]
    class Engine["[CODE] IDapperCrudEngine"]
    class Query["[CODE] QueryOptions"]
    class Model["[CODE] RaEditorDocumentImage"]
    class ErrorFactory["[CODE] EditorImageContentErrorResponseFactory"]
    class ErrorEnvelope["[CODE] AppResponses<T>"]
    class DI["[CODE] GestorDocumentalServiceCollectionExtensions"]
    class Database["[EXTERNAL] BaseEmpresa"]

    Controller --> ClaimService
    Controller --> ServiceContract
    Controller --> ErrorFactory
    ServiceContract <|.. Service
    Service --> ServiceResult
    Service --> RepositoryContract
    RepositoryContract <|.. Repository
    Repository --> RepositoryResult
    Repository --> Engine
    Repository --> Query
    Repository --> Model
    Engine --> Database
    ErrorFactory --> ErrorEnvelope
    DI --> ServiceContract
    DI --> RepositoryContract
```

%% CODE-REF: DocuArchi.Api.Infrastructure.DependencyInjection.GestorDocumentalServiceCollectionExtensions.AddEditorImageContent(Microsoft.Extensions.DependencyInjection.IServiceCollection) : Microsoft.Extensions.DependencyInjection.IServiceCollection
%% CODE-REF: MiApp.Services.Service.GestorDocumental.Editor.ServiceSolicitaEditorImageContent.GetAsync(System.String?,System.String?,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.Editor.EditorImageContentResult>
%% CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.Editor.SolicitaEditorImageContentRepository.GetActiveByUidAsync(System.String,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.Editor.EditorImageContentRepositoryResult>
%% CODE-REF: MiApp.Services.Service.GestorDocumental.Editor.EditorImageContentErrorResponseFactory.Build(System.String,System.String?) : MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
%% CODE-TYPE: DocuArchi.Api.Controllers.GestorDocumental.Editor.SolicitaEditorImageContentController
%% CODE-TYPE: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.IClaimValidationService
%% CODE-TYPE: MiApp.Services.Service.GestorDocumental.Editor.IServiceSolicitaEditorImageContent
%% CODE-TYPE: MiApp.Repository.Repositorio.GestorDocumental.Editor.ISolicitaEditorImageContentRepository
%% CODE-TYPE: MiApp.Repository.DataAccess.IDapperCrudEngine
%% CODE-TYPE: MiApp.Repository.DataAccess.QueryOptions
%% CODE-TYPE: MiApp.Services.Service.GestorDocumental.Editor.EditorImageContentResult
%% CODE-TYPE: MiApp.Repository.Repositorio.GestorDocumental.Editor.EditorImageContentRepositoryResult
%% CODE-TYPE: MiApp.Models.Models.GestorDocumental.Editor.RaEditorDocumentImage
%% CODE-TYPE: MiApp.DTOs.DTOs.Utilidades.AppResponses`1

## Trazabilidad

Las relaciones de implementación de interfaces se validan con `Type.IsAssignableFrom`; las propiedades de los resultados, modelo y envelope se validan mediante reflexión y metadatos de nulabilidad.
