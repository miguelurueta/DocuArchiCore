# SCRUM-303 - Diagramas

## Componentes

```mermaid
flowchart LR
    UI[Frontend carga documental] --> API[DocuArchi.Api Controller]
    API --> SVC[MiApp.Services TipologiasDocumentales]
    SVC --> REPO[MiApp.Repository TipologiasDocumentales]
    REPO --> DB[(Base documental)]
```

## Flujo

```mermaid
sequenceDiagram
    participant UI as Frontend
    participant API as Controller
    participant SVC as Service
    participant REPO as Repository
    participant DB as Base documental

    UI->>API: GET /tipologias-documentales?contexto=TRD_SERIE&idSerie=10
    API->>API: Validar defaulalias y usuarioid
    API->>SVC: SolicitaListaTipologiasDocumentalesAsync
    SVC->>SVC: Validar contexto y parametros
    SVC->>REPO: SolicitaPorSerieAsync
    REPO->>DB: SQL parametrizado
    DB-->>REPO: tipo_doc_series
    REPO-->>SVC: ResponseDropdownDto
    SVC-->>API: AppResponses<List<ResponseDropdownDto>>
    API-->>UI: 200 OK
```
