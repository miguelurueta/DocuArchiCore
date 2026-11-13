# Estados

Alcance de SCRUM-491. [Inventario real](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md).

```mermaid
flowchart TD
code_servicio["ResolucionDocumentoRadicacionService [code]"]
concept_entrada["Entrada recibida [concept]"]
concept_validado["Contexto validado [concept]"]
concept_correcto["Identidad o tabla resuelta [concept]"]
concept_rechazo["Rechazo tipado [concept]"]
concept_tecnico["Fallo técnico seguro [concept]"]
concept_cancelado["Cancelación propagada [concept]"]
code_servicio --> concept_entrada
concept_entrada --> concept_validado
concept_entrada --> concept_rechazo
concept_validado --> concept_correcto
concept_validado --> concept_rechazo
concept_validado --> concept_tecnico
concept_entrada --> concept_cancelado
concept_validado --> concept_cancelado
```
