# Estados y decisiones — GET /api/document-processing/storage/policy

Lectura sin cambios de configuración ni auditoría. Ausencia de fila permite revisión0. Perfil efectivo inválido produce QUERY_CONFIGURATION_INVALID, no una política habilitada ficticia.

Representa estados/decisiones observables de esta solicitud. Una lectura no ejecuta las transiciones durables del recurso que consulta.

[Contrato individual](../../01-GET-Politica.md) · [Índice local](README.md).

```mermaid
flowchart TD
  concept_Recibida["Peticion GET recibida [concept]"]
  concept_Autorizada["Actor administrativo y scope acreditados [concept]"]
  concept_Leida["Politica base y override leidos [concept]"]
  concept_Resuelta["Herencia y perfil efectivo resueltos [concept]"]
  concept_Devuelta["HTTP200 con revision [concept]"]
  concept_Rechazada["Rechazo403 o404 o500 [concept]"]
  concept_Recibida -->|JWT y permiso validos| concept_Autorizada
  concept_Autorizada -->|Nivel base o gabinete canonico| concept_Leida
  concept_Leida -->|Perfil y motor cuando habilitado| concept_Resuelta
  concept_Resuelta -->|DTO seguro| concept_Devuelta
  concept_Recibida -->|401 previo o entrada invalida| concept_Rechazada
  concept_Leida -->|Configuracion o datos no resolubles| concept_Rechazada
```

## Interpretación y límites

Las revisiones, leases y condiciones del recurso se acreditan en el caso de uso/persistencia. Flechas no autorizan saltos de estado ni reinicio de contadores.

401 puede ocurrir antes del action; otros rechazos y500 se proyectan por catálogo/filtro. El gráfico prioriza decisiones de negocio y no enumera todos los fallos posibles. Contrato y E2E-01 conservan alternativas/pruebas completas.
