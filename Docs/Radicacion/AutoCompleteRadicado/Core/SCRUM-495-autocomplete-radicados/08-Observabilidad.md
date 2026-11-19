# Observabilidad — SCRUM-495

## Correlación y respuesta HTTP

El controller normaliza `HttpContext.TraceIdentifier` mediante el mecanismo existente y lo propaga al servicio y a la fábrica de errores. La respuesta serializada expone `meta.RequestId`. Al entrar en la acción se escriben `X-Request-Id` y `Cache-Control: no-store`. El filtro de binding puede responder antes de entrar en la acción: no se garantiza la presencia de esos headers para todos los rechazos. 401/403 los produce la seguridad global y pueden tener cuerpo vacío.

En errores de esta capacidad, `meta.Metadata` contiene `Stage`, `Operation`, `TechnicalCode` y `TechnicalDetail`. La etapa distingue validación/consulta; las operaciones propias son `ValidarSolicitudAutocompleteRadicados` y `ConsultarSugerenciasRadicados`. La metadata es un diagnóstico controlado, visible en Network también bajo Production. No se promete impresión automática en la consola del navegador.

## Causa y sanitización

`DatabaseOperationDiagnostics` conserva la causa principal y secundarias del proveedor/liberación en memoria. `ErroresSugerenciasRadicados` proyecta tipos/códigos conocidos y motivos lógicos permitidos; no serializa objetos de diagnóstico ni lee `Exception.Message`, `ToString` o `Data` para publicarlos. Un código desconocido permanece null y el detalle informa que no se dispone de causa más precisa. Un fallo secundario de Dispose o del logger no sustituye la causa principal.

Los errores de configuración conservan el motivo permitido, incluida marca incoherente. Sólo una indisponibilidad acreditada del proveedor/socket obtiene 503; un timeout genérico o un número ajeno al proveedor no son prueba suficiente. El catálogo completo de estados/códigos está en [05 — Contratos API](05-Contratos-Api.md). `RetryAfterMs` permanece null cuando no se conoce una espera válida.

## Eventos y diagnóstico operativo

El servicio registra duración de la búsqueda y correlación. La fábrica emite advertencias estructuradas con `stage`, `operation`, `errorCode`, `metaStatus`, `durationMs`, `usuarioId` resuelto cuando existe y `requestId`. No registra texto de búsqueda, SQL, cadenas de conexión, rutas, stack, mensajes de excepciones ni contenido personal/documental. Se reutiliza ILogger y su configuración existente; no se añade un sink, métrica ni panel de producción.

Ante un fallo, usar HTTP y `errors[].Code`, correlacionar `meta.RequestId` con el log permitido y comprobar `Stage/Operation/TechnicalCode/TechnicalDetail`. No decidir por el texto funcional de `message`. Una lista vacía 200 significa ausencia de coincidencias; 409 y 500 de configuración requieren tratamiento de fallo.

## Evidencia y límites

Las [67 pruebas controladas](Evidencias/pruebas-controladas.json) verifican HTTP serializado Production, causas conocidas/desconocidas/nulas, sanitización, correlación y logger secundario. La [E2E real actual de entrada/salida](Evidencias/e2e-real-entrada-salida.json) registra login, HTTP y correlación con datos locales. Las [muestras actuales sanitizadas](Evidencias/muestras-http-entrada-salida-sanitizadas.json) conservan éxitos reales de ambas direcciones. La [captura histórica](Evidencias/muestras-http-sanitizadas.json) conserva el error de configuración saliente anterior al ajuste autorizado. La revisión por ERR-01 a ERR-08 se encuentra en `architecture-review.json` de OpenSpec; sus referencias se actualizan a esta carpeta sin fabricar ejecuciones nuevas.

Las duraciones locales de [07 — Pruebas](07-Pruebas.md) son observaciones de ese volumen y entorno. No constituyen SLA, monitorización IIS ni prueba de carga. No se añadieron tareas a CI para la validación documental.
