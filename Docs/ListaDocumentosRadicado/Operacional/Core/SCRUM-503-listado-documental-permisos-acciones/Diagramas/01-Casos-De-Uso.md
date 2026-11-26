# Casos de uso del listado

Alcance: lectura/contexto y presentación del menú. Las validaciones de negocio y ejecución pertenecen a cada módulo. [Inventario](../19-Inventario-Tecnico.md), [casos](../20-Casos-De-Uso.md) y [evidencia runtime aislada](../Evidencias/025-resolutores-referencias-pruebas.json).

```mermaid
flowchart TD
  external_Cliente["Cliente autenticado [external]"]
  code_Op["ListaDocumentosRadicadosOperacionalController [code]"]
  code_Consulta["ListaDocumentosRadicadoController [code]"]
  code_Servicio["ListaDocumentosRadicadosOperacionalService [code]"]
  concept_Menu["Datos y menú acordado [concept]"]
  external_Modulo["Módulo de la opción seleccionada [external]"]
  external_Cliente --> code_Op
  external_Cliente --> code_Consulta
  code_Op --> code_Servicio
  code_Servicio --> concept_Menu
  concept_Menu --> external_Cliente
  external_Cliente -. Selección posterior e integración FE separada .-> external_Modulo
```

| Nodo | Repo | Ruta | Tipo o motivo |
|---|---|---|---|
| external_Cliente | No aplica | No aplica | Actor fuera de los archivos productivos documentados; interacción HTTP o módulo destino separado. |
| code_Op | DocuArchi.Api | Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacionalController.cs | DocuArchi.Api.Controllers.GestorDocumental.Documentos.ListaDocumentosRadicadosOperacionalController |
| code_Consulta | DocuArchi.Api | Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadoController.cs | DocuArchi.Api.Controllers.GestorDocumental.Documentos.ListaDocumentosRadicadoController |
| code_Servicio | MiApp.Services | Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosOperacionalService.cs | MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosOperacionalService |
| concept_Menu | No aplica | No aplica | Estado/concepto del recorrido de lectura descrito por el código, sin tipo persistido propio; no oculta un componente de código. |
| external_Modulo | No aplica | No aplica | Actor fuera de los archivos productivos documentados; interacción HTTP o módulo destino separado. |
