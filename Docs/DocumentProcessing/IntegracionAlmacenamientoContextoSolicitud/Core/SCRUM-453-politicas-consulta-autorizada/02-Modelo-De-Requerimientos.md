# Modelo de requerimientos de SCRUM-453

## Objetivo, actores y alcance

Administrar política/recuperación de extracción sobre documentos almacenados y consultar texto vigente con autorización actual. Actores: administrador con gd.manager.configuracion/UsuarioIdInt; lector con IdUsuarioDa; workers OCR/Office existentes; soporte/operador para diagnóstico y despliegue. Precondiciones comunes: API autenticada, alias/scope configurados, gabinete canónico y esquema450..453 disponible; extracción requiere motores configurados, consulta de resultados existentes no requiere gates encendidos.

Postcondiciones: escrituras ganadoras dejan política/auditoría o comando/transición atómicos; replay no duplica trabajo; lecturas no escriben y entregan únicamente resultados permitidos y vigentes. Dependencias: almacenamiento/manifiesto450..451, workers/extracción452, Dapper/MySQL5.1, configuración de perfiles y permisos persistidos. Fuera de alcance: pantallas, activación productiva, nuevo motor/cola, ACL fina de cada módulo y capacidad productiva certificada.

## Trazabilidad y criterios de aceptación

Los identificadores RQ corresponden al [spec archivado](../../../../../openspec/changes/archive/2026-11-29-scrum-453-04-ocr-almacenamiento-politicas-y-consul/specs/jira-scrum-453/spec.md). Cada criterio se contrasta con piezas y evidencia; un contrato implementado no demuestra por sí mismo que pasó una prueba.

| Requisito | Criterio verificable | Caso | Código responsable | Evidencia/pruebas |
|---|---|---|---|---|
| RQ-01 | Política efectiva, CAS y auditoría | UC-01 | StorageProcessingAdministrationService; PolicyRepository existente | E2E-01..03; AdministrationService/SQL |
| RQ-02 | Comandos durables e idempotentes | UC-02 | AdministrativeOperationRepository; Backfill/DispatchRepository | E2E-06..09; AdministrativeOperation/Retry/BackfillRepository |
| RQ-03 | Scope y permisos actuales con precedencia | UC-03/04 | ReadAuthorizationRepository; TextQueryService | E2E-10/11 revocación/cruces; ReadAuthorizationRepository |
| RQ-04 | Búsqueda literal/presupuesto antes de página | UC-04 | TextQueryRepository/Service; QueryOptions | E2E-11; TextQueryRepository/Service |
| RQ-05 | Vigencia/disponibilidad/GET puro | UC-03/04 | TextVersionService; ResultService | E2E-10/11; TextVersion/QueryService |
| RQ-06 | Referencias y límites públicos | UC-03/04 | DTOs texto y proyección de controller/servicio | HTTP y E2E-10/11 sin rutas/snapshots |
| RQ-07 | Diagnóstico seguro Production | Todos | Boundary; ApiErrors; ErrorResponseFactory; Store | HTTP34; SQL; E2E-06 timeout real |
| RQ-08 | Compatibilidad/capas/DI | Todos | AddDocumentProcessing; AgentContext; Build histórico | ContractTests; cinco regresiones; arranque E2E |
| RQ-09 | Salida real por11 APIs/3 flujos | Todos | Runner run-scrum453-live.cjs | Evidencias/E2E/resultado.json por caso |
| RQ-10 | Revisión/documentación/entrega | Todos | Docs453; archivo OpenSpec; manifiesto/revisiones | Evidencia local DOC/ERR/LEG y CI/entrega históricas |

## Reglas de negocio

1. Base no hereda; gabinete puede inherit/enabled/disabled. Pausa efectiva combina base y gabinete; guardar policy no cambia pausa.
2. Revisión observada controla CAS; conflicto no genera auditoría de éxito. Pausa no depende de que un perfil sea ejecutable.
3. Identidad y actor provienen de sesión/configuración; gabinete se acredita. El cliente no elige tenant/base ni elevación de permisos.
4. Retry/backfill/resume tienen identidad canónica y comparación de payload. Replay conserva operación original aun si avanzó la revisión o después cambió el físico.
5. Comando y transición comparten commit/rollback. HTTP202 no significa OCR terminado; gates/pausa pueden mantenerlo paused.
6. Retry conserva jobIDs, snapshots y contadores. Resume no reinicia checkpoint ni expone su comando privado como recurso público.
7. Autorización textual usa metadatos activos, permiso de grupo prioritario (incluido deny), fallback usuario solo sin fila de grupo y denegación ante ambigüedad. Revalidar antes de entrega.
8. Última intención y manifiesto/conjunto físico determinan vigencia, independientemente de OCR encendido. GET no crea jobs/enlaces/copias ni marca obsolete.
9. Search reúne conjunto completo dentro del presupuesto, autoriza/comprueba, cuenta fragmentos coincidentes y luego pagina. Exceso rechaza400 completo; no total parcial.
10. Disponibilidad y error del procesador no equivalen a ausencia de coincidencias. Solo causas controladas se muestran; desconocido=null; sin texto/rutas/SQL/credenciales en logs.

