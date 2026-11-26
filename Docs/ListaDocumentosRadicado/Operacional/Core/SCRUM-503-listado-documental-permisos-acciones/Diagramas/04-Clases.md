# Puertos y resolutores del listado

Alcance: lectura/contexto y presentación del menú. Las validaciones de negocio y ejecución pertenecen a cada módulo. [Inventario](../19-Inventario-Tecnico.md), [casos](../20-Casos-De-Uso.md) y [evidencia runtime aislada](../Evidencias/025-resolutores-referencias-pruebas.json).

```mermaid
classDiagram
  class code_ProduccionListadoContextResolver["ProduccionListadoContextResolver [code]"]
  class code_DocuarchiListadoContextResolver["DocuarchiListadoContextResolver [code]"]
  class code_MigracionListadoContextResolver["MigracionListadoContextResolver [code]"]
  class code_IContextoDocumentalResolver["IContextoDocumentalResolver [code]"]
  class code_ReferenciasContextoListadoRepository["ReferenciasContextoListadoRepository [code]"]
  class code_IReferenciasContextoListadoRepository["IReferenciasContextoListadoRepository [code]"]
  class code_ListaDocumentosRadicadosRepository["ListaDocumentosRadicadosRepository [code]"]
  class code_IListaDocumentosRadicadosRepository["IListaDocumentosRadicadosRepository [code]"]
  code_ProduccionListadoContextResolver ..|> code_IContextoDocumentalResolver
  code_DocuarchiListadoContextResolver ..|> code_IContextoDocumentalResolver
  code_MigracionListadoContextResolver ..|> code_IContextoDocumentalResolver
  code_ReferenciasContextoListadoRepository ..|> code_IReferenciasContextoListadoRepository
  code_ListaDocumentosRadicadosRepository ..|> code_IListaDocumentosRadicadosRepository
  code_ProduccionListadoContextResolver --> code_IReferenciasContextoListadoRepository
  code_DocuarchiListadoContextResolver --> code_IReferenciasContextoListadoRepository
  code_MigracionListadoContextResolver --> code_IReferenciasContextoListadoRepository
```

| Nodo | Repo | Ruta | Tipo o motivo |
|---|---|---|---|
| code_ProduccionListadoContextResolver | MiApp.Services | Service/GestorDocumental/ContextoDocumental/ResolutoresListadoModulos.cs | MiApp.Services.Service.GestorDocumental.ContextoDocumental.ProduccionListadoContextResolver |
| code_DocuarchiListadoContextResolver | MiApp.Services | Service/GestorDocumental/ContextoDocumental/ResolutoresListadoModulos.cs | MiApp.Services.Service.GestorDocumental.ContextoDocumental.DocuarchiListadoContextResolver |
| code_MigracionListadoContextResolver | MiApp.Services | Service/GestorDocumental/ContextoDocumental/ResolutoresListadoModulos.cs | MiApp.Services.Service.GestorDocumental.ContextoDocumental.MigracionListadoContextResolver |
| code_IContextoDocumentalResolver | MiApp.Services | Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs | MiApp.Services.Service.GestorDocumental.ContextoDocumental.IContextoDocumentalResolver |
| code_ReferenciasContextoListadoRepository | MiApp.Repository | Repositorio/GestorDocumental/ContextoDocumental/ReferenciasContextoListadoRepository.cs | MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ReferenciasContextoListadoRepository |
| code_IReferenciasContextoListadoRepository | MiApp.Repository | Repositorio/GestorDocumental/ContextoDocumental/ReferenciasContextoListadoRepository.cs | MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.IReferenciasContextoListadoRepository |
| code_ListaDocumentosRadicadosRepository | MiApp.Repository | Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs | MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosRepository |
| code_IListaDocumentosRadicadosRepository | MiApp.Repository | Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs | MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados.IListaDocumentosRadicadosRepository |
