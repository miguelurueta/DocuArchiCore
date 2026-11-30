# Estados y decisiones — PUT /api/document-processing/storage/pause

No valida motor/perfil para permitir detener nuevas ejecuciones. Pausa base prevalece. Despausar no inicia backfill ni interrumpe por fuerza un proveedor en curso.

Representa estados/decisiones observables de esta solicitud. Una lectura no ejecuta las transiciones durables del recurso que consulta.

[Contrato individual](../../03-PUT-Pausa.md) · [Índice local](README.md).

```mermaid
flowchart TD
  concept_Recibida["Pausa explicita y revision [concept]"]
  concept_Validada["Actor y contrato validos [concept]"]
  concept_Conservada["Modo perfil y limites conservados [concept]"]
  concept_Guardando["CAS y auditoria de pausa [concept]"]
  concept_Confirmada["HTTP200 pausa confirmada [concept]"]
  concept_Conflicto["HTTP409 revision vencida [concept]"]
  concept_Rechazada["HTTP400 o403 o404 o500 [concept]"]
  concept_Recibida -->|paused presente incluso false| concept_Validada
  concept_Validada -->|Leer nivel actual| concept_Conservada
  concept_Conservada -->|Sin validar motor| concept_Guardando
  concept_Guardando -->|Commit| concept_Confirmada
  concept_Guardando -->|CAS perdido| concept_Conflicto
  concept_Recibida -->|Entrada o permiso invalidos| concept_Rechazada
  concept_Guardando -->|Fallo de persistencia| concept_Rechazada
```

## Interpretación y límites

Las revisiones, leases y condiciones del recurso se acreditan en el caso de uso/persistencia. Flechas no autorizan saltos de estado ni reinicio de contadores.

401 puede ocurrir antes del action; otros rechazos y500 se proyectan por catálogo/filtro. El gráfico prioriza decisiones de negocio y no enumera todos los fallos posibles. Contrato y E2E-03 conservan alternativas/pruebas completas.
