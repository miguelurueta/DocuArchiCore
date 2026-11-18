# Casos de uso — SCRUM-494

[Antecedente SCRUM-493](../SCRUM-493-anexar-expediente-relacionar-radicados/02-Modelo-De-Requerimientos.md).

Controller [Authorize]/[ApiController] y JWT Bearer con UseAuthentication/UseAuthorization existentes. La copia conserva defaulalias y usuarioid positivos, sin política nueva de propietario o permiso de escritura. Las acciones de anexo/relación conservan permisos propios de SCRUM-493. Resolver identidad no concede permiso.

Binding automático de ApiController y JSON PropertyNamingPolicy=null se conservan. No se agregan required a DTOs; DeclaredRequired no acredita obligatoriedad funcional. Copia valida consecutivo <=60, IDs de plantilla positivos, dirección entrante/saliente, modo agrega/remplaza y actor/alias. Tabla física e identidad interna no se aceptan del cliente. Anexo/relación y lecturas conservan validación previa.

## UC-01

actors: Consumidor autenticado de copiar datos.

preconditions: Alias/actor positivos, consecutivo y plantillas válidos, dirección compatible, campos visibles.

mainFlow: Validar contrato; leer detalle y estructura; resolver identidad completa; proyectar textos/IDs desde escritor; contrastar origen; validar catálogos por ID; preparar pares lógicos compatibles.

alternatives: Agrega/remplaza y campos no mapeados conservan contrato; confirmación sólo sobre campos aplicables.

errors: 400 por validación, 404 origen ausente, 409 sin campos compatibles, 500 técnico; no éxito parcial de proveedor.

results: Preview 200 sin DML, IDs acreditados y claves lógicas conservadas.

Firmas:

`CopiarDatosAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosResponseDto>>>`

`CopiarDatosAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosRequestDto, defaultDbAlias: string, usuarioId: long, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosResponseDto>>`

`GetReferenciasEspecialesOrigenAsync(radicado: string, idPlantilla: long, tipo: string, defaultDbAlias: string, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel?>`

## UC-02

actors: Consumidor de preview y formulario existente.

preconditions: Origen acreditado, campo especial visible y referencia ausente/inactiva/corrupta/no acreditada o nombre contradictorio.

mainFlow: Conservar texto informativo como sugerir y omitir Referencia; mantener campos ordinarios copiables.

alternatives: Nombre de catálogo renombrado no provoca búsqueda de otro ID. Saliente sin mapeo no infiere referencias por existencia numérica.

errors: Fallo técnico o mezcla de estados no se trata como ausencia compatible; conserva error seguro.

results: No se aplica texto nuevo con un ID anterior; el puente usa metadata real de captura.

Firmas:

`EnriquecerReferenciasCopiaAsync(campos: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCampoCopiableModel>, origen: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoDetalleDto, command: MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosCommand, alias: string, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task`

`CoincideTextoReferenciaCopia(textoDocumental: string?, textoCatalogo: string?): bool`

## UC-03

actors: Consumidor HTTP y soporte técnico con correlación.

preconditions: Validación rechazada o dependencia/repositorio/frontera fallidos.

mainFlow: Conservar catálogo y causa disponible/nula; proyectar metadata controlada en Production; registrar sólo campos seguros.

alternatives: Logger fallido se conserva como secundario y no transforma un éxito en error; actor desconocido permanece nulo.

errors: Cancelación se propaga; no serializa excepción, SQL, ruta o secreto ni registra mensajes crudos.

results: Code/UserMessage/message/HTTP compatibles, RequestId normalizado, diagnóstico interno fuera del JSON.

Firmas:

`CopiarDatosAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosResponseDto>>>`

`CrearFalloCopiaConsultaPrevia<T>(codigo: string, campo: string, requestId: string?, causa: System.Exception? = null, metaOrigen: MiApp.DTOs.DTOs.Utilidades.AppMeta? = null, logger: Microsoft.Extensions.Logging.ILogger? = null, usuarioId: long? = null, duracionMs: long? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>`

`CompletarDiagnosticoCopiaConsultaPrevia<T>(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<T>, requestId: string, logger: Microsoft.Extensions.Logging.ILogger? = null, usuarioId: long? = null, duracionMs: long? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>`

## UC-04

actors: Consumidor de estructura/listado/detalle/autocomplete y acciones existentes.

preconditions: Contexto y contratos previos de SCRUM-491/492/493.

mainFlow: Controller conserva delegaciones y contratos de los otros seis endpoints; SCRUM-494 acota el delta a copiar datos.

alternatives: Anexo/relación mantienen permisos y confirmación transaccional previos; no hay nueva política de propietario en copia.

errors: Las fábricas de lecturas y acciones previas no se migran por esta implementación.

results: Fronteras conservadas con regresión controlada, sin nueva certificación visual o de IIS.

Firmas:

`GetEstructuraAsync(idPlantilla: long, tipo: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoEstructuraDto>>>`

`QueryAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoQueryRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.UI.MuiTable.DynamicUiTableDto>>>`

`GetDetalleAsync(radicado: string, idPlantilla: long, tipo: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoDetalleDto>>>`

`GetAutocompleteAsync(idPlantilla: long, nombreCanonico: string, request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteResponseDto>>>`

`AnexarExpedienteAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteResponseDto>>>`

`RelacionarAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionResponseDto>>>`

## Endpoints

POST /api/radicacion/consulta-previa/anexar-expediente | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

`AnexarExpedienteAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteResponseDto>>>`

POST /api/radicacion/consulta-previa/copiar-datos | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

`CopiarDatosAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosResponseDto>>>`

POST /api/radicacion/consulta-previa/plantillas/{idPlantilla:long}/campos/{nombreCanonico}/autocomplete | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

`GetAutocompleteAsync(idPlantilla: long, nombreCanonico: string, request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteResponseDto>>>`

GET /api/radicacion/consulta-previa/{radicado}/detalle | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

`GetDetalleAsync(radicado: string, idPlantilla: long, tipo: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoDetalleDto>>>`

GET /api/radicacion/consulta-previa/plantillas/{idPlantilla:long}/estructura | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

`GetEstructuraAsync(idPlantilla: long, tipo: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoEstructuraDto>>>`

POST /api/radicacion/consulta-previa/query | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

`QueryAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoQueryRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.UI.MuiTable.DynamicUiTableDto>>>`

POST /api/radicacion/consulta-previa/relacionar | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

`RelacionarAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionResponseDto>>>`
