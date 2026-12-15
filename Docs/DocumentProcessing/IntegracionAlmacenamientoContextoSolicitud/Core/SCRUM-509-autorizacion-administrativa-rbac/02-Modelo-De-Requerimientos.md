# Casos de uso y contratos públicos — SCRUM-509

Se mantienen once rutas. La autorización de middleware se ejecuta antes de MVC; la frontera StorageProcessingHttpBoundaryAttribute tiene Order -3000 y conserva el envelope de validación/errores. Las firmas siguientes proceden del inventario actual, no de ejemplos.

## UC-01 — GET /api/document-processing/storage/policy | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

actors: Sesión administrativa con capacidad CONSULTAR.

preconditions: JWT válido; alias/scope configurados y parámetros públicos válidos. Un identificador ajeno no habilita acceso.

mainFlow: La frontera HTTP valida binding y query, invoca ConsultarPoliticaAsync, exige la capacidad específica y ejecuta el caso de uso existente en su ámbito. Proyecta DTO y correlación mediante el contrato vigente.

alternatives: Sin capacidad o con solo permiso histórico: rechazo antes de datos. En comandos idempotentes, replay equivalente conserva la identidad original; en consultas, ausencia/ámbito ajeno conserva el rechazo existente.

errors: 401 sin JWT; 403 STORAGE_PROCESSING_ADMIN_REQUIRED; binding/parámetros inválidos 400. Los conflictos de revisión/estado y recursos no visibles conservan códigos/HTTP del catálogo vigente.

results: 200 con DTO público y meta.RequestId, o rechazo compatible sin datos internos.

Autorización: Authorize de clase; la guarda real del servicio exige ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR antes de datos. El permiso histórico por sí solo ya no admite la operación. Actor y ámbito proceden de sesión/configuración.

Validación: DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

Firmas reales:

`ConsultarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>>>`

`ConsultarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyQueryDto, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>`

## UC-02 — PUT /api/document-processing/storage/policy | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

actors: Sesión administrativa con capacidad CONFIGURAR.

preconditions: JWT válido; alias/scope configurados y parámetros públicos válidos. Un identificador ajeno no habilita acceso.

mainFlow: La frontera HTTP valida binding y query, invoca ActualizarPoliticaAsync, exige la capacidad específica y ejecuta el caso de uso existente en su ámbito. Proyecta DTO y correlación mediante el contrato vigente.

alternatives: Sin capacidad o con solo permiso histórico: rechazo antes de datos. En comandos idempotentes, replay equivalente conserva la identidad original; en consultas, ausencia/ámbito ajeno conserva el rechazo existente.

errors: 401 sin JWT; 403 STORAGE_PROCESSING_ADMIN_REQUIRED; binding/parámetros inválidos 400. Los conflictos de revisión/estado y recursos no visibles conservan códigos/HTTP del catálogo vigente.

results: 200 con DTO público y meta.RequestId, o rechazo compatible sin datos internos.

Autorización: Authorize de clase; la guarda real del servicio exige ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR antes de datos. El permiso histórico por sí solo ya no admite la operación. Actor y ámbito proceden de sesión/configuración.

Validación: DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

Firmas reales:

`ActualizarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>>>`

`ActualizarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>`

## UC-03 — PUT /api/document-processing/storage/pause | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

actors: Sesión administrativa con capacidad OPERAR.

preconditions: JWT válido; alias/scope configurados y parámetros públicos válidos. Un identificador ajeno no habilita acceso.

mainFlow: La frontera HTTP valida binding y query, invoca ActualizarPausaAsync, exige la capacidad específica y ejecuta el caso de uso existente en su ámbito. Proyecta DTO y correlación mediante el contrato vigente.

alternatives: Sin capacidad o con solo permiso histórico: rechazo antes de datos. En comandos idempotentes, replay equivalente conserva la identidad original; en consultas, ausencia/ámbito ajeno conserva el rechazo existente.

errors: 401 sin JWT; 403 STORAGE_PROCESSING_ADMIN_REQUIRED; binding/parámetros inválidos 400. Los conflictos de revisión/estado y recursos no visibles conservan códigos/HTTP del catálogo vigente.

