# Clases

```mermaid
classDiagram
    class SolicitaListaTipologiasDocumentalesController {
        +Get(request)
    }

    class SolicitaListaTipologiasDocumentalesRequest {
        +string Contexto
        +long? IdExpediente
        +long? IdTipoTramite
        +long? IdSerie
        +long? IdSubSerie
        +long? IdTareaWf
        +int? IdRutaWf
        +string? NombreRutaWorkflow
        +string? RadicadoExterno
        +string? Matricula
        +string? NombreGabinete
    }

    class ServiceSolicitaListaTipologiasDocumentales {
        +SolicitaListaTipologiasDocumentalesAsync()
    }

    class IContextoTipologiaResolverService {
        +ResolverAsync()
    }

    class ContextoTipologiaResuelto {
        +string ContextoSolicitado
        +string ContextoFinal
        +long? IdTipoTramite
        +long? IdExpediente
        +long? IdSerie
        +long? IdSubSerie
        +int? IdRutaWf
        +string FuenteResolucion
        +string? ErrorCode
        +string? ErrorField
    }

    class IContextoTipologiaResolverRepository {
        +SolicitaIdRutaWorkflowPorTareaAsync()
        +SolicitaNombreCampoTramiteRutaAsync()
        +SolicitaNombreRutaWorkflowAsync()
        +SolicitaNombreTramiteWorkflowAsync()
        +SolicitaIdTipoTramitePorDescripcionAsync()
        +SolicitaIdTipoTramiteExternoPorNombreAsync()
        +SolicitaIdExpedientePorRadicadoExternoAsync()
        +SolicitaIdExpedienteSiiAsync()
    }

    class DynamicTableQueryOptions {
        +ForWorkflowRoute()
        +ValidateIdentifier()
    }

    SolicitaListaTipologiasDocumentalesController --> ServiceSolicitaListaTipologiasDocumentales
    ServiceSolicitaListaTipologiasDocumentales --> IContextoTipologiaResolverService
    IContextoTipologiaResolverService --> IContextoTipologiaResolverRepository
    IContextoTipologiaResolverRepository --> DynamicTableQueryOptions
    IContextoTipologiaResolverService --> ContextoTipologiaResuelto
```
