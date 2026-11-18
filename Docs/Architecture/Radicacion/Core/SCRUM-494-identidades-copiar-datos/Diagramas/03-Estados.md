# SCRUM-494 — Estados

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md). Scope y referencias en documentation-local.json.

```mermaid
flowchart TD
code_servicio["ConsultaPreviaRadicadoActionService [code]"]
concept_entrada["Solicitud autenticada [concept]"]
concept_detalle["Detalle y destino preparados [concept]"]
concept_identidad["Origen acreditado y coherente [concept]"]
concept_copiar["Par acreditado listo para copiar [concept]"]
concept_sugerir["Texto como sugerencia sin referencia [concept]"]
concept_error["Error seguro sin éxito parcial [concept]"]
concept_cancelada["Cancelación propagada [concept]"]
code_servicio --> concept_entrada
concept_entrada --> concept_detalle
concept_detalle --> concept_identidad
concept_identidad --> concept_copiar
concept_identidad --> concept_sugerir
concept_entrada --> concept_error
concept_detalle --> concept_error
concept_identidad --> concept_error
concept_entrada --> concept_cancelada
concept_detalle --> concept_cancelada
concept_identidad --> concept_cancelada
```
