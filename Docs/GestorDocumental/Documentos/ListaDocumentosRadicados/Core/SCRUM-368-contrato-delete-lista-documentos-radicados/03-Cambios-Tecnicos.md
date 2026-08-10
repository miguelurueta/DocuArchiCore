# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
| --- | --- | --- | --- | --- | --- | --- |
| `MiApp.DTOs` | `DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosDtos.cs` | DTO | Recibir `SourceModule` explícito del frontend. | Body de query. | Propiedad serializable. | Compatible. |
| `MiApp.Services` | `Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs` | Service | Normalizar origen, mapear metadata y acción. | Filas, gabinete, `SourceModule`. | Tabla Dynamic UI segura. | Funcional. |
| `DocuArchi.Api` | `Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadoController.cs` | Controller | Mantener frontera HTTP y sanitizar excepciones. | Claims y request. | `AppResponses<T>` seguro. | Contrato existente. |
| `MiApp.Repository` | `Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs` | Repository | Proveer el `ID` de almacenamiento existente. | Query actual. | `ID`. | Sin cambio: Dapper y SQL existentes. |
| `DocuArchi.Api` | Registro existente | DI | No se agrega dependencia ni registro. | N/A. | N/A. | Sin cambio. |

## Detalle

- Se agrega `SourceModule` al body de `query`.
- El Service usa `DeleteSourceModuleCatalog.TryNormalize` antes de exponer el origen.
- Cada fila conserva `Meta.DocumentId` y agrega `Meta.IdAlmacen`, `Meta.NombreGabinete`, `Meta.SourceModule` y `Meta.CanDelete`.
- `ID_ALMACEN` y `SOURCE_MODULE` permiten que el adaptador Dynamic UI construya DELETE sin usar ambiguamente `DocumentId`.
- Con origen válido, `eliminar_item` es `client_event` y declara ruta, método, parámetro de ruta y parámetros query del DELETE existente.
- Sin origen válido no se publica `eliminar_item`; la consulta no falla.
- `POST .../action` devuelve validación para `eliminar_item` y nunca informa `Operation=deleted` ficticio.
- Errores inesperados del Controller y Service incluyen código, mensaje para usuario y `requestId`, sin `ex.Message` crudo.
