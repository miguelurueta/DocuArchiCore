# SCRUM-495 — Estados

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md).

```mermaid
flowchart TD
code_servicio["BusquedaRadicadosService [code]"]
concept_entrada["Request autenticado [concept]"]
concept_validacion["Validación de solicitud y selección [concept]"]
concept_consulta["Consulta documental acotada [concept]"]
concept_exito["Éxito con página o vacío [concept]"]
concept_rechazo["Rechazo funcional/configuración [concept]"]
concept_fallo["Fallo seguro de consulta/dependencia [concept]"]
concept_cancelada["Cancelación propagada [concept]"]
code_servicio --> concept_entrada
concept_entrada --> concept_validacion
concept_validacion --> concept_consulta
concept_consulta --> concept_exito
concept_validacion --> concept_rechazo
concept_consulta --> concept_rechazo
concept_consulta --> concept_fallo
concept_validacion --> concept_cancelada
concept_consulta --> concept_cancelada
```
