# SCRUM-397 — Descubrimiento verificable

## Alcance inspeccionado

| Repositorio | Ruta | Símbolo existente relevante |
|---|---|---|
| `DocuArchi.Api` | `Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs` | `InstrumentosArchivisticosController`, `[ApiController]`, `[Authorize]`, ruta base `api/instrumentos-archivisticos`, `ResolveHttpStatus<T>` |
| `MiApp.Services` | `Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoQueryService.cs` | `IInstrumentoArchivisticoQueryService` |
| `MiApp.Services` | `Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoQueryService.cs` | `InstrumentoArchivisticoQueryService`, validación de ID, `GetByIdAsync`, fábrica de errores y mapeo TRD/TVD |
| `MiApp.Repository` | `Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRepository.cs` | `IInstrumentoArchivisticoRepository`, `InstrumentoArchivisticoRow` |
| `MiApp.Repository` | `Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRepository.cs` | `GetByIdAsync(int,string)`, `DapperCrudEngine`, `QueryOptions` y alias backend |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs` | `AddInstrumentosArchivisticos(IServiceCollection,IConfiguration)` |

## Fuente legacy

- Repositorio: `DocuArchiNet`.
- Archivo: `Gestion/ClassGaExpediente.vb`.
- Método: `Lista_ciclo_archivo_instrumento(ByVal id_tipo_instrumento As Integer, ByVal drop_list As DropDownList, ByRef update As UpdatePanel) As String`.
- Consulta: selecciona `Id_tipos_ciclo_archivo` y `Nombre_Tipo_ciclo_archivo` desde `ra_de_tipos_ciclos_archivo` con `estado_ciclo_archivo = id_tipo_instrumento`.
- La adición final de un elemento vacío pertenece al control visual legacy y no forma parte del contrato API.

## Esquema MySQL verificado

Consulta de solo lectura ejecutada el 2026-09-12:

| Columna | Tipo | Nulo | Clave | Default | Semántica verificable |
|---|---|---|---|---|---|
| `Id_tipos_ciclo_archivo` | `int(10) unsigned` | No | PK | autoincremental | Identificador del ciclo |
| `Nombre_Tipo_ciclo_archivo` | `varchar(60)` | No | única | No aplica | Nombre del ciclo |
| `estado_ciclo_archivo` | `int(10)` | No | No aplica | `1` | Entero comparado por el legacy con el tipo de instrumento |

Datos observados: `Archivo Gestión → 1`, `Archivo Central → 2`, `Archivo Histórico → 3`. Los instrumentos actuales presentan tipos `1` y `2`.

## Decisión de contrato

`CicloArchivoDto` tendrá cinco propiedades: `IdCiclo`, `NombreCiclo`, `IdInstrumento`, `IdTipoInstrumento` y `TipoInstrumento`. No tendrá `Activo`: no existe una fuente booleana y queda prohibido fabricar el valor mediante una constante o reinterpretar `estado_ciclo_archivo` como booleano.

## Impacto confirmado

- Implementación requerida: `MiApp.DTOs`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api` y coordinador `DocuArchiCore`.
- Sin cambio: `MiApp.Models`, `DocuArchiCore.Abstractions` y `DocuArchiCore.Web`.
