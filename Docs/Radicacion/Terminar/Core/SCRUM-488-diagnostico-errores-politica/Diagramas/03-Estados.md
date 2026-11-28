# SCRUM-488 — 03-Estados

Convención: [code] símbolo C# real; [external] actor externo; [concept] condición o resultado, sin ocultar componentes.

```mermaid
flowchart TD
concept_validacion["Bandera claims e identidad [concept]"]
concept_lectura["Lectura autorizada y configuración [concept]"]
concept_workflow["Preparación Workflow si corresponde [concept]"]
concept_error["Rechazo con causa segura [concept]"]
concept_exito["Política declarativa completa [concept]"]
concept_validacion --> concept_lectura
concept_validacion --> concept_error
concept_lectura --> concept_workflow
concept_lectura --> concept_exito
concept_lectura --> concept_error
concept_workflow --> concept_error
concept_workflow --> concept_exito
```
