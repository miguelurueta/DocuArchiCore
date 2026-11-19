| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/Radicacion/Radicados/Autocomplete/SugerenciasRadicadosController.cs | Controller | Autenticar contexto y delegar búsqueda. | Body, claims, cancelación. | HTTP AppResponses; seguridad 401/403. | POST nuevo. |
| DocuArchi.Api | Infrastructure/Filters/ValidacionSolicitudSugerenciasRadicadosAttribute.cs | Filtro | Uniformar errores de binding de la acción. | ModelState. | Error funcional 400. | Sólo esta acción. |
| DocuArchi.Api | Infrastructure/DependencyInjection/BusquedaRadicadosServiceCollectionExtensions.cs; Program.cs | DI | Registrar repositorio, servicio y fábrica de errores Scoped. | IServiceCollection, IConfiguration. | Mismo contenedor. | Composición modular. |
| MiApp.DTOs | DTOs/Radicacion/Radicados/Autocomplete/ | Request y response | Fijar nombres JSON, validación y contexto nullable. | idPlantilla, texto, tipo, limite. | ResultadoSugerenciasRadicadosDto y SugerenciaRadicadoDto. | Tipos nuevos. |
| MiApp.Models | Models/Radicacion/Radicados/Autocomplete/ | Modelos internos | Transportar selección, columnas y cardinalidades. | Plantilla resuelta y lectura documental. | CriteriosBusquedaRadicados, SugerenciaDocumentalRadicado, ResultadoBusquedaRadicados. | Sin contrato HTTP. |
| MiApp.Services | Service/Radicacion/Radicados/Autocomplete/ | Servicio e interfaz | Validar, resolver plantilla, consultar y proyectar. | Solicitud, alias, actor, correlación, token. | AppResponses de sugerencias. | Caso de uso nuevo. |
| MiApp.Services | Service/Radicacion/Radicados/Autocomplete/Errors/ | Catálogo y fábrica | Traducir errores y publicar diagnóstico seguro. | Código funcional, causa, requestId. | HTTP lógico, AppError, metadata y log seguro. | Once códigos propios. |
| MiApp.Repository | Repositorio/Radicador/Radicados/Autocomplete/ | Repositorio e interfaz | Verificar esquema, leer lote e identidad. | Criterios, alias, diagnóstico, token. | ResultadoBusquedaRadicados. | Lectura parametrizada. |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests/SugerenciasRadicados*.cs | Pruebas | Verificar HTTP Production, SQL, DI y OpenAPI. | Host y dependencias controladas. | 67 resultados y regresión separada. | Pruebas propias. |
| DocuArchiCore | Tools/e2e-agent/run-scrum495-autocomplete-real.cjs | Runner real | Login, HTTP, oráculo y snapshots de sólo lectura. | Base local y entrega development. | Evidencias reales sanitizadas. | 30 casos de entrada/salida aprobados; aislamiento entre contextos pendiente. |
| DocuArchiCore | Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados; openspec/changes/scrum-495-prompt-be-05-api-nueva-de-autocomplete-c | Documentación y OpenSpec | Contratos, diagramas, inventario, tareas y evidencia. | Fuentes y ejecuciones revisadas. | Documentación trazable del ticket. | Carpeta propia. |
| DocuArchiCore.Abstractions | Dependencia existente | Sin modificación | Conservar abstracciones utilizadas por el conjunto. | Contratos existentes. | Sin nueva API. | No requiere cambios productivos. |


# Detalle técnico — SCRUM-495

## API y binding

Namespace `DocuArchi.Api.Controllers.Radicacion.Radicados.Autocomplete`; clase `SugerenciasRadicadosController`. Depende de `IBusquedaRadicadosService`, `IClaimValidationService` y `ErroresSugerenciasRadicados`; no accede directamente a SQL. `Authorize` conserva seguridad JWT existente. Lee `defaulalias` y `usuarioid`; sólo éste se convierte a entero positivo. El body es obligatorio. Ruta, headers, request, response y todos los estados se detallan en [contrato](05-Contratos-Api.md).

Namespace `DocuArchi.Api.Infrastructure.Filters`; `ValidacionSolicitudSugerenciasRadicadosAttribute` ejecuta `OnActionExecuting` con orden -3000 antes del rechazo automático de ApiController. Prioriza campos conocidos y no divulga excepciones de JSON. No altera los filtros de otras acciones.

## Composición

Namespace `DocuArchi.Api.Infrastructure.DependencyInjection`; `AddBusquedaRadicados(IServiceCollection services, IConfiguration configuration)` devuelve `IServiceCollection`. Registra `IBusquedaRadicadosRepository → BusquedaRadicadosRepository`, `IBusquedaRadicadosService → BusquedaRadicadosService` y `ErroresSugerenciasRadicados`, todos Scoped. Program llama la extensión después de la composición existente de Consulta Previa, que ya aporta resolución compartida. No hay mapper DI nuevo: el servicio realiza la proyección explícita de las propiedades documentales.

