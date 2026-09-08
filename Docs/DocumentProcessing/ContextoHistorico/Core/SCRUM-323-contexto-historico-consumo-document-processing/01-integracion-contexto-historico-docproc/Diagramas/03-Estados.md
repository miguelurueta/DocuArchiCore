# Estados de operación y documento

```mermaid
stateDiagram-v2
    [*] --> SolicitudRecibida
    SolicitudRecibida --> Rechazada: claim, permiso o request inválido
    SolicitudRecibida --> Seleccionando: contrato válido
    Seleccionando --> Vacia: cero documentos
    Seleccionando --> Simulada: dryRun
    Seleccionando --> ProcesandoLote: candidatos únicos

    state ProcesandoLote {
      [*] --> Pendiente
      Pendiente --> DuplicadoOmitido: fuente física repetida
      Pendiente --> JobSolicitado: request válido
      Pendiente --> Fallido: origen o metadata inválida
      JobSolicitado --> Fallido: job rechazado
      JobSolicitado --> EsperandoProceso: accepted
      EsperandoProceso --> Listo: ready
      EsperandoProceso --> PendienteOCR: queued, processing o retry_pending
      EsperandoProceso --> PendienteOCR: low_quality, warning o dependencia
      EsperandoProceso --> NoSoportado: unsupported
      EsperandoProceso --> Fallido: cancelled, failed o desconocido
      DuplicadoOmitido --> [*]
      Listo --> [*]
      PendienteOCR --> [*]
      NoSoportado --> [*]
      Fallido --> [*]
    }

    ProcesandoLote --> Exitosa: failed = 0
    ProcesandoLote --> Parcial: failed mayor que 0
    ProcesandoLote --> Fallida: error global
    Rechazada --> [*]
    Vacia --> [*]
    Simulada --> [*]
    Exitosa --> [*]
    Parcial --> [*]
    Fallida --> [*]
```

## Normalización

| Estado DocProc | Estado histórico | Fragmentos | UI |
|---|---|---:|---|
| ready | ready | permitidos | Procesado |
| queued, processing, retry_pending | pending_ocr | no | Pendiente |
| low_quality, warning, pending_dependency | pending_ocr | no | Requiere procesamiento/revisión |
| unsupported | unsupported | no | No soportado |
| cancelled, failed, desconocido | failed | no | Fallido |
| duplicado previo | skipped_duplicate | no | Omitido |

## Invariantes

- Sólo ready admite fragmentos históricos vigentes.
- Un resultado no-ready elimina o evita fragmentos falsos.
- pending_ocr no es terminal funcionalmente.
- partial describe el lote, no sustituye estados individuales.
- empty y skipped_duplicate no son fallos de infraestructura.
- Toda salida conserva correlación sanitizada.
