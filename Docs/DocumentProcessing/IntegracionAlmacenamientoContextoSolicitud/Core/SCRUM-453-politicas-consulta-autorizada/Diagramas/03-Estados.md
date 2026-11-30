# Estados de operación durable

El GET operation proyecta el recurso subyacente, no una máquina nueva ni todos los status del comando. Retry proyecta intención: completed→completed, failed→failed, paused→paused, dispatched→running, cancelled/obsolete→cancelled y resto→accepted. Backfill usa su status persistido, que también puede ser pending; no confundir pending de backfill con accepted de retry. El diagrama representa transiciones agregadas observables, no autoriza saltos de estado ni omite CAS/lease.

```mermaid
flowchart LR
  code_Admin["StorageProcessingAdministrationService [code]"]
  concept_Aceptada["accepted [concept]"]
  concept_Pausada["paused [concept]"]
  concept_Ejecutando["running [concept]"]
  concept_Terminada["completed [concept]"]
  concept_Fallida["failed [concept]"]
  concept_Cancelada["cancelled [concept]"]
  code_Admin -->|Registro atomico| concept_Aceptada
  code_Admin -->|Gate o politica impide despacho| concept_Pausada
  concept_Pausada -->|Resume con CAS lease y gates validos| concept_Aceptada
  concept_Aceptada -->|Worker existente toma y despacha| concept_Ejecutando
  concept_Ejecutando -->|Resultado completo| concept_Terminada
  concept_Ejecutando -->|Fallo durable| concept_Fallida
  concept_Ejecutando -->|Worker observa pausa en frontera durable| concept_Pausada
  concept_Ejecutando -->|Recurso cancelado u obsoleto| concept_Cancelada
  concept_Fallida -->|Retry recuperable version vigente y revision actual| concept_Aceptada
```

## Disponibilidad textual (otra dimensión)

Sin intención: pending si política habilitada, excluded si deshabilitada. Intención waiting_physical_confirmation/manifiesto ausente: pending (failed si corresponde). Cancelled/obsolete o físico sustituido: obsolete sin fragmentos. Artefactos/jobs observados: processing/pending/ready/partial/failed/unsupported conforme agregación documentada en05. Una lectura fallida puede responder200 con diagnostics; no cambia el estado durable durante GET.

Pausa no promete interrumpir un proveedor en curso. Resume puede mantener paused. Estado completed de una operación no sustituye permiso ni frescura al leer texto.
