# Estados y decisiones — GET /api/document-processing/storage/operations/{operationId}

Es una proyección de lectura: retry usa estado de intención, backfill su estado persistido. Resume privado no es recurso público. Checkpoint opaco es informativo, no entrada de reanudación.

Representa estados/decisiones observables de esta solicitud. Una lectura no ejecuta las transiciones durables del recurso que consulta.

[Contrato individual](../../08-GET-Operacion.md) · [Índice local](README.md).

```mermaid
flowchart TD
  concept_Recibida["OperationId original recibido [concept]"]
  concept_Autorizada["Actor y scope acreditados [concept]"]
  concept_Original["Comando publico retry o backfill [concept]"]
  concept_Intencion["Retry lee intencion actual [concept]"]
  concept_Backfill["Backfill lee checkpoint y contadores [concept]"]
  concept_Proyectada["Estado publico calculado sin escritura [concept]"]
  concept_Devuelta["HTTP200 DTO de operacion [concept]"]
  concept_Ausente["HTTP404 no disponible o resume privado [concept]"]
  concept_Aceptada["status accepted observado [concept]"]
  concept_Ejecutando["status running observado [concept]"]
  concept_Pausada["status paused observado [concept]"]
  concept_Completada["status completed observado [concept]"]
  concept_Fallida["status failed observado [concept]"]
  concept_Cancelada["status cancelled observado [concept]"]
  concept_Recibida -->|JWT y permiso| concept_Autorizada
  concept_Autorizada -->|Consultar registro por operationId| concept_Original
  concept_Original -->|Kind retry| concept_Intencion
  concept_Original -->|Kind backfill| concept_Backfill
  concept_Backfill -->|Conservar estado persistido incluido pending| concept_Proyectada
  concept_Proyectada -->|Misma identidad publica| concept_Devuelta
  concept_Original -->|Ausente o kind no publico| concept_Ausente
  concept_Intencion -->|waiting_physical_confirmation o ready| concept_Aceptada
  concept_Aceptada -->|Solo lectura sin cambiar intencion| concept_Proyectada
  concept_Intencion -->|dispatched| concept_Ejecutando
  concept_Ejecutando -->|Solo lectura sin cambiar intencion| concept_Proyectada
  concept_Intencion -->|paused| concept_Pausada
  concept_Pausada -->|Solo lectura sin cambiar intencion| concept_Proyectada
  concept_Intencion -->|completed| concept_Completada
  concept_Completada -->|Solo lectura sin cambiar intencion| concept_Proyectada
  concept_Intencion -->|failed| concept_Fallida
  concept_Fallida -->|Solo lectura sin cambiar intencion| concept_Proyectada
  concept_Intencion -->|cancelled u obsolete| concept_Cancelada
  concept_Cancelada -->|Solo lectura sin cambiar intencion| concept_Proyectada
```

## Interpretación y límites

Retry: completed→completed, failed→failed, paused→paused, dispatched→running, cancelled/obsolete→cancelled, resto→accepted. Backfill conserva su estado real, incluido pending. No interpretar esta lectura como máquina que cambia esos estados.

401 puede ocurrir antes del action; otros rechazos y500 se proyectan por catálogo/filtro. El gráfico prioriza decisiones de negocio y no enumera todos los fallos posibles. Contrato y E2E-08 conservan alternativas/pruebas completas.
