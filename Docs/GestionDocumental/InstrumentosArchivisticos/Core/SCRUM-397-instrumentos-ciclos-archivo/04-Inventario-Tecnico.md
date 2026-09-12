# Inventario técnico

Repositorio indicado entre paréntesis. “Obligatorio” se deriva de tipos CLR no anulables y del parámetro de ruta.

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Endpoint (DocuArchi.Api) | `Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs` | `InstrumentosArchivisticosController` | `GET /api/instrumentos-archivisticos/{idInstrumento:int}/ciclos` / `ListCycles` | `idInstrumento:int`, obligatorio; `[Authorize]` | `Task<ActionResult<AppResponses<List<CicloArchivoDto>>>>`; 200/400/401/404/500 | Lista ciclos del tipo resuelto | `IInstrumentoArchivisticoCicloService`, `ICurrentUserService` |
| Interfaz (MiApp.Services) | `Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoCicloService.cs` | `IInstrumentoArchivisticoCicloService` | `ListCyclesAsync` | `idInstrumento:int`, `alias:string`, `requestId:string` | `Task<AppResponses<List<CicloArchivoDto>>>` | Contrato de aplicación | Repository |
| Servicio (MiApp.Services) | `Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoCicloService.cs` | `InstrumentoArchivisticoCicloService` | `ListCyclesAsync` | `idInstrumento:int`, `alias:string`, `requestId:string` | `Task<AppResponses<List<CicloArchivoDto>>>` | Valida, orquesta, mapea y sanitiza | `IInstrumentoArchivisticoCicloRepository` |
| Interfaz (MiApp.Repository) | `Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoCicloRepository.cs` | `IInstrumentoArchivisticoCicloRepository` | `GetInstrumentAsync` | `idInstrumento:int`, `defaultAlias:string` | `Task<InstrumentoArchivisticoCicloContextRow?>` | Resuelve existencia y tipo | No aplica |
| Interfaz (MiApp.Repository) | mismo archivo | `IInstrumentoArchivisticoCicloRepository` | `ListCyclesAsync` | `idTipoInstrumento:int`, `defaultAlias:string` | `Task<IReadOnlyList<InstrumentoArchivisticoCicloRow>>` | Lista ciclos por tipo | No aplica |
| Repositorio (MiApp.Repository) | `Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoCicloRepository.cs` | `InstrumentoArchivisticoCicloRepository` | `GetInstrumentAsync` | `idInstrumento:int`, `defaultAlias:string` | `Task<InstrumentoArchivisticoCicloContextRow?>` | Consulta instrumento con `QueryOptions` | `IDapperCrudEngine` |
| Repositorio (MiApp.Repository) | mismo archivo | `InstrumentoArchivisticoCicloRepository` | `ListCyclesAsync` | `idTipoInstrumento:int`, `defaultAlias:string` | `Task<IReadOnlyList<InstrumentoArchivisticoCicloRow>>` | Filtra `estado_ciclo_archivo` de forma parametrizada | `IDapperCrudEngine` |
| DTO (MiApp.DTOs) | `DTOs/GestorDocumental/InstrumentosArchivisticos/CicloArchivoDtos.cs` | `CicloArchivoDto` | `IdCiclo` | `int`, obligatorio | No aplica | JSON `idCiclo`; fuente `Id_tipos_ciclo_archivo` | No aplica |
| DTO (MiApp.DTOs) | mismo archivo | `CicloArchivoDto` | `NombreCiclo` | `string`, obligatorio; vacío si DB retorna null | No aplica | JSON `nombreCiclo`; fuente `Nombre_Tipo_ciclo_archivo` | No aplica |
| DTO (MiApp.DTOs) | mismo archivo | `CicloArchivoDto` | `IdInstrumento` | `int`, obligatorio | No aplica | Identificador resuelto | Context row |
| DTO (MiApp.DTOs) | mismo archivo | `CicloArchivoDto` | `IdTipoInstrumento` | `int`, obligatorio | No aplica | Tipo resuelto | Context row |
| DTO (MiApp.DTOs) | mismo archivo | `CicloArchivoDto` | `TipoInstrumento` | `string`, obligatorio | No aplica | `TRD`, `TVD` o `DESCONOCIDO` | Servicio |
| Row (MiApp.Repository) | `Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoCicloRepository.cs` | `InstrumentoArchivisticoCicloContextRow` | Propiedades | `IdInstrumento:int`, `IdTipoInstrumento:int` | No aplica | Proyección del instrumento | Repository |
| Row (MiApp.Repository) | mismo archivo | `InstrumentoArchivisticoCicloRow` | Propiedades | `IdCiclo:int`, `NombreCiclo:string?` | No aplica | Proyección de ciclo | Repository |

DI: `InstrumentosArchivisticosServiceCollectionExtensions.AddInstrumentosArchivisticos(IServiceCollection,IConfiguration)` registra las dos interfaces con sus implementaciones. El legado revisado es `Gestion/ClassGaExpediente.vb::Lista_ciclo_archivo_instrumento`; no forma parte del binario nuevo.