## DTO y modelos

Namespace `MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete`: `SolicitudSugerenciasRadicadosDto`, `ResultadoSugerenciasRadicadosDto` y `SugerenciaRadicadoDto`. Namespace interno `MiApp.Models.Models.Radicacion.Radicados.Autocomplete`: `CriteriosBusquedaRadicados`, `SugerenciaDocumentalRadicado` y `ResultadoBusquedaRadicados`. El [inventario técnico](10-Inventario-Tecnico.md) relaciona columnas, propiedades y nulabilidad; el [inventario de símbolos](04-Funciones.md) conserva atributos y tipos exactos.

## Servicio y errores

Namespace `MiApp.Services.Service.Radicacion.Radicados.Autocomplete`; interfaz `IBusquedaRadicadosService` e implementación `BusquedaRadicadosService`. Inyecta resolver compartido, repositorio, fábrica de errores y logger. Valida request/contexto, resuelve tabla explícita y plantilla operativa, comprueba dirección e igualdad de selección y proyecta el lote con fecha civil y contexto. Su `CancellationToken` se propaga y `OperationCanceledException` no se convierte en éxito ni en error de consulta.

En subnamespace `.Errors`, `CatalogoErroresSugerenciasRadicados` y `ErroresSugerenciasRadicados` producen los once códigos documentados, correlación, metadata segura y logging. La liberación y el logger no sustituyen la causa principal. Timeout genérico no prueba indisponibilidad; los mensajes de excepciones no se copian al cliente ni al log. Ver [observabilidad](08-Observabilidad.md) y pruebas HTTP Production.

## Repositorio y flujo de datos

Namespace `MiApp.Repository.Repositorio.Radicador.Radicados.Autocomplete`; `IBusquedaRadicadosRepository`/`BusquedaRadicadosRepository` dependen de fábrica de conexión y motor CRUD existentes. La tabla procede exclusivamente del resolver y se valida como identificador, nunca del body. Se leen metadata y `registroGeneral` además de la tabla documental seleccionada. La consulta no utiliza Entity Framework.

Cada capa tiene componente propio en Radicacion/Radicados/Autocomplete; Repository conserva Radicador. Ver firmas y propiedades exactas en [inventario](04-Funciones.md), rutas/repos en documentation-local.json y secuencia en Diagramas/02-Secuencia.md. Program.cs es contexto por su llamada modular y configuración global, no una migración de métodos históricos.

Request y DTO nuevos fijan JSON camelCase con atributos y Strict para números. AppResponses/AppMeta/AppError y JSON global se conservan. El filtro local Order=-3000 intercepta errores de binding para esta acción. El controller usa claims existentes; el servicio valida entrada/dirección/selección y traduce motivos al catálogo exclusivo. ResolverTablaPlantillaRadicacionAsync conserva tabla explícita e históricos; ResolverPlantillaOperativaRadicacionAsync exige única activa/default y nunca reemplaza el ID seleccionado.

Fuente acreditada por metadata y escritor: id_Radicado, System_Plantilla_Radicado_id_Plantilla, Consecutivo_Rad, Asunto, Remitente_Cor, Fecha_Radicado. Evidencia propia: Evidencias/acreditacion-datos-reales.json. Campos fijos ausentes son esquema incompatible; valor opcional legítimamente nulo/blanco se publica null. La fecha se formatea desde el valor persistido sin conversión UTC. Asunto no se trunca.

Repository usa QueryOptions y DapperCrudEngine sobre conexión propia, con la sobrecarga GetAllBeginTransAsync, transacción nula y bloqueo falso; el método heredado no inicia BEGIN. Es necesario conservar propiedad/liberación porque GetAllAsync puede sustituir una causa principal en su finally. Metadata y lote comparten conexión; Dispose secundario se captura. No se cambia el motor global. El token se comprueba antes/después de llamadas sin soporte de cancelación interna.

