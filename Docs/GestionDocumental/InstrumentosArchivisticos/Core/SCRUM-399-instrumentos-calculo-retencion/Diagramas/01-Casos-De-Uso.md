# Casos de uso

Convención: `CODE:` tipo compilado; `EXT:` actor externo; `CONCEPT:` concepto no resoluble contra código.

```mermaid
flowchart LR
    CLIENT[EXT Cliente JWT] --> CTRL[CODE InstrumentosArchivisticosController]
    INTERNAL[EXT Componente backend] --> SVC[CODE IInstrumentoArchivisticoRetencionService]
    CTRL --> SVC
    SVC --> REPO[CODE IInstrumentoArchivisticoRetencionRepository]
    REPO --> DB[EXT MySQL]
    SVC --> RESULT[CONCEPT AppResponses]
```

UC-01: cliente autenticado consulta retención. UC-02: un componente interno puede invocar el servicio con contexto confiable; no existe un llamador de creación de expediente verificado.