results: 200 con DTO público y meta.RequestId, o rechazo compatible sin datos internos.

Autorización: Authorize de clase; la guarda real del servicio exige ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR antes de datos. El permiso histórico por sí solo ya no admite la operación. Actor y ámbito proceden de sesión/configuración.

Validación: DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

Firmas reales:

`ActualizarPausaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto>>>`

`ActualizarPausaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto>`

## UC-04 — GET /api/document-processing/storage/intents | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

actors: Sesión administrativa con capacidad CONSULTAR.

preconditions: JWT válido; alias/scope configurados y parámetros públicos válidos. Un identificador ajeno no habilita acceso.

mainFlow: La frontera HTTP valida binding y query, invoca ConsultarIntencionesAsync, exige la capacidad específica y ejecuta el caso de uso existente en su ámbito. Proyecta DTO y correlación mediante el contrato vigente.

alternatives: Sin capacidad o con solo permiso histórico: rechazo antes de datos. En comandos idempotentes, replay equivalente conserva la identidad original; en consultas, ausencia/ámbito ajeno conserva el rechazo existente.

errors: 401 sin JWT; 403 STORAGE_PROCESSING_ADMIN_REQUIRED; binding/parámetros inválidos 400. Los conflictos de revisión/estado y recursos no visibles conservan códigos/HTTP del catálogo vigente.

results: 200 con DTO público y meta.RequestId, o rechazo compatible sin datos internos.

Autorización: Authorize de clase; la guarda real del servicio exige ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR antes de datos. El permiso histórico por sí solo ya no admite la operación. Actor y ámbito proceden de sesión/configuración.

Validación: DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

Firmas reales:

`ConsultarIntencionesAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto>>>`

`ConsultarIntencionesAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto>`

## UC-05 — GET /api/document-processing/storage/intents/{intentId:long} | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

actors: Sesión administrativa con capacidad CONSULTAR.

preconditions: JWT válido; alias/scope configurados y parámetros públicos válidos. Un identificador ajeno no habilita acceso.

mainFlow: La frontera HTTP valida binding y query, invoca ConsultarIntencionAsync, exige la capacidad específica y ejecuta el caso de uso existente en su ámbito. Proyecta DTO y correlación mediante el contrato vigente.

alternatives: Sin capacidad o con solo permiso histórico: rechazo antes de datos. En comandos idempotentes, replay equivalente conserva la identidad original; en consultas, ausencia/ámbito ajeno conserva el rechazo existente.

errors: 401 sin JWT; 403 STORAGE_PROCESSING_ADMIN_REQUIRED; binding/parámetros inválidos 400. Los conflictos de revisión/estado y recursos no visibles conservan códigos/HTTP del catálogo vigente.

results: 200 con DTO público y meta.RequestId, o rechazo compatible sin datos internos.

Autorización: Authorize de clase; la guarda real del servicio exige ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR antes de datos. El permiso histórico por sí solo ya no admite la operación. Actor y ámbito proceden de sesión/configuración.

Validación: DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

Firmas reales:

`ConsultarIntencionAsync(intentId: long, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto>>>`

`ConsultarIntencionAsync(intentId: long, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto>`

## UC-06 — POST /api/document-processing/storage/intents/{intentId:long}/retry | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

actors: Sesión administrativa con capacidad OPERAR.

preconditions: JWT válido; alias/scope configurados y parámetros públicos válidos. Un identificador ajeno no habilita acceso.

mainFlow: La frontera HTTP valida binding y query, invoca SolicitarReintentoIntencionAsync, exige la capacidad específica y ejecuta el caso de uso existente en su ámbito. Proyecta DTO y correlación mediante el contrato vigente.

alternatives: Sin capacidad o con solo permiso histórico: rechazo antes de datos. En comandos idempotentes, replay equivalente conserva la identidad original; en consultas, ausencia/ámbito ajeno conserva el rechazo existente.

