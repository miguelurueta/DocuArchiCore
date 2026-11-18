# Convención de nombres — SCRUM-495

Estado: propuesta de planificación; estos nombres no acreditan archivos ni símbolos implementados. La implementación puede ajustar un nombre con justificación y actualizar inventario, tareas y evidencia correspondientes.

La norma [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) obliga a métodos nuevos o modificados con acción/objeto en español, Async y XML de métodos/interfaces/constructores reales. El validador v1 no acredita nombres de clases/interfaces/modelos/propiedades: la revisión adicional de este ticket es manual, con manifiesto independiente.

Evitar nombres vagos como ProcesarDatosAsync, ServicioGenerico, DatosModel, Helper o Manager. Reutilizar componentes existentes por su responsabilidad; no traducir símbolos históricos intactos. Conservar sufijos Service/Repository/Controller/Dto/Attribute por convención local de capas y framework, sin atribuirles semántica de dominio por sí solos.

| Repo | Carpeta | Tipo propuesto | Responsabilidad concreta |
|---|---|---|---|
| `MiApp.DTOs` | `DTOs/Radicacion/Radicados/Autocomplete` | `SolicitudSugerenciasRadicadosDto` | request público de búsqueda; idPlantilla/texto/tipo/limite |
| `MiApp.DTOs` | `DTOs/Radicacion/Radicados/Autocomplete` | `SugerenciaRadicadoDto` | identidad documental y contexto de un resultado; sin IDs del índice |
| `MiApp.DTOs` | `DTOs/Radicacion/Radicados/Autocomplete` | `ResultadoSugerenciasRadicadosDto` | colección items y hasMore |
| `MiApp.Models` | `Models/Radicacion/Radicados/Autocomplete` | `CriteriosBusquedaRadicados` | entrada interna validada de la lectura, no contrato SQL del cliente |
| `MiApp.Models` | `Models/Radicacion/Radicados/Autocomplete` | `SugerenciaDocumentalRadicado` | fila documental acreditada con contexto, sin envoltura HTTP |
| `MiApp.Models` | `Models/Radicacion/Radicados/Autocomplete` | `ResultadoBusquedaRadicados` | resultado interno de lote con motivo de fallo diferenciado |
| `MiApp.Repository` | `Repositorio/Radicador/Radicados/Autocomplete` | `IBusquedaRadicadosRepository / BusquedaRadicadosRepository` | contrato/implementación de lectura documental acotada |
| `MiApp.Services` | `Service/Radicacion/Radicados/Autocomplete` | `IBusquedaRadicadosService / BusquedaRadicadosService` | caso de uso de sugerencias: validar selección, consultar y proyectar |
| `MiApp.Services` | `Service/Radicacion/Radicados/Autocomplete/Errors` | `CatalogoErroresSugerenciasRadicados` | códigos/estados/mensajes funcionales del endpoint nuevo |
| `MiApp.Services` | `Service/Radicacion/Radicados/Autocomplete/Errors` | `ErroresSugerenciasRadicados` | proyección segura de causa y error HTTP específico |
| `DocuArchi.Api` | `Controllers/Radicacion/Radicados/Autocomplete` | `SugerenciasRadicadosController` | frontera HTTP de la capacidad nueva |
| `DocuArchi.Api` | `Infrastructure/Filters` | `ValidacionSolicitudSugerenciasRadicadosAttribute` | error local de binding del request nuevo |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection` | `BusquedaRadicadosServiceCollectionExtensions` | composición modular de la búsqueda |

Métodos propuestos por responsabilidad: `ConsultarSugerenciasRadicadosAsync` (controller), `BuscarSugerenciasRadicadosAsync` (service), `ConsultarCoincidenciasRadicadosAsync` (repository), `ValidarSolicitudSugerenciasRadicados`, `ValidarSeleccionPlantillaRadicadosAsync`, `ConstruirPatronLiteralConsecutivo`, `ProyectarSugerenciasRadicados` y `CrearErrorSugerenciasRadicados`. No inventar firmas, retornos o archivos para satisfacer inventarios. Métodos impuestos como `OnActionExecuting` y extensión convencional `AddBusquedaRadicados` necesitan excepción individual y motivada si se implementan con esos nombres.

Propiedades internas propuestas: IdPlantilla, TextoConsecutivo, DireccionRadicacion, LimiteResultados, IdDocumento, ConsecutivoRadicado, AsuntoDocumental, RemitenteDocumental, FechaRadicacion. El DTO conserva exactamente los nombres JSON del contrato mediante atributos; claridad interna no autoriza renombrar el wire.

Al revisar código, `Evidencias/revision-nombres-tipos.json` debe inventariar cada clase/interfaz/modelo/DTO/propiedad afectada con repo, ruta, símbolo, clase de símbolo, responsabilidad, justificación semántica, revisor, resultado, commit y hash del archivo. Comparar inventario con todos los tipos/propiedades del diff para detectar omisiones. Mantener `architecture-review.json.typeNamingReview` separado de `codeReadabilityReview`, que exige evidencia por miembro y no se sustituye por este manifiesto. Ninguna entrada pasa a approved/passed antes de inspeccionar su implementación actual.
