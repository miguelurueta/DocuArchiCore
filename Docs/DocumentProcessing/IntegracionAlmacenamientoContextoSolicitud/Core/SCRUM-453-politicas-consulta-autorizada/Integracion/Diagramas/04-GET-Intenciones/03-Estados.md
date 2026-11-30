# Estados y decisiones — GET /api/document-processing/storage/intents

Total/página comparten scope y filtros. Orden ID descendente. Es estado de intención, no disponibilidad de texto ni permiso documental.

Representa estados/decisiones observables de esta solicitud. Una lectura no ejecuta las transiciones durables del recurso que consulta.

[Contrato individual](../../04-GET-Intenciones.md) · [Índice local](README.md).

```mermaid
flowchart TD
  concept_Recibida["Filtros y pagina recibidos [concept]"]
  concept_Autorizada["Scope y gabinete administrativos [concept]"]
  concept_Validada["Filtros y offset dentro de rango [concept]"]
  concept_Consultada["COUNT y filas con mismos filtros [concept]"]
  concept_ConDatos["HTTP200 items y total [concept]"]
  concept_Vacia["HTTP200 pagina vacia [concept]"]
  concept_Rechazada["HTTP400 o403 o404 o500 [concept]"]
  concept_Recibida -->|Permiso admin| concept_Autorizada
  concept_Autorizada -->|Gabinete canonico| concept_Validada
  concept_Validada -->|Valores parametrizados| concept_Consultada
  concept_Consultada -->|Pagina tiene filas| concept_ConDatos
  concept_Consultada -->|Sin filas o pagina fuera de rango| concept_Vacia
  concept_Validada -->|Offset o filtros invalidos| concept_Rechazada
  concept_Consultada -->|Error DB no se oculta como vacio| concept_Rechazada
```

## Interpretación y límites

Las revisiones, leases y condiciones del recurso se acreditan en el caso de uso/persistencia. Flechas no autorizan saltos de estado ni reinicio de contadores.

401 puede ocurrir antes del action; otros rechazos y500 se proyectan por catálogo/filtro. El gráfico prioriza decisiones de negocio y no enumera todos los fallos posibles. Contrato y E2E-04 conservan alternativas/pruebas completas.
