# SCRUM-303 - Diagrama de clases

```mermaid
classDiagram
    class SolicitaListaTipologiasDocumentalesController {
        -IClaimValidationService claimValidationService
        -IServiceSolicitaListaTipologiasDocumentales service
        -ILogger logger
        +Get(SolicitaListaTipologiasDocumentalesRequest? request) Task~ActionResult~AppResponses~List~ResponseDropdownDto~~~~
    }

    class SolicitaListaTipologiasDocumentalesRequest {
        +string Contexto
        +long? IdExpediente
        +long? IdTipoTramite
        +string? TipoPlantillaTramite
        +long? IdSerie
        +long? IdSubSerie
    }

    class IServiceSolicitaListaTipologiasDocumentales {
        +SolicitaListaTipologiasDocumentalesAsync(request, defaultDbAlias, requestId, usuarioId) Task~AppResponses~List~ResponseDropdownDto~~~
    }

    class ServiceSolicitaListaTipologiasDocumentales {
        -ISolicitaListaTipologiasDocumentalesRepository repository
        -ILogger logger
        +SolicitaListaTipologiasDocumentalesAsync(request, defaultDbAlias, requestId, usuarioId) Task~AppResponses~List~ResponseDropdownDto~~~
    }

    class ISolicitaListaTipologiasDocumentalesRepository {
        +SolicitaPorProduccionExpedienteAsync(idExpediente, alias, requestId) Task~List~ResponseDropdownDto~~
        +SolicitaPorRadicacionTramiteAsync(idTipoTramite, esEntrante, alias, requestId) Task~List~ResponseDropdownDto~~
        +SolicitaPorWorkflowTramiteAsync(idTipoTramite, esEntrante, alias, requestId) Task~List~ResponseDropdownDto~~
        +SolicitaPorSerieAsync(idSerie, alias, requestId) Task~List~ResponseDropdownDto~~
        +SolicitaPorSubSerieAsync(idSubSerie, alias, requestId) Task~List~ResponseDropdownDto~~
    }

    class SolicitaListaTipologiasDocumentalesRepository {
        -IDbConnectionFactory connectionFactory
        -ILogger logger
    }

    class TipologiasDocumentalesErrorCatalog {
        +Resolve(code) TipologiasDocumentalesErrorDescriptor
    }

    class TipologiasDocumentalesErrorResponseFactory {
        +Build(code, requestId, field, technicalDetail, data) AppResponses
        +Sanitize(raw) string
        +EnsureRequestId(requestId) string
    }

    SolicitaListaTipologiasDocumentalesController --> SolicitaListaTipologiasDocumentalesRequest
    SolicitaListaTipologiasDocumentalesController --> IServiceSolicitaListaTipologiasDocumentales
    ServiceSolicitaListaTipologiasDocumentales ..|> IServiceSolicitaListaTipologiasDocumentales
    ServiceSolicitaListaTipologiasDocumentales --> ISolicitaListaTipologiasDocumentalesRepository
    SolicitaListaTipologiasDocumentalesRepository ..|> ISolicitaListaTipologiasDocumentalesRepository
    ServiceSolicitaListaTipologiasDocumentales --> TipologiasDocumentalesErrorResponseFactory
    TipologiasDocumentalesErrorResponseFactory --> TipologiasDocumentalesErrorCatalog
```

## Dependencias principales

| Clase | Depende de | Motivo |
|---|---|---|
| Controller | `IClaimValidationService`, service | Claims y caso de uso |
| Service | Repository, logger | Orquestacion y persistencia |
| Repository | `IDbConnectionFactory`, Dapper | Acceso a base documental |
| ErrorFactory | ErrorCatalog | Respuestas sanitizadas |
