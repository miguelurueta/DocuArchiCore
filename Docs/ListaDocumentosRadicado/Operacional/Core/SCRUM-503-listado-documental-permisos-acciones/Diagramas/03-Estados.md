# Etapas de la petición de lectura

Alcance: lectura/contexto y presentación del menú. Las validaciones de negocio y ejecución pertenecen a cada módulo. [Inventario](../19-Inventario-Tecnico.md), [casos](../20-Casos-De-Uso.md) y [evidencia runtime aislada](../Evidencias/025-resolutores-referencias-pruebas.json).

```mermaid
flowchart TD
  code_Servicio["ListaDocumentosRadicadosOperacionalService [code]"]
  concept_Validar["validate [concept]"]
  concept_Contexto["context [concept]"]
  concept_Filas["read-rows [concept]"]
  concept_Total["read-total si hay paginación [concept]"]
  concept_Fin["Respuesta con datos y menú [concept]"]
  concept_Error["Rechazo o error compatible y seguro [concept]"]
  code_Servicio --> concept_Validar
  concept_Validar --> concept_Contexto
  concept_Contexto --> concept_Filas
  concept_Filas --> concept_Total
  concept_Total --> concept_Fin
  concept_Validar --> concept_Error
  concept_Contexto --> concept_Error
  concept_Filas --> concept_Error
  concept_Total --> concept_Error
```

| Nodo | Repo | Ruta | Tipo o motivo |
|---|---|---|---|
| code_Servicio | MiApp.Services | Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosOperacionalService.cs | MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosOperacionalService |
| concept_Validar | No aplica | No aplica | Estado/concepto del recorrido de lectura descrito por el código, sin tipo persistido propio; no oculta un componente de código. |
| concept_Contexto | No aplica | No aplica | Estado/concepto del recorrido de lectura descrito por el código, sin tipo persistido propio; no oculta un componente de código. |
| concept_Filas | No aplica | No aplica | Estado/concepto del recorrido de lectura descrito por el código, sin tipo persistido propio; no oculta un componente de código. |
| concept_Total | No aplica | No aplica | Estado/concepto del recorrido de lectura descrito por el código, sin tipo persistido propio; no oculta un componente de código. |
| concept_Fin | No aplica | No aplica | Estado/concepto del recorrido de lectura descrito por el código, sin tipo persistido propio; no oculta un componente de código. |
| concept_Error | No aplica | No aplica | Estado/concepto del recorrido de lectura descrito por el código, sin tipo persistido propio; no oculta un componente de código. |
