# Estados y decisiones — POST /api/document-processing/storage/operations/{operationId}/resume

Replay conserva identidad original. Resume nuevo acredita revisión/lease/estado; retry además versión física. Se registra comando privado junto a transición; puede seguir paused por gates/política.

El grafo termina en la aceptación HTTP. Ejecución posterior del worker, checkpoints y resultado final se observan con GET operation; no se ejecutan en este POST.

[Contrato individual](../../09-POST-Reanudar-Operacion.md) · [Índice local](README.md).

```mermaid
flowchart TD
  concept_Recibida["Operacion original revision y clave [concept]"]
  concept_Autorizada["Original del scope y gabinete [concept]"]
  concept_Replay["Comparar comando resume equivalente [concept]"]
  concept_Tipo["Elegir backfill o retry [concept]"]
  concept_Fisica["Retry acredita version fisica [concept]"]
  concept_Atomica["CAS lease y cambio con comando privado [concept]"]
  concept_Aceptada["HTTP202 identidad original y estado [concept]"]
  concept_Conflicto["HTTP409 no recuperable o revision [concept]"]
  concept_Fallo["Rechazo controlado sin reiniciar avance [concept]"]
  concept_Recibida -->|Permiso y contrato| concept_Autorizada
  concept_Autorizada -->|Original publico| concept_Replay
  concept_Replay -->|Replay equivalente| concept_Aceptada
  concept_Replay -->|Payload distinto| concept_Conflicto
  concept_Replay -->|Comando nuevo| concept_Tipo
  concept_Tipo -->|Original retry| concept_Fisica
  concept_Tipo -->|Original backfill| concept_Atomica
  concept_Fisica -->|Version vigente| concept_Atomica
  concept_Fisica -->|Version sustituida| concept_Conflicto
  concept_Atomica -->|Commit conserva checkpoint e identidad| concept_Aceptada
  concept_Atomica -->|Estado revision o lease no compatibles| concept_Conflicto
  concept_Atomica -->|Rollback conjunto| concept_Fallo
```

## Interpretación y límites

Las revisiones, leases y condiciones del recurso se acreditan en el caso de uso/persistencia. Flechas no autorizan saltos de estado ni reinicio de contadores.

401 puede ocurrir antes del action; otros rechazos y500 se proyectan por catálogo/filtro. El gráfico prioriza decisiones de negocio y no enumera todos los fallos posibles. Contrato y E2E-09 conservan alternativas/pruebas completas.
