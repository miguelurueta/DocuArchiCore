# SCRUM-492 — Estados

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md). Diagrama del código local, sin declarar aceptación completa.

```mermaid
flowchart TD
code_query["ConsultaPreviaRadicadoQueryService [code]"]
concept_entrada["Solicitud recibida [concept]"]
concept_validada["Contexto y plantilla acreditados [concept]"]
concept_filtro["Filtros y columnas acreditados [concept]"]
concept_resultado["Filas y COUNT del mismo alcance [concept]"]
concept_rechazo["Validación o ausencia compatible [concept]"]
concept_fallo["Fallo técnico seguro [concept]"]
concept_cancelada["Cancelación propagada [concept]"]
code_query --> concept_entrada
concept_entrada --> concept_validada
concept_entrada --> concept_rechazo
concept_validada --> concept_filtro
concept_validada --> concept_fallo
concept_filtro --> concept_resultado
concept_filtro --> concept_rechazo
concept_filtro --> concept_fallo
concept_entrada --> concept_cancelada
concept_validada --> concept_cancelada
concept_filtro --> concept_cancelada
```