La consulta parte de la tabla seleccionada, filtra plantilla antes del corte y parametriza LIKE con ESCAPE '!'. Escapa %, _, ! y [; conserva ceros. Orden del proveedor por consecutivo/plantilla/PK, hasta límite más uno. Las cardinalidades se contrastan en una misma consulta mediante subconsultas acotadas al consecutivo/plantilla candidatos y al índice de esa misma plantilla; no hay viajes de red por item, COUNT global, transacciones de escritura ni reparación de referencias. Su coste requiere EXPLAIN y medición real; sólo MySQL tiene evidencia ejecutada y no se promete portabilidad probada sobre otros proveedores.

Errores preservan causa y secundarios exclusivamente en memoria, sin adjuntar objetos de diagnóstico al JSON. La proyección usa tipos/códigos y mensajes controlados en vez de truncar ex.Message crudo; desconocido mantiene TechnicalCode=null. Logs correlacionan requestId/etapa/operación/código/status/duración/actor sin texto de búsqueda ni contenido. ERR/LEG/DOC requieren evidencia y revisión vigentes antes de publicar; el refinamiento o un build no las sustituyen.

No hay migración, EF, Docker, nuevas políticas por propietario, despliegue IIS ni cambios React. Orden de integración compatible: DTOs→Models→Repository→Services→API→Core. Resolver compartido y contratos históricos conservan sus propios catálogos y comportamientos.

## Firmas públicas y parámetros

Las filas siguientes mantienen tipos y parámetros de las fuentes; constructores, interfaces, auxiliares privados y propiedades están completos en [04 — Funciones](04-Funciones.md).

| Repo / clase | Método | Parámetros | Retorno |
|---|---|---|---|
| DocuArchi.Api / DocuArchi.Api.Controllers.Radicacion.Radicados.Autocomplete.SugerenciasRadicadosController | `ConsultarSugerenciasRadicadosAsync` | `solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?, cancellationToken: System.Threading.CancellationToken` | `System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>` |
| DocuArchi.Api / DocuArchi.Api.Infrastructure.DependencyInjection.BusquedaRadicadosServiceCollectionExtensions | `AddBusquedaRadicados` | `services: Microsoft.Extensions.DependencyInjection.IServiceCollection, configuration: Microsoft.Extensions.Configuration.IConfiguration` | `Microsoft.Extensions.DependencyInjection.IServiceCollection` |
| DocuArchi.Api / DocuArchi.Api.Infrastructure.Filters.ValidacionSolicitudSugerenciasRadicadosAttribute | `OnActionExecuting` | `context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext` | `void` |
| MiApp.Repository / MiApp.Repository.Repositorio.Radicador.Radicados.Autocomplete.BusquedaRadicadosRepository | `ConsultarCoincidenciasRadicadosAsync` | `criterios: MiApp.Models.Models.Radicacion.Radicados.Autocomplete.CriteriosBusquedaRadicados, aliasDa: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, cancellationToken: System.Threading.CancellationToken` | `System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.Radicados.Autocomplete.ResultadoBusquedaRadicados>` |
| MiApp.Repository / MiApp.Repository.Repositorio.Radicador.Radicados.Autocomplete.IBusquedaRadicadosRepository | `ConsultarCoincidenciasRadicadosAsync` | `criterios: MiApp.Models.Models.Radicacion.Radicados.Autocomplete.CriteriosBusquedaRadicados, aliasDa: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, cancellationToken: System.Threading.CancellationToken` | `System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.Radicados.Autocomplete.ResultadoBusquedaRadicados>` |
| MiApp.Services / MiApp.Services.Service.Radicacion.Radicados.Autocomplete.BusquedaRadicadosService | `BuscarSugerenciasRadicadosAsync` | `solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?, aliasDa: string, usuarioId: int, requestId: string?, cancellationToken: System.Threading.CancellationToken` | `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.ResultadoSugerenciasRadicadosDto>>` |
| MiApp.Services / MiApp.Services.Service.Radicacion.Radicados.Autocomplete.Errors.ErroresSugerenciasRadicados | `ConsultarEstadoHttpSugerencias` | `respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.ResultadoSugerenciasRadicadosDto>` | `int` |
| MiApp.Services / MiApp.Services.Service.Radicacion.Radicados.Autocomplete.Errors.ErroresSugerenciasRadicados | `CrearErrorSugerenciasRadicados` | `codigo: string, requestId: string?, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics? = null, codigoTecnico: string? = null, usuarioId: int? = null, duracionMs: long = 0` | `MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.ResultadoSugerenciasRadicadosDto>` |
| MiApp.Services / MiApp.Services.Service.Radicacion.Radicados.Autocomplete.IBusquedaRadicadosService | `BuscarSugerenciasRadicadosAsync` | `solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?, aliasDa: string, usuarioId: int, requestId: string?, cancellationToken: System.Threading.CancellationToken` | `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.ResultadoSugerenciasRadicadosDto>>` |

## Verificación y límites

Controller, filtro, DTO, servicio y fábrica están cubiertos por `SugerenciasRadicadosHttpProductionTests`; repositorio por `SugerenciasRadicadosRepositoryTests`; DI/OpenAPI por `SugerenciasRadicadosComposicionTests`. Son 67 casos controlados aprobados. Las 225 regresiones se registran como ejecución separada sobre contratos históricos. La nueva E2E real tiene 30 casos de entrada/salida aprobados en un contexto; la aceptación global permanece parcial por aislamiento entre contextos. Cada comando, resultado y fuente/hash se encuentra en [07 — Pruebas](07-Pruebas.md). Se ejecutó el éxito HTTP saliente y su ida al detalle. No se ha ejecutado integración visual React ni aislamiento con segundo contexto real; esos límites permanecen explícitos.
