# Estados Provider RADICACION

Este diagrama modela los estados funcionales y tecnicos del provider durante la resolucion. Sirve para revisar errores, observabilidad y puntos de salida.

```mermaid
stateDiagram-v2
    [*] --> ContextoRecibido

    ContextoRecibido --> ContextoInvalido: Faltan RequestId, DbAlias, gabinete, policy o TRD
    ContextoRecibido --> ContextoValido: Contexto minimo correcto

    ContextoInvalido --> FallaValidacion: CABIDX_* / StorageValidationException

    ContextoValido --> CamposLegacyConsultados: Leer plantilla/radicado
    CamposLegacyConsultados --> EstrategiasEvaluando: Crear strategy context

    EstrategiasEvaluando --> EstrategiaNoAplicable: CanResolve=false
    EstrategiaNoAplicable --> EstrategiasEvaluando: Continuar siguiente prioridad

    EstrategiasEvaluando --> ExpedienteExplicito: explicit_expediente
    EstrategiasEvaluando --> RadicadoInterno: internal_radicado_plantilla
    EstrategiasEvaluando --> ExternoProveedor: provider_specific_external
    EstrategiasEvaluando --> WorkflowRelacion: workflow_relation
    EstrategiasEvaluando --> DocumentoOrigen: documento_origen_gabinete

    ExpedienteExplicito --> FuenteEncontrada: expediente_archivo found
    RadicadoInterno --> FuenteEncontrada: expediente por plantilla/radicado
    ExternoProveedor --> FuenteEncontrada: expediente por proveedor externo
    WorkflowRelacion --> FuenteEncontrada: expediente por workflow
    DocumentoOrigen --> FuenteEncontrada: expediente por indice origen

    ExpedienteExplicito --> EstrategiasEvaluando: null/not found
    RadicadoInterno --> EstrategiasEvaluando: null/not found
    ExternoProveedor --> EstrategiasEvaluando: null/not found
    WorkflowRelacion --> EstrategiasEvaluando: null/not found
    DocumentoOrigen --> EstrategiasEvaluando: null/not found

    EstrategiasEvaluando --> SoloCamposLegacy: Ninguna estrategia found y hay campos legacy
    EstrategiasEvaluando --> FuenteNoEncontrada: Sin expediente ni campos legacy
    EstrategiasEvaluando --> FuenteInvalida: TechnicalError / InvalidInput / Ambiguous

    FuenteInvalida --> FallaValidacion
    FuenteNoEncontrada --> ResultadoConWarnings
    SoloCamposLegacy --> ResultadoFuente
    FuenteEncontrada --> ResultadoFuente

    ResultadoFuente --> ConstruyendoCampos: Merge fuente + legacy + warnings
    ResultadoConWarnings --> ConstruyendoCampos: warnings funcionales

    ConstruyendoCampos --> CamposInvalidos: Sin campos o falta tipo documental
    ConstruyendoCampos --> ResolucionConstruida: Fields + ResolvedExpediente + SourceTrace

    CamposInvalidos --> FallaValidacion
    ResolucionConstruida --> [*]
    FallaValidacion --> [*]
```

## Estados Principales

| Estado | Significado | Salida esperada |
|---|---|---|
| `ContextoRecibido` | El provider fue invocado por `CabinetIndexResolutionPoint`. | Validar contrato interno. |
| `ContextoValido` | Existen `RequestId`, `DefaultDbAlias`, gabinete, policy y TRD minimo. | Consultar fuentes RADICACION. |
| `CamposLegacyConsultados` | Se obtuvo fallback de radicado/ENLASE y posibles campos de plantilla. | Evaluar estrategias. |
| `EstrategiasEvaluando` | Se recorren estrategias por prioridad. | `Found`, continuar o error. |
| `FuenteEncontrada` | Alguna estrategia ubico expediente y estructura heredable. | Construir campos. |
| `SoloCamposLegacy` | No hay expediente, pero hay campos de plantilla/radicado utiles. | Construir resolucion parcial con warnings. |
| `FuenteNoEncontrada` | No hay expediente ni campos heredables suficientes. | Retornar warnings funcionales. |
| `FuenteInvalida` | Hubo error tecnico, input invalido o ambiguedad. | Fallar con validacion Cabinet Index. |
| `ConstruyendoCampos` | El provider materializa campos TRD, heredados y tipo documental frontend. | Validar campos generados. |
| `ResolucionConstruida` | Se retorna `StorageCabinetIndexResolution`. | Continuar a merge/metadata en resolution point. |
| `FallaValidacion` | Se detiene almacenamiento antes de persistir. | `StorageValidationException` con codigo `CABIDX_*`. |

## Invariantes

- `ID_TIPODOCUMENTO` y `TIPODOCUMENTO` deben existir al salir de `ConstruyendoCampos`.
- Un estado `TechnicalError`, `InvalidInput` o `Ambiguous` nunca debe persistir documento.
- `VISIBLE=0` no participa en estos estados; visibilidad se decide fuera del provider, en metadata UI/backend.
- Si se crea `ResolvedExpediente`, debe provenir de una fuente trazable (`sourceName`/`strategyName`).
