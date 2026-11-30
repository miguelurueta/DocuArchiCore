# Estados y decisiones — GET /api/document-processing/storage/intents/{intentId}

La lectura no cambia el estado durable y no concede acceso al texto. Ausencia o scope ajeno produce404. Un failed no garantiza recuperabilidad.

Representa estados/decisiones observables de esta solicitud. Una lectura no ejecuta las transiciones durables del recurso que consulta.

[Contrato individual](../../05-GET-Intencion.md) · [Índice local](README.md).

```mermaid
flowchart TD
  concept_Recibida["IntentId recibido [concept]"]
  concept_Autorizada["Actor y scope acreditados [concept]"]
  concept_Leida["Intencion consultada en scope [concept]"]
  concept_Gabinete["Gabinete del registro acreditado [concept]"]
  concept_Devuelta["HTTP200 resumen seguro [concept]"]
  concept_Ausente["HTTP404 no disponible [concept]"]
  concept_Rechazada["HTTP400 o403 o500 [concept]"]
  concept_Recibida -->|Permiso administrativo| concept_Autorizada
  concept_Autorizada -->|ID positivo| concept_Leida
  concept_Leida -->|Registro presente| concept_Gabinete
  concept_Gabinete -->|Proyeccion sin snapshots| concept_Devuelta
  concept_Leida -->|No hay fila en scope| concept_Ausente
  concept_Recibida -->|ID invalido o sesion no acreditada| concept_Rechazada
  concept_Leida -->|Fallo DB| concept_Rechazada
```

## Interpretación y límites

Las revisiones, leases y condiciones del recurso se acreditan en el caso de uso/persistencia. Flechas no autorizan saltos de estado ni reinicio de contadores.

401 puede ocurrir antes del action; otros rechazos y500 se proyectan por catálogo/filtro. El gráfico prioriza decisiones de negocio y no enumera todos los fallos posibles. Contrato y E2E-05 conservan alternativas/pruebas completas.
