# Casos y frontera de SCRUM-492

[Antecedente SCRUM-491](../SCRUM-491-resolucion-documental-compartida/02-Modelo-De-Requerimientos.md). Corresponde al código local; la aceptación frontend está pendiente de un trabajo separado; el experimento 15/15 fue retirado y el histórico inactivo está excluido por autorización expresa y la tabla compartida no aplica al dominio.

Controller con [Authorize] y [ApiController]. Program conserva JWT Bearer, UseAuthentication/UseAuthorization y AddAuthorization sin política de rol nueva; alias defaulalias y usuarioid se validan antes de la fachada. Resolver identidad no concede permisos adicionales.

Binding y validación automática de [ApiController] permanecen existentes. Los DTOs no declaran required para estos campos; eso no demuestra opcionalidad funcional. Los servicios validan IDs, dirección, límites, whitelist y filtros; no se cambió la política JSON global (PropertyNamingPolicy=null). Acciones intactas conservan sus validadores y permisos previos.

## UC-01

actors: Usuario autenticado y consumidor React de estructura.

preconditions: Plantilla explícita positiva, dirección válida y alias/actor acreditados.

mainFlow: Leer metadata visible; normalizar canónicos; consultar catálogo de GRUPOSOCIAL y MEDIORECEPCION; publicar select/equals y opciones agrupadas.

alternatives: Catálogo correcto sin filas produce cero opciones; los demás campos conservan política y autocomplete previos.

errors: Validación conserva catálogo; fallo de lectura o ambigüedad del catálogo produce error técnico seguro, nunca éxito vacío.

results: tipoPoblacion y tipoRecepcion con Value ID string y Label descriptiva; sin cambiar registros históricos.

Firmas reales:

`GetEstructuraAsync(idPlantilla: long, tipo: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoEstructuraDto>>>`

`ConsultarOpcionesSeleccionConsultaPreviaAsync(idPlantilla: long, nombreCampo: string, alias: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Radicacion.ConsultaPrevia.OpcionSeleccionConsultaPrevia>>`

## UC-02

actors: Usuario autenticado que filtra Consulta Previa.

preconditions: Request paginado con plantilla/dirección válidas y campos canónicos autorizados.

mainFlow: Resolver tabla por ID y dirección; obtener whitelist; acreditar filtros y esquema; ejecutar filas y COUNT con idénticos predicados y parámetros.

alternatives: Filtro de selección vacío restaura alcance; IDs/textos históricos inequívocos representan la misma opción; una consulta correcta sin filas es éxito vacío.

errors: Campo/operador/valor desconocido se rechaza con 400; esquema/fallo técnico conserva diagnóstico y 500; cancelación se propaga.

results: AppTable ordenada/paginada y total coherente, sin deducir dirección desde modalidad.

Firmas reales:

`QueryAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoQueryRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.UI.MuiTable.DynamicUiTableDto>>>`

`QueryAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoQueryRequestDto, defaultDbAlias: string, usuarioId: long, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.UI.MuiTable.DynamicUiTableDto>>`

`QueryRadicadosAsync(query: MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoQuery, defaultDbAlias: string, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoQueryResult>`

## UC-03

actors: Usuario autenticado que abre detalle por consecutivo.

preconditions: Consecutivo completo de hasta 60 caracteres, plantilla/dirección explícitas y contexto autenticado.

mainFlow: Resolver identidad contra índice/configuración/fila sin listado previo; comparar plantilla/dirección; validar esquema y proyectar campos visibles.

alternatives: Identidad válida ajena a plantilla/dirección solicitadas devuelve 404; una plantilla histórica inactiva no se sustituye por default.

errors: Ausencia devuelve 404; contradicción/ambigüedad/fallo técnico conserva error controlado; 61 caracteres se rechazan sin truncado.

results: Detalle vertical PascalCase con identidad y campos del documento acreditado, sin reparar índices.

Firmas reales:

`GetDetalleAsync(radicado: string, idPlantilla: long, tipo: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoDetalleDto>>>`

`GetDetalleAsync(radicado: string, idPlantilla: long, tipo: string, defaultDbAlias: string, usuarioId: long, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoDetalleDto>>`

## UC-04

actors: Usuario autenticado que solicita sugerencias configuradas.

preconditions: Plantilla/canónico/tipo válidos, contexto v1 vacío, estrategia y proveedor habilitados.

mainFlow: Resolver tabla de plantilla; comprobar dirección/estructura/catálogo; consultar distintos parametrizados con orden y límite+1.

alternatives: Cero sugerencias conserva éxito vacío; campo sin estrategia disponible conserva rechazo de autocomplete.

errors: Campo/claim/límite inválido mantiene código existente; fallo técnico de estructura no se degrada a campo inválido.

results: Items Value/Label y HasMore sin COUNT ni resolución de identidad por sugerencia.

Firmas reales:

`GetAutocompleteAsync(idPlantilla: long, nombreCanonico: string, request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteResponseDto>>>`

`GetAutocompleteAsync(idPlantilla: long, nombreCanonico: string, request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteRequestDto, defaultDbAlias: string, usuarioId: long, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteResponseDto>>`

## UC-05

actors: Consumidor existente de copiar, anexar expediente o relacionar.

preconditions: Autenticación y contexto de las acciones existentes; permisos comprobados por su servicio.

mainFlow: Conservar las tres acciones del controller intactas y delegar a la fachada con claims y DTOs previos.

alternatives: Copiar prepara valores sin persistirlos; anexar y relacionar conservan su flujo previo.

errors: Conservar contratos y manejo de errores previos de estas acciones; no se declara su migración ERR ni una nueva aceptación funcional.

results: Límite de compatibilidad documentado; cambios de persistencia/relación y referencias especiales de BE-04 quedan fuera.

Firmas reales:

`CopiarDatosAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosResponseDto>>>`

`AnexarExpedienteAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteResponseDto>>>`

`RelacionarAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionResponseDto>>>`

## Endpoints y DTOs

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
