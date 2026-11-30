# Estados y decisiones — POST /api/document-processing/storage/backfills

Comando y backfill comparten sesión/commit. El checkpoint pertenece al backfill previo. HTTP no recorre documentos ni crea jobs; gates/política pueden conservar paused.

El grafo termina en la aceptación HTTP. Ejecución posterior del worker, checkpoints y resultado final se observan con GET operation; no se ejecutan en este POST.

[Contrato individual](../../07-POST-Backfill.md) · [Índice local](README.md).

```mermaid
flowchart TD
  concept_Recibida["Gabinete lote y clave recibidos [concept]"]
  concept_Autorizada["Actor gabinete y scope acreditados [concept]"]
  concept_Replay["Resolver clave y payload [concept]"]
  concept_Registrando["Comando y backfill en misma transaccion [concept]"]
  concept_Pendiente["HTTP202 backfill pending [concept]"]
  concept_Pausada["HTTP202 backfill paused [concept]"]
  concept_Conflicto["HTTP409 payload distinto [concept]"]
  concept_Fallo["Rechazo sin alta parcial [concept]"]
  concept_Recibida -->|Lote1 a100 y permiso| concept_Autorizada
  concept_Autorizada -->|Identidad canonica| concept_Replay
  concept_Replay -->|Comando nuevo| concept_Registrando
  concept_Replay -->|Replay original pending| concept_Pendiente
  concept_Replay -->|Replay original paused| concept_Pausada
  concept_Replay -->|Payload no equivalente| concept_Conflicto
  concept_Registrando -->|Gates y politica permiten trabajo| concept_Pendiente
  concept_Registrando -->|Gate apagado o pausa efectiva| concept_Pausada
  concept_Registrando -->|Rollback conjunto| concept_Fallo
```

## Interpretación y límites

Las revisiones, leases y condiciones del recurso se acreditan en el caso de uso/persistencia. Flechas no autorizan saltos de estado ni reinicio de contadores.

401 puede ocurrir antes del action; otros rechazos y500 se proyectan por catálogo/filtro. El gráfico prioriza decisiones de negocio y no enumera todos los fallos posibles. Contrato y E2E-07 conservan alternativas/pruebas completas.
