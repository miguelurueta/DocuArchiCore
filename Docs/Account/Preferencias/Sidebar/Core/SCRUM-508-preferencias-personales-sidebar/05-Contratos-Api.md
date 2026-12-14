# Contrato API — SCRUM-508

GET y PUT /api/account/me/preferencias/sidebar. Autenticación JWT y propietario vigente acreditado por el servidor. GET no acepta cuerpo ni query funcional; cualquier query se rechaza. PUT acepta exactamente sidebarColor, sidebarPattern y expectedRevision. Campos duplicados/adicionales, omisiones, null y tipos ambiguos producen 400. El cliente no selecciona propietario ni destino.

Cada operación tiene su propio diagrama de secuencia:

| API | Recorrido con frontera HTTP | Detalle de helpers y errores |
|---|---|---|
| GET `/api/account/me/preferencias/sidebar` | [Consulta, filtros y llamadas del controlador](Diagramas/02-Secuencia-GET.md) | [Correlación, errores y JsonResult](Diagramas/09-Secuencia-GET-Frontera-Errores.md) |
| PUT `/api/account/me/preferencias/sidebar` | [Guardado, filtros y convertidor](Diagramas/02-Secuencia.md) | [Correlación, errores y JsonResult](Diagramas/10-Secuencia-PUT-Frontera-Errores.md) |

Solicitud de ejemplo:

~~~json
{"sidebarColor":"violet","sidebarPattern":"school","expectedRevision":0}
~~~

Colores exactos: blue, violet, lightBlue, sky, white, gray. Patrones exactos: none, school, technology, documents, geometry, nature. Sin normalización de espacios, mayúsculas, CSS o URL. expectedRevision es entero JSON entre 0 y 2147483647.

Sobre: success/message/data/meta/errors. Éxito: HTTP 200 y message OK; data contiene sidebarColor, sidebarPattern, revision y updatedAt. GET sin fila: blue/none/0/null. Persistencia: updatedAt ISO 8601 UTC realmente almacenado. Todas las respuestas controladas incluyen Cache-Control no-store y X-Request-Id igual a meta.RequestId.

| HTTP | message y errors[].Code | Significado |
|---|---|---|
| 400 | SIDEBAR_PREFERENCE_INVALID | Transporte o catálogo inválido |
| 401 | SIDEBAR_PREFERENCE_UNAUTHORIZED | Autenticación ausente, inválida o expirada |
| 403 | SIDEBAR_PREFERENCE_FORBIDDEN | Propósito, contexto, vínculo o vigencia no acreditables |
| 409 | SIDEBAR_PREFERENCE_CONFLICT | Revisión obsoleta o cambio real en revisión máxima |
| 500 | SIDEBAR_PREFERENCE_ERROR | Fallo inesperado o no acreditable |
| 503 | SIDEBAR_PREFERENCE_UNAVAILABLE | Dependencia temporalmente indisponible identificada |

errors[].UserMessage es funcional y seguro. meta.Metadata contiene Stage, Operation y TechnicalDetail; TechnicalCode solo cuando se dispone de clasificación. También puede informar EngineErrorCode/AffectedRows, CommitAttempted/CommitConfirmed y rollback secundario, sin texto privado del proveedor. Los errores conocidos y desconocidos mantienen este contrato en Production.

Creación con revisión cero produce versión uno. Cambio real vigente incrementa una vez; mismo par vigente conserva fechas/revisión. Revisión obsoleta siempre es 409, aunque coincida el par. int.MaxValue admite no cambio y rechaza cambio real. Ante commit incierto o respuesta perdida, consultar GET antes de decidir otra escritura; la API no afirma que nada persistió.

## Autenticación y claims

Claims: uid, emp, mod y defaulalias únicos; usuarioid/sub/NameIdentifier deben ser coherentes cuando están presentes. pur se rechaza para esta capacidad. El catálogo y la fábrica servidor acreditan el destino, y las proyecciones directas acreditan origen y propietario.

## Request, response y códigos

Request PUT: tres campos exactos descritos arriba. Response: AppResponses con cuatro campos data. Codigos HTTP y Codigos Funcionales están asociados en la tabla anterior; el estado efectivo se obtiene del catálogo de la capacidad.

## Compatibilidad y sanitizacion

Compatibilidad: se conserva PropertyNamingPolicy null y AppResponses; no se altera el handler de tipologías fuera de sidebar ni los contratos Swagger históricos. Sanitizacion: solo códigos y textos permitidos antes del truncado; nunca SQL, ex.Message, secretos, rutas o datos personales en response/log. Las pruebas serializadas se ejecutan en Production.