errors: 401 sin JWT; 403 STORAGE_PROCESSING_ADMIN_REQUIRED; binding/parámetros inválidos 400. Los conflictos de revisión/estado y recursos no visibles conservan códigos/HTTP del catálogo vigente.

results: 202 Accepted con operationId, statusUrl y Location; la admisión no ejecuta extracción dentro de HTTP. Consultar statusUrl requiere CONSULTAR adicional.

Autorización: Authorize de clase; la guarda real del servicio exige ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR antes de datos. El permiso histórico por sí solo ya no admite la operación. Actor y ámbito proceden de sesión/configuración.

Validación: DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

Firmas reales:

`SolicitarReintentoIntencionAsync(intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>`

`SolicitarReintentoIntencionAsync(intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>`

## UC-07 — POST /api/document-processing/storage/backfills | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

actors: Sesión administrativa con capacidad OPERAR.

preconditions: JWT válido; alias/scope configurados y parámetros públicos válidos. Un identificador ajeno no habilita acceso.

mainFlow: La frontera HTTP valida binding y query, invoca IniciarBackfillAsync, exige la capacidad específica y ejecuta el caso de uso existente en su ámbito. Proyecta DTO y correlación mediante el contrato vigente.

alternatives: Sin capacidad o con solo permiso histórico: rechazo antes de datos. En comandos idempotentes, replay equivalente conserva la identidad original; en consultas, ausencia/ámbito ajeno conserva el rechazo existente.

errors: 401 sin JWT; 403 STORAGE_PROCESSING_ADMIN_REQUIRED; binding/parámetros inválidos 400. Los conflictos de revisión/estado y recursos no visibles conservan códigos/HTTP del catálogo vigente.

results: 202 Accepted con operationId, statusUrl y Location; la admisión no ejecuta extracción dentro de HTTP. Consultar statusUrl requiere CONSULTAR adicional.

Autorización: Authorize de clase; la guarda real del servicio exige ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR antes de datos. El permiso histórico por sí solo ya no admite la operación. Actor y ámbito proceden de sesión/configuración.

Validación: DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

Firmas reales:

`IniciarBackfillAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StartStorageProcessingBackfillRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>`

`IniciarBackfillAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StartStorageProcessingBackfillRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>`

## UC-08 — GET /api/document-processing/storage/operations/{operationId} | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

actors: Sesión administrativa con capacidad CONSULTAR.

preconditions: JWT válido; alias/scope configurados y parámetros públicos válidos. Un identificador ajeno no habilita acceso.

mainFlow: La frontera HTTP valida binding y query, invoca ConsultarOperacionAsync, exige la capacidad específica y ejecuta el caso de uso existente en su ámbito. Proyecta DTO y correlación mediante el contrato vigente.

alternatives: Sin capacidad o con solo permiso histórico: rechazo antes de datos. En comandos idempotentes, replay equivalente conserva la identidad original; en consultas, ausencia/ámbito ajeno conserva el rechazo existente.

errors: 401 sin JWT; 403 STORAGE_PROCESSING_ADMIN_REQUIRED; binding/parámetros inválidos 400. Los conflictos de revisión/estado y recursos no visibles conservan códigos/HTTP del catálogo vigente.

results: 200 con DTO público y meta.RequestId, o rechazo compatible sin datos internos.

Autorización: Authorize de clase; la guarda real del servicio exige ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR antes de datos. El permiso histórico por sí solo ya no admite la operación. Actor y ámbito proceden de sesión/configuración.

Validación: DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

Firmas reales:

`ConsultarOperacionAsync(operationId: string, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto>>>`

`ConsultarOperacionAsync(operationId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto>`

## UC-09 — POST /api/document-processing/storage/operations/{operationId}/resume | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

actors: Sesión administrativa con capacidad OPERAR.

preconditions: JWT válido; alias/scope configurados y parámetros públicos válidos. Un identificador ajeno no habilita acceso.

mainFlow: La frontera HTTP valida binding y query, invoca ReanudarOperacionAsync, exige la capacidad específica y ejecuta el caso de uso existente en su ámbito. Proyecta DTO y correlación mediante el contrato vigente.

