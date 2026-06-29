# Casos De Uso

```mermaid
flowchart LR
    Usuario[Cliente autorizado] --> API[TipologiasDocumentales API]
    API --> Directo[Consultar con ids directos]
    API --> Resolver[Resolver contexto externo]
    Directo --> Radicacion[RADICACION por IdTipoTramite]
    Directo --> Workflow[WORKFLOW por IdTipoTramite]
    Directo --> Produccion[PRODUCCION por IdExpediente]
    Directo --> TRD[TRD_SERIE / TRD_SUBSERIE]
    Resolver --> WfDinamico[Workflow dat_adic_tar]
    Resolver --> Externo[Radicado externo]
    Resolver --> Sii[SII/cache]
    WfDinamico --> Tipologias[Tipologias tipo_doc_series]
    Externo --> Produccion
    Sii --> Produccion
    Produccion --> Tipologias
    TRD --> Tipologias
```

## Actores

- Cliente frontend o integracion autorizada.
- Controller de tipologias.
- Resolver de contexto.
- Repository de tipologias.
- Fuentes legacy controladas.
