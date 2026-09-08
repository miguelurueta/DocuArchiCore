# Casos de uso y fronteras

```mermaid
flowchart LR
    OP([Operador autorizado])
    UI[Frontend administrativo]
    JWT[JWT: usuario, alias, permiso operar]
    subgraph API[DocuArchi.Api]
      AUTH((Autorizar operación))
      RUN((Ejecutar extracción))
      STATUS((Consultar resultado))
    end
    subgraph CH[Contexto Histórico]
      SEL[Validar selección y límites]
      DED[Deduplicar gabinete + documento]
      EXT[Procesar lote]
      PERSIST[Persistir estado y metadata]
      IDX[(Índice histórico)]
      FRG[(Fragmentos)]
    end
    subgraph DP[Document Processing]
      FAC[Factory de request]
      ADP[Adapter]
      JOB[Crear y consultar job]
      MAP[Normalizar resultado]
      DPDB[(Jobs, eventos y artefactos)]
    end
    OP --> UI
    UI -->|Bearer + request| AUTH
    JWT --> AUTH
    AUTH --> RUN
    RUN --> SEL
    SEL -->|id, rango o stableSourceIds| IDX
    SEL --> DED --> EXT --> FAC --> ADP --> JOB
    JOB --> DPDB
    JOB --> MAP --> ADP --> EXT
    EXT --> PERSIST --> IDX
    PERSIST -->|sólo ready| FRG
    EXT --> STATUS -->|AppResponses, resumen, items| UI
```

## Catálogo

| ID | Caso | Precondición | Resultado |
|---|---|---|---|
| CU-01 | Seleccionar por respuesta | id válido | hasta 20 documentos |
| CU-02 | Seleccionar por rango | rango completo, ascendente y máximo 1000 | lote limitado |
| CU-03 | Seleccionar por fuentes | stableSourceIds emitidos por backend | prevalece sobre id/rango |
| CU-04 | Simular | dryRun=true | evaluación sin procesamiento persistente |
| CU-05 | Procesar | usuario y documento válidos | job DocProc y estado histórico |
| CU-06 | Reprocesar | force=true y reason | incluye documentos ready |
| CU-07 | Deduplicar | misma fuente física repetida | skipped_duplicate |
| CU-08 | Ejecutar OCR | proveedor permitido | ready, pending_ocr o failed |
| CU-09 | Manejar formato no soportado | respuesta unsupported | sin fragmentos falsos |
| CU-10 | Diagnosticar | requestId y operationId | correlación sin datos sensibles |

Fronteras: API autoriza; Contexto Histórico selecciona y persiste; Document Processing decide el procesador y administra jobs; frontend nunca consulta tablas ni jobs internos.
