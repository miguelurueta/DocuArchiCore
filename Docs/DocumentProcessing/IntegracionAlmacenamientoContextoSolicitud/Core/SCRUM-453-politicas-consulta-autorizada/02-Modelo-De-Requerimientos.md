# Requisitos y casos de uso

Fuente: [diseño y decisiones](../../../../../openspec/changes/archive/2026-11-29-scrum-453-04-ocr-almacenamiento-politicas-y-consul/design.md) y [requisitos OpenSpec](../../../../../openspec/changes/archive/2026-11-29-scrum-453-04-ocr-almacenamiento-politicas-y-consul/specs/jira-scrum-453/spec.md). La [matriz E2E](Pruebas/Matriz-E2E.md) conserva once casos y tres flujos; una ruta implementada no equivale a una prueba aprobada.

| Caso | Actor y precondiciones | Flujo principal | Alternativas y errores | Resultado |
|---|---|---|---|---|
| UC-01 Política y pausa | Sesión autenticada con permiso administrativo; alias y ámbito configurados | Consultar política, validar perfil/límites, guardar política o pausa con revisión esperada y auditoría transaccional | Perfil inválido:400; revisión vencida:409 sin auditoría ficticia; permiso ausente:403. Pausar sigue disponible aunque el perfil esté roto | Política efectiva o pausa/revisión confirmadas |
| UC-02 Recuperación durable | Administrador, gabinete canónico y objetivo del ámbito | Consultar intención; aceptar retry/backfill/resume; consultar estado del recurso durable original | Replay equivalente conserva identidad/actor/correlación; payload distinto:409; lease/estado/versión incompatibles:409; ajeno:404. Pausa o gate apagado impiden despacho | 202 con operationId/statusUrl/Location; el worker existente ejecuta después |
| UC-03 Lectura autorizada | Sesión con IdUsuarioDa positivo, gabinete y documento permitidos por datos actuales | Acreditar gabinete/documento, verificar manifiesto/conjunto, inspeccionar artefactos y revalidar antes de entregar fragmentos | Revocación/ausencia:404; archivo ajeno:404; conjunto cambiado:obsolete sin texto; extracción pendiente/fallida se expresa como disponibilidad, con causa conocida cuando existe | 200 de consulta con versión, fragmentos y diagnóstico seguro |
| UC-04 Búsqueda literal | Gabinete permitido y consulta de 3..200 caracteres | Reunir candidatos dentro del presupuesto, autorizar y verificar cada documento, buscar literalmente, revalidar, ordenar, contar y paginar | Presupuesto/consulta inválidos:400 sin página parcial; revocación:404. `%`, `_` y `!` se escapan. Un fallo de extracción autorizado se informa en diagnostics | Total exacto de coincidencias autorizadas vigentes, página estable y extractos de hasta 320 caracteres |

Los casos genéricos no conceden acceso a WF, RA o Solicitud. Un consumidor con ACL adicional debe componerla antes de total/página. No se identificó una ACL universal por documento que pudiera sustituir legítimamente el permiso persistido de gabinete.

Los símbolos y firmas exactos se registran en el inventario y contrato documental de esta carpeta; se contrastaron con fuentes finales mediante DOC-01..08; el resultado está en Evidencias/documentacion-local.json.

<!-- firmas-roslyn -->

## Participantes y firmas contrastadas

### UC-01

actors: Administrador autenticado con gd.manager.configuracion.

preconditions: Sesión autenticada con permiso administrativo; alias y ámbito configurados

mainFlow: Consultar política, validar perfil/límites, guardar política o pausa con revisión esperada y auditoría transaccional

alternatives: Perfil inválido:400; revisión vencida:409 sin auditoría ficticia; permiso ausente:403. Pausar sigue disponible aunque el perfil esté roto

errors: Perfil inválido:400; revisión vencida:409 sin auditoría ficticia; permiso ausente:403. Pausar sigue disponible aunque el perfil esté roto

results: Política efectiva o pausa/revisión confirmadas

- ActualizarPausaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto>>>
- ActualizarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>>>
- ConsultarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>>>

### UC-02

actors: Administrador autenticado con gd.manager.configuracion.

preconditions: Administrador, gabinete canónico y objetivo del ámbito

mainFlow: Consultar intención; aceptar retry/backfill/resume; consultar estado del recurso durable original

alternatives: Replay equivalente conserva identidad/actor/correlación; payload distinto:409; lease/estado/versión incompatibles:409; ajeno:404. Pausa o gate apagado impiden despacho

