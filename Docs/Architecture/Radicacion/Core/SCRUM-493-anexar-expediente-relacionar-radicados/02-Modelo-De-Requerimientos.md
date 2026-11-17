# Casos de uso — SCRUM-493

[Antecedente SCRUM-492](../SCRUM-492-consultas-consulta-previa/02-Modelo-De-Requerimientos.md).

[Authorize]/[ApiController] del controller y JWT Bearer, UseAuthentication/UseAuthorization de Program existentes. No se crea política de rol. alias defaulalias y usuarioid proceden de claims; los dos servicios de acción conservan permiso específico o edición compatible. Resolver identidad no concede permiso.

Binding automático de ApiController y JSON PropertyNamingPolicy=null permanecen. No hay nuevo required en DTO; DeclaredRequired no expresa obligatoriedad funcional. Los validadores de acciones acreditan origen <=60, destino <=120, actor, alias, modo, tipo y rechazo temporal. Campos HTTP no incluyen tabla física ni identidad interna.

## UC-01

actors: Usuario autenticado con permiso de anexo o edición compatible.

preconditions: Alias/actor válidos, origen real con expediente coherente, destino real o fallback compatible al origen; temporal no soportado.

mainFlow: Validar; resolver y preparar ambos extremos; con Confirmar=true revalidar bajo tx, comprobar expediente, actualizar fila exacta y un vínculo, contrastar estado y confirmar.

alternatives: Confirmar=false devuelve preview sin escribir; repetir conserva un único vínculo, incluso con cero filas modificadas; entrante y saliente usan su tabla acreditada.

errors: Catálogo existente para 400/403/404/409; fallos técnicos 500 con causa interna y metadata segura. Cancelación se propaga; commit incierto exige comprobar estado antes de reintentar.

results: DTO previo Aplicado/RequiereConfirmacion/TotalExpedientesRelacionados; coherencia de documento y vínculo.

Firmas:

`AnexarExpedienteAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteResponseDto>>>`

`AnexarExpedienteAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteRequestDto, defaultDbAlias: string, usuarioId: long, permisos: System.Collections.Generic.IReadOnlyCollection<string>, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteResponseDto>>`

`AnexarExpedienteAsync(command: MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteCommand, defaultDbAlias: string, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionResult>`

## UC-02

actors: Usuario autenticado con permiso de relación o edición compatible.

preconditions: Origen y destino reales distintos, modo agrega/remplaza, tipo relacionado/antecedente/respuesta/otro.

mainFlow: Preparar identidades; revalidarlas en orden estable bajo tx; bloquear conjunto de las tres claves del hijo; agrega inserta sólo si falta y remplaza consolida a un padre; comprobar resultado antes de commit.

alternatives: Preview no escribe; duplicado devuelve Aplicado=false; respuesta usa tabla propia, los otros tipos conservan familia histórica; otro hijo no se modifica.

errors: Validación/permisos conservados; identidad obsoleta o falla técnica no confirma parcial; rollback/limpieza no reemplazan causa principal.

results: DTO previo con Aplicado, DuplicadoEvitado y TotalRelaciones; duplicados concurrentes serializados.

Firmas:

`RelacionarAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionResponseDto>>>`

`RelacionarAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionRequestDto, defaultDbAlias: string, usuarioId: long, permisos: System.Collections.Generic.IReadOnlyCollection<string>, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionResponseDto>>`

`RelacionarRadicadosAsync(command: MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionCommand, defaultDbAlias: string, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionResult>`

## UC-03

actors: Consumidor autenticado de estructura/listado/detalle/autocomplete.

preconditions: Contratos anteriores de SCRUM-491/492 y contexto autenticado.

mainFlow: Controller delega lecturas a la fachada existente; SCRUM-493 no cambia sus implementaciones ni contratos.

alternatives: Detalle puede abrirse directamente por identidad; selección y filtros conservan su implementación previa.

errors: Errores de lectura siguen sus fábricas existentes; la adopción ERR nueva de este ticket sólo corresponde a los dos POST de acciones.

results: Contratos previos conservados como frontera de regresión, sin nueva aceptación visual.

Firmas:

`GetEstructuraAsync(idPlantilla: long, tipo: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoEstructuraDto>>>`

`QueryAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoQueryRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.UI.MuiTable.DynamicUiTableDto>>>`

`GetDetalleAsync(radicado: string, idPlantilla: long, tipo: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoDetalleDto>>>`

`GetAutocompleteAsync(idPlantilla: long, nombreCanonico: string, request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteResponseDto>>>`

## UC-04

actors: Consumidor autenticado de copiar datos.

preconditions: Request y permisos de copia previos; plantilla/dirección y origen acreditados por ese flujo.

mainFlow: Preparar campos copiables con detalle/estructura y referencias especiales históricas; no persistir automáticamente.

alternatives: Conservar campos no mapeados y confirmación de sobrescritura.

errors: Manejo previo de copia permanece fuera del nuevo diagnóstico de acciones; referencias especiales del resolvedor se tratan en SCRUM-494.

results: DTO de preparación previo sin cambios React ni aceptación nueva del flujo de copia.

Firmas:

`CopiarDatosAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosRequestDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosResponseDto>>>`

`CopiarDatosAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosRequestDto, defaultDbAlias: string, usuarioId: long, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosResponseDto>>`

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
