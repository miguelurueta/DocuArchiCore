# Casos-De-Uso

Alcance de SCRUM-491. [Inventario real](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md).

```mermaid
flowchart TD
external_consumidor["Consumidor backend autenticado [external]"]
code_servicio["ResolucionDocumentoRadicacionService [code]"]
concept_tabla["UC-01 Tabla explícita [concept]"]
concept_identidad["UC-02 Identidad existente [concept]"]
concept_operativa["UC-03 Selección operativa [concept]"]
external_consumidor --> code_servicio
code_servicio --> concept_tabla
code_servicio --> concept_identidad
code_servicio --> concept_operativa
```
