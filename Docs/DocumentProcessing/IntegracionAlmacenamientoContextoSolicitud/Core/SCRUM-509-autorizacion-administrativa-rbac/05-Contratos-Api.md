# Contratos HTTP y matriz de capacidades — SCRUM-509

Las URLs, DTOs, casing y status existentes se conservan. La siguiente matriz está contrastada con las guardas reales; no supone que una capacidad conceda otra.

| API | Verbo/ruta y autorización declarada | Capacidad / autorización adicional |
|---|---|---|
| A01 | GET /api/document-processing/storage/policy<br>Auth: Authorize | ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR |
| A02 | PUT /api/document-processing/storage/policy<br>Auth: Authorize | ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR |
| A03 | PUT /api/document-processing/storage/pause<br>Auth: Authorize | ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR |
| A04 | GET /api/document-processing/storage/intents<br>Auth: Authorize | ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR |
| A05 | GET /api/document-processing/storage/intents/{intentId:long}<br>Auth: Authorize | ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR |
| A06 | POST /api/document-processing/storage/intents/{intentId:long}/retry<br>Auth: Authorize | ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR |
| A07 | POST /api/document-processing/storage/backfills<br>Auth: Authorize | ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR |
| A08 | GET /api/document-processing/storage/operations/{operationId}<br>Auth: Authorize | ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR |
| A09 | POST /api/document-processing/storage/operations/{operationId}/resume<br>Auth: Authorize | ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR |
| D10 | GET /api/document-processing/storage/documents/{documentId:long}/text<br>Auth: Authorize | IdUsuarioDa y ACL persistida; sin requisito ADM |
| D11 | GET /api/document-processing/storage/search<br>Auth: Authorize | IdUsuarioDa y ACL persistida; sin requisito ADM |

Los comandos aceptados retornan 202, operationId/statusUrl y Location; seguir statusUrl requiere CONSULTAR aunque la admisión solo requiera OPERAR. El 401 se mantiene en el middleware. El 403 conserva errors[].Code=STORAGE_PROCESSING_ADMIN_REQUIRED y el mensaje funcional; RequestId enlaza respuesta y log.

Entradas y salidas realmente obtenidas, sin tokens: [36 intercambios HTTP](Evidencias/Regresion/intercambios-http.json). Son denegaciones de integración HTTP Production con servicio real y dependencias de datos estrictas. No se presentan respuestas positivas inventadas ni estas pruebas como E2E de datos existentes.

La descripción detallada de DTOs/propiedades, parámetros y retornos está en [inventario](04-Funciones.md). Los contratos previos y el cliente TypeScript ilustrativo siguen documentados en [SCRUM-453](../SCRUM-453-politicas-consulta-autorizada/05-Contratos-Api.md); dicho cliente es un ejemplo, no un consumidor productivo confirmado.