## Flujos detallados

### UC-01 — Política y pausa

Precondición: actor administrativo y nivel base/gabinete acreditados. Flujo: (1) consultar política y revisiones; (2) elegir mode/perfil/límites o pausa explícita; (3) validar contrato y, para policy, resolución efectiva/perfil/motor; (4) SaveAsync compara expectedRevision dentro de transacción y registra auditoría; (5) devolver revisión confirmada y estado efectivo. Alternos: nivel ausente usa revisión0; herencia aplica solo gabinete; pausa guarda aunque perfil esté roto. Errores:400 contrato/perfil,403 permiso,404 gabinete,409 CAS; fallos de DB500 con causa controlada. Postcondición: una escritura ganadora/auditoría, sin despacho automático masivo. Aceptación: dos competidores con misma revisión producen un200 y un409; E2E-01..03.

### UC-02 — Intenciones y recuperación durable

Precondición: administrador, intención u operación del scope y revisión actual. Flujo: (1) listar/leer intención; (2) elegir retry o alta backfill; (3) buscar comando equivalente y devolver replay si coincide; (4) si nuevo, verificar versión cuando procede; (5) transacción valida lease/revisión/estado y registra comando + cambio; (6) devolver202/Location; (7) worker existente ejecuta; (8) consultar estado y, si recuperable, reanudar con revisión actual. Alternos: gates apagados aceptan paused; backfill retoma checkpoint; replay no modifica actor/correlación original. Errores:404 fuera de ámbito,409 payload diferente/versión/lease/estado/CAS,400 entrada,500 DB. Postcondición: mismo recurso durable sin duplicación, jobs/snapshots previos conservados. Aceptación: E2E-04..09 y pruebas SQL de atomicidad/replay.

### UC-03 — Texto documental vigente

Precondición: IdUsuarioDa, gabinete permitido y documento existente. Flujo: (1) acreditar gabinete/documento; (2) seleccionar última intención; (3) validar snapshot/manifiesto y presupuesto; (4) comprobar conjunto físico; (5) inspeccionar archivos sin publicar enlaces y leer artefactos exactos; (6) revalidar permiso/versión; (7) paginar fragmentos y responder200. Alternos: sin intención devuelve pending/excluded según política; fallo de extracción autorizado produce availability/diagnostics dentro de200; conjunto cambiado produce obsolete sin texto; ready vacío requiere longitud conocida0. Errores:404 invisible/archivo no perteneciente al manifiesto inspeccionado,400 presupuesto/entrada,500 configuración/DB. Postcondición: ninguna mutación; no texto viejo ni metadatos de documento denegado. Aceptación: E2E-10 con PDF escaneado/textual y DOCX, revocación y OCR apagado.

### UC-04 — Búsqueda literal

Precondición: gabinete permitido y literal efectivo3..200. Flujo: (1) resolver contexto; (2) reunir últimas intenciones hasta MaxDocuments+1; (3) rechazar si excede presupuesto; (4) para cada candidato acreditar documento, verificar conjunto y buscar fragmentos con LIKE escapado; (5) revalidar documento/versión y gabinete; (6) ordenar, calcular total de fragmentos y paginar; (7) devolver extractos<=320 y diagnostics de candidatos autorizados. Alternos: gabinete válido sin coincidencias devuelve total0; %/_/! son literales; falla conocida puede coexistir con total0. Errores:400 consulta/presupuesto sin respuesta parcial,404 gabinete revocado,500 DB/configuración. Postcondición: total/página no revelan documentos denegados y GET no altera jobs. Aceptación: E2E-11 y pruebas focales de permisos intercalados/collation/escape.

## Validaciones y límites

[05](05-Contratos-Api.md) define campos/códigos exactos; [09](09-Riesgos-Y-Compatibilidad.md) define presupuestos y límites de autorización. La cancelación por presupuesto es cooperativa y no promete deadline absoluto de SQL. No se registra una ACL universal por documento: consumidores WF/RA/Solicitud deben componer sus reglas antes de totales. Búsqueda cuenta coincidencias por fragmento; no es un conteo de documentos distintos.

## Anexo de correspondencia estructural

Este anexo conserva firmas exactas y revisiones de frontera exigidas por DOC. Los flujos y criterios anteriores son la guía funcional; estas referencias permiten detectar cambios de contrato mediante inventario local.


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