alternatives: Sin capacidad o con solo permiso histórico: rechazo antes de datos. En comandos idempotentes, replay equivalente conserva la identidad original; en consultas, ausencia/ámbito ajeno conserva el rechazo existente.

errors: 401 sin JWT; 403 STORAGE_PROCESSING_ADMIN_REQUIRED; binding/parámetros inválidos 400. Los conflictos de revisión/estado y recursos no visibles conservan códigos/HTTP del catálogo vigente.

results: 202 Accepted con operationId, statusUrl y Location; la admisión no ejecuta extracción dentro de HTTP. Consultar statusUrl requiere CONSULTAR adicional.

Autorización: Authorize de clase; la guarda real del servicio exige ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR antes de datos. El permiso histórico por sí solo ya no admite la operación. Actor y ámbito proceden de sesión/configuración.

Validación: DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

Firmas reales:

`ReanudarOperacionAsync(operationId: string, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>`

`ReanudarOperacionAsync(operationId: string, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>`

## UC-10 — GET /api/document-processing/storage/documents/{documentId:long}/text | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

actors: Lector documental con IdUsuarioDa y ACL vigente.

preconditions: JWT válido; alias/scope configurados y parámetros públicos válidos. Un identificador ajeno no habilita acceso.

mainFlow: La frontera HTTP invoca ConsultarTextoDocumentoAsync; el servicio resuelve IdUsuarioDa, revalida gabinete/documento y versión vigente antes de entregar o contar resultados.

alternatives: Sin ACL o con revocación persistida, el recurso deja de ser visible con la misma sesión. Una versión física obsoleta no entrega texto anterior; búsqueda filtra antes de contar.

errors: 401 sin JWT; entradas inválidas 400; invisibilidad documental 404 sin revelar existencia. Los fallos internos conservan diagnóstico seguro disponible y correlación.

results: 200 con DTO público y meta.RequestId, o rechazo compatible sin datos internos.

Autorización: Authorize de clase; IdUsuarioDa positivo y ACL persistida de gabinete/documento con prioridad de grupos. Las capacidades administrativas no sustituyen esa autorización.

Validación: DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

Firmas reales:

`ConsultarTextoDocumentoAsync(documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>>>`

`ConsultarTextoDocumentoAsync(documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>`

## UC-11 — GET /api/document-processing/storage/search | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

actors: Lector documental con IdUsuarioDa y ACL vigente.

preconditions: JWT válido; alias/scope configurados y parámetros públicos válidos. Un identificador ajeno no habilita acceso.

mainFlow: La frontera HTTP invoca BuscarTextoGabineteAsync; el servicio resuelve IdUsuarioDa, revalida gabinete/documento y versión vigente antes de entregar o contar resultados.

alternatives: Sin ACL o con revocación persistida, el recurso deja de ser visible con la misma sesión. Una versión física obsoleta no entrega texto anterior; búsqueda filtra antes de contar.

errors: 401 sin JWT; entradas inválidas 400; invisibilidad documental 404 sin revelar existencia. Los fallos internos conservan diagnóstico seguro disponible y correlación.

results: 200 con DTO público y meta.RequestId, o rechazo compatible sin datos internos.

Autorización: Authorize de clase; IdUsuarioDa positivo y ACL persistida de gabinete/documento con prioridad de grupos. Las capacidades administrativas no sustituyen esa autorización.

Validación: DTO con DataAnnotations/IValidatableObject y JsonUnmappedMemberHandling cuando corresponde; filtro local -3000 conserva envelope de binding y rechaza query ajena. El servicio repite validación y comprueba identidad/revisión/política/versión según la ruta.

Firmas reales:

`BuscarTextoGabineteAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto>>>`

`BuscarTextoGabineteAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto>`

El permiso visible del menú ADM_OCR_ALMACENAMIENTO_CONSULTA no concede capacidades API. La vigencia de JWT y el despliegue por perfil se explican en [transición](Implementacion/Transicion.md).
