# Estados y decisiones — POST /api/document-processing/storage/intents/{intentId}/retry

Replay equivalente precede nueva comprobación física. Para comando nuevo se exige última intención fallida recuperable, versión actual y lease/revisión compatibles. Conserva jobIDs/snapshots; el worker consume retry_requested.

El grafo termina en la aceptación HTTP. Ejecución posterior del worker, checkpoints y resultado final se observan con GET operation; no se ejecutan en este POST.

[Contrato individual](../../06-POST-Reintento.md) · [Índice local](README.md).

```mermaid
flowchart TD
  concept_Recibida["Revision y clave de retry [concept]"]
  concept_Autorizada["Actor y objetivo del scope [concept]"]
  concept_Replay["Comparar clave y payload canonicos [concept]"]
  concept_Verificada["Version fisica vigente [concept]"]
  concept_Atomica["CAS lease y retry_requested atomicos [concept]"]
  concept_Aceptada["HTTP202 accepted o paused [concept]"]
  concept_Conflicto["HTTP409 payload estado revision o version [concept]"]
  concept_Fallo["Rechazo controlado sin aceptar a medias [concept]"]
  concept_Recibida -->|Permiso y contrato| concept_Autorizada
  concept_Autorizada -->|Identidad acreditada| concept_Replay
  concept_Replay -->|Replay equivalente conserva operacion| concept_Aceptada
  concept_Replay -->|Payload distinto| concept_Conflicto
  concept_Replay -->|No existe comando previo| concept_Verificada
  concept_Verificada -->|Vigencia acreditada| concept_Atomica
  concept_Verificada -->|Fisico no vigente| concept_Conflicto
  concept_Atomica -->|Commit de comando y transicion| concept_Aceptada
  concept_Atomica -->|CAS lease o estado incompatibles| concept_Conflicto
  concept_Atomica -->|Rollback por fallo de datos| concept_Fallo
```

## Interpretación y límites

Las revisiones, leases y condiciones del recurso se acreditan en el caso de uso/persistencia. Flechas no autorizan saltos de estado ni reinicio de contadores.

401 puede ocurrir antes del action; otros rechazos y500 se proyectan por catálogo/filtro. El gráfico prioriza decisiones de negocio y no enumera todos los fallos posibles. Contrato y E2E-06 conservan alternativas/pruebas completas.
