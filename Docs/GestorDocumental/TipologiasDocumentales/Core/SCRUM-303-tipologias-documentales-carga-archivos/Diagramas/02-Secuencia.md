# SCRUM-303 - Diagrama de secuencia

```mermaid
sequenceDiagram
    participant UI as Frontend
    participant API as SolicitaListaTipologiasDocumentalesController
    participant Claims as IClaimValidationService
    participant SVC as ServiceSolicitaListaTipologiasDocumentales
    participant REPO as SolicitaListaTipologiasDocumentalesRepository
    participant DB as Base documental

    UI->>API: GET /api/gestor-documental/tipologias-documentales?contexto=TRD_SERIE&idSerie=10
    API->>Claims: ValidateClaim("defaulalias")
    Claims-->>API: alias valido
    API->>Claims: ValidateClaim("usuarioid")
    Claims-->>API: usuario opcional
    API->>SVC: SolicitaListaTipologiasDocumentalesAsync(request, alias, requestId, usuarioId)
    SVC->>SVC: Normalizar contexto
    SVC->>SVC: Validar parametro requerido
    SVC->>REPO: SolicitaPorSerieAsync(idSerie, alias, requestId)
    REPO->>DB: SELECT parametrizado tipo_doc_series
    DB-->>REPO: filas Id/Descripcion
    REPO-->>SVC: List<ResponseDropdownDto>
    SVC->>SVC: Filtrar, deduplicar y ordenar
    SVC-->>API: AppResponses<List<ResponseDropdownDto>>
    API-->>UI: 200 OK
```

## Secuencia de error de validacion

```mermaid
sequenceDiagram
    participant UI as Frontend
    participant API as Controller
    participant SVC as Service

    UI->>API: GET ?contexto=TRD_SERIE
    API->>SVC: SolicitaListaTipologiasDocumentalesAsync
    SVC->>SVC: Detecta idSerie faltante
    SVC-->>API: TIPDOC-VAL-PARAM-REQUIRED
    API-->>UI: 400 BadRequest
```