errors: Replay equivalente conserva identidad/actor/correlación; payload distinto:409; lease/estado/versión incompatibles:409; ajeno:404. Pausa o gate apagado impiden despacho

results: 202 con operationId/statusUrl/Location; el worker existente ejecuta después

- ConsultarIntencionAsync(intentId: long, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto>>>
- ConsultarIntencionesAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto>>>
- ConsultarOperacionAsync(operationId: string, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto>>>
- IniciarBackfillAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StartStorageProcessingBackfillRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>
- ReanudarOperacionAsync(operationId: string, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>
- SolicitarReintentoIntencionAsync(intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>

### UC-03

actors: Usuario documental con IdUsuarioDa acreditado.

preconditions: Sesión con IdUsuarioDa positivo, gabinete y documento permitidos por datos actuales

mainFlow: Acreditar gabinete/documento, verificar manifiesto/conjunto, inspeccionar artefactos y revalidar antes de entregar fragmentos

alternatives: Revocación/ausencia:404; archivo ajeno:404; conjunto cambiado:obsolete sin texto; extracción pendiente/fallida se expresa como disponibilidad, con causa conocida cuando existe

errors: Revocación/ausencia:404; archivo ajeno:404; conjunto cambiado:obsolete sin texto; extracción pendiente/fallida se expresa como disponibilidad, con causa conocida cuando existe

results: 200 de consulta con versión, fragmentos y diagnóstico seguro

- ConsultarTextoDocumentoAsync(documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>>>

### UC-04

actors: Usuario documental con IdUsuarioDa acreditado.

preconditions: Gabinete permitido y consulta de 3..200 caracteres

mainFlow: Reunir candidatos dentro del presupuesto, autorizar y verificar cada documento, buscar literalmente, revalidar, ordenar, contar y paginar

alternatives: Presupuesto/consulta inválidos:400 sin página parcial; revocación:404. `%`, `_` y `!` se escapan. Un fallo de extracción autorizado se informa en diagnostics

errors: Presupuesto/consulta inválidos:400 sin página parcial; revocación:404. `%`, `_` y `!` se escapan. Un fallo de extracción autorizado se informa en diagnostics

results: Total exacto de coincidencias autorizadas vigentes, página estable y extractos de hasta 320 caracteres

- BuscarTextoGabineteAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto>>>

## Autorización y validación de las fronteras

### PUT /api/document-processing/storage/pause | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize de clase y gd.manager.configuracion en el servicio antes de resolver base/datos; actor y scope se resuelven desde sesión/configuración.

DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

### PUT /api/document-processing/storage/policy | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize de clase y gd.manager.configuracion en el servicio antes de resolver base/datos; actor y scope se resuelven desde sesión/configuración.

DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

### GET /api/document-processing/storage/search | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize de clase y permiso persistido actual de gabinete/documento mediante IdUsuarioDa en el caso de uso; la política OCR no autoriza.

DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

### GET /api/document-processing/storage/intents/{intentId:long} | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize de clase y gd.manager.configuracion en el servicio antes de resolver base/datos; actor y scope se resuelven desde sesión/configuración.

DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

### GET /api/document-processing/storage/intents | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize de clase y gd.manager.configuracion en el servicio antes de resolver base/datos; actor y scope se resuelven desde sesión/configuración.

DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

### GET /api/document-processing/storage/operations/{operationId} | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize de clase y gd.manager.configuracion en el servicio antes de resolver base/datos; actor y scope se resuelven desde sesión/configuración.

DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

### GET /api/document-processing/storage/policy | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize de clase y gd.manager.configuracion en el servicio antes de resolver base/datos; actor y scope se resuelven desde sesión/configuración.

DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

### GET /api/document-processing/storage/documents/{documentId:long}/text | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize de clase y permiso persistido actual de gabinete/documento mediante IdUsuarioDa en el caso de uso; la política OCR no autoriza.

DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

### POST /api/document-processing/storage/backfills | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize de clase y gd.manager.configuracion en el servicio antes de resolver base/datos; actor y scope se resuelven desde sesión/configuración.

DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

### POST /api/document-processing/storage/operations/{operationId}/resume | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize de clase y gd.manager.configuracion en el servicio antes de resolver base/datos; actor y scope se resuelven desde sesión/configuración.

DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

### POST /api/document-processing/storage/intents/{intentId:long}/retry | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize de clase y gd.manager.configuracion en el servicio antes de resolver base/datos; actor y scope se resuelven desde sesión/configuración.

DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.
