# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `MiApp.DTOs` | `DTOs/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoSerieDtos.cs` | DTO | Contrato de seis campos | No aplica | JSON | Público |
| `MiApp.Repository` | `Repositorio/GestorDocumental/InstrumentosArchivisticos/*` | Repository | Áreas autorizadas y listado parametrizado | IDs, áreas, alias | Filas internas | Persistencia |
| `MiApp.Services` | `Service/GestorDocumental/InstrumentosArchivisticos/*` | Service | Scope, autorización, mapping y errores | ID, alias, requestId | `AppResponses` | Aplicación |
| `DocuArchi.Api` | `Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs` | Controller | GET, Swagger y observabilidad | Route ID y JWT | HTTP | API |
| `DocuArchi.Api` | `Program.cs` | Swagger | Clasifica la ruta histórica en `gestor-documental` | RelativePath | Documento/tag | API |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs` | DI | Registros existentes reutilizados | Services/config | Services | Composición |
| `DocuArchiCore` | rutas SCRUM-396 | Tests/docs/E2E | Evidencia y validación | Código compilado/API/base | Reportes | Calidad |

## Controller

Acción autorizada, sin `areaId`, delega al Service y registra resultado.

## Service

Valida ID, obtiene policy, aplica anti-enumeración y mapea filas a DTO.

## Repository

Usa `IDapperCrudEngine` y `QueryOptions`; manager envía áreas nulas, restringido usa `IN @AuthorizedAreaIds` parametrizado.

## DTO

Expone ID/código/nombre de serie, instrumento, área anulable y seleccionabilidad.

## DI

La extensión modular ya registra repository, policy y query service como scoped; `ILogger<T>` lo resuelve ASP.NET Core.

## Persistencia

| Tabla | Campos usados por SCRUM-396 | Relación implementada |
|---|---|---|
| `ra_registro_instrumento_archivistico` | `id_instrumento`, `id_tipo_instrumento`, `registro_organigrama_ID_ORGANIGRAMA` | valida instrumento y organigrama |
| `registro_organigrama` | `ID_ORGANIGRAMA`, `ESTADO_ORGANIGRAMA` | selecciona el organigrama activo de menor ID |
| `remit_dest_interno` | `id_Remit_Dest_Int`, `Areas_Dep_Radicacion_id_Areas_Dep` | obtiene el área principal |
| `ra_area_departamento_permitida_usuario_gestion` | `remit_dest_interno_id_Remit_Dest_Int`, `AREA_ARCHIVO_ID_AREA` | obtiene áreas adicionales |
| `areas_depart_radicacion` | `Codigo_Area`, `Registro_Organigrama_Id_Organigrama` | restringe áreas al organigrama activo |
| `series_documentales` | `Id_Series`, `Consecutivo_serie`, `NOMBRE_SERIE`, `Ra_registro_instrumento_archivistico_id_instrumento`, `Areas_Depart_Radicacion_Codigo_Area`, `Estado_Publico_Serie` | lista series por instrumento y, para restringidos, por áreas |

Todas las entradas variables se transmiten por `QueryOptions.Filters` o `RawParameters`; el código no concatena valores aportados por el cliente. La ejecución E2E confirmó tablas y relaciones sobre la base local. El repositorio no contiene DDL suficiente para certificar claves, índices y restricciones físicas en otros ambientes.
