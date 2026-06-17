# Casos De Uso Provider RADICACION

Este diagrama muestra los casos de uso del provider `RADICACION` desde el punto de vista de arquitectura. El actor directo no es el usuario final, sino el flujo Cabinet Index que invoca el provider durante almacenamiento.

```mermaid
flowchart LR
    Actor[CabinetIndexResolutionPoint] --> UC0((Construir StorageCabinetIndexResolution))

    UC0 --> UC1((Validar contexto RADICACION))
    UC0 --> UC2((Resolver campos plantilla/radicado))
    UC0 --> UC3((Ubicar expediente))
    UC0 --> UC4((Construir campos efectivos del provider))
    UC0 --> UC5((Construir expediente estructurado))
    UC0 --> UC6((Emitir trazabilidad y warnings))

    UC3 --> UCA((Usar expediente explicito))
    UC3 --> UCB((Resolver radicado interno por plantilla))
    UC3 --> UCC((Resolver proveedor externo))
    UC3 --> UCD((Resolver relacion workflow))
    UC3 --> UCE((Resolver documento origen))

    Front[Frontend / Integracion] --> UC7((Enviar seed RADICACION))
    Front --> UC8((Enviar TRD tipo documental))
    Front --> UC9((Enviar payload proveedor externo))
    Front --> UC10((Enviar IdRespuestaRadicado si debe crear anexo))

    Legacy[(Fuentes legacy RADICACION)] --> UC2
    Legacy --> UCB
    Legacy --> UCC
    Legacy --> UCD
    Legacy --> UCE

    Expediente[(expediente_archivo)] --> UCA
    Expediente --> UCB
    Expediente --> UCC
    Expediente --> UCD
    Expediente --> UCE
```

## Actores

| Actor | Rol |
|---|---|
| `CabinetIndexResolutionPoint` | Actor tecnico que invoca el provider y consume `StorageCabinetIndexResolution`. |
| Frontend / Integracion | Provee `CabinetIndexSeed`, TRD, radicado y payload especializado cuando aplica. |
| Fuentes legacy RADICACION | Tablas legacy usadas para plantilla, radicado, workflow, proveedor externo o documento origen. |
| `expediente_archivo` | Fuente canonica de estructura de expediente y TRD heredable. |

## Casos De Uso Principales

| Caso de uso | Objetivo | Resultado |
|---|---|---|
| Construir `StorageCabinetIndexResolution` | Entregar al motor Cabinet Index una resolucion estandar. | `Fields`, `ResolvedExpediente`, `SourceTrace`, `Warnings`. |
| Validar contexto RADICACION | Evitar ejecucion con contrato interno incompleto. | Error controlado o continuidad. |
| Resolver campos plantilla/radicado | Obtener campos legacy del gabinete destino y fallback `ENLASE`/radicado. | Diccionario de campos indexables con fuente. |
| Ubicar expediente | Encontrar expediente sin obligar al frontend a enviarlo. | `idExpediente` y estructura heredable. |
| Construir campos efectivos del provider | Materializar campos TRD, heredados y tipo documental frontend. | Lista de `StorageCabinetIndexField`. |
| Construir expediente estructurado | Propagar expediente al storage context como estructura, no solo como campo dinamico. | `StorageExpedienteInputModel`. |
| Emitir trazabilidad y warnings | Permitir diagnostico E2E y soporte. | Logs `provider start`, `source resolved`, `provider built`. |

## Escenarios Arquitectonicos

| Escenario | Entrada minima | Estrategia esperada | Observacion |
|---|---|---|---|
| Expediente explicito | `Expediente.IdExpediente` | `explicit_expediente` | Se usa cuando el frontend/integracion ya conoce el expediente. |
| Radicado interno | `Inventario.Radicado` | `internal_radicado_plantilla` | Caso CORRESPO interno validado por E2E. |
| Radicado externo/SII | `Payload.ProveedorExterno`, `RadicadoExterno` o `MatriculaSII` | `provider_specific_external` | Caso ESAL validado por E2E. |
| Workflow | `Workflow.IdTareaWorkflow` + `Workflow.IdRutaWorkflow` | `workflow_relation` | Fallback cuando la relacion viene por flujo. |
| Documento origen | `AnexoRespuesta.IdRespuestaRadicado`, workflow o payload origen | `documento_origen_gabinete` | Replica el patron legacy de documento vinculante. |
| Sin expediente pero con campos legacy | `Inventario.Radicado` con plantilla parcial | Resultado legacy parcial | Puede llenar `ENLASE`/radicado y emitir warnings. |

## Reglas De Extension

- Nuevas integraciones externas deben entrar como extension de `ProviderSpecificExternalStrategy` o subestrategia equivalente.
- No se deben agregar reglas de proveedor externo en almacenamiento base.
- No se deben agregar campos comunes duplicados en `CabinetIndexSeed.Payload`.
- Toda nueva estrategia debe dejar `strategyName`, `sourceName` y evidencia E2E en BD.
