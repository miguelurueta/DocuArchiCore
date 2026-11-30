# Integración técnica por endpoint — SCRUM-453

Cada ruta tiene su propio documento: propósito, permisos/headers/flags, flujo, entradas/validaciones, request, response completo, errores, estado del consumidor, ejemplo TypeScript y evidencia. Los once documentos pertenecen a esta implementación y complementan el contrato y la guía general; no cambian las APIs.

Prefijo común: /api/document-processing/storage. Hay nueve rutas administrativas y dos de lectura textual. Elegir el documento por verbo y ruta, no solo por recurso (GET policy y PUT policy son contratos distintos).

| Endpoint | Documento individual | Caso E2E histórico |
|---|---|---|
| GET /api/document-processing/storage/policy | [Consultar política](01-GET-Politica.md) | E2E-01 |
| PUT /api/document-processing/storage/policy | [Actualizar política](02-PUT-Politica.md) | E2E-02 |
| PUT /api/document-processing/storage/pause | [Actualizar pausa operativa](03-PUT-Pausa.md) | E2E-03 |
| GET /api/document-processing/storage/intents | [Listar intenciones](04-GET-Intenciones.md) | E2E-04 |
| GET /api/document-processing/storage/intents/{intentId} | [Consultar intención](05-GET-Intencion.md) | E2E-05 |
| POST /api/document-processing/storage/intents/{intentId}/retry | [Solicitar reintento de intención](06-POST-Reintento.md) | E2E-06 |
| POST /api/document-processing/storage/backfills | [Iniciar backfill](07-POST-Backfill.md) | E2E-07 |
| GET /api/document-processing/storage/operations/{operationId} | [Consultar operación](08-GET-Operacion.md) | E2E-08 |
| POST /api/document-processing/storage/operations/{operationId}/resume | [Reanudar operación](09-POST-Reanudar-Operacion.md) | E2E-09 |
| GET /api/document-processing/storage/documents/{documentId}/text | [Consultar texto del documento](10-GET-Texto-Documento.md) | E2E-10 |
| GET /api/document-processing/storage/search | [Buscar texto en gabinete](11-GET-Busqueda-Texto.md) | E2E-11 |

Para integrar un flujo con varias rutas, consultar también [guía frontend](../06-Documento-Tecnico-Frontend.md). Tipos compartidos: [cliente-storage.ts](../Contratos/cliente-storage.ts). Diccionario: [campos](../Contratos/Diccionario-De-Campos.md). Cambios/persistencia/DI: [03](../03-Cambios-Tecnicos.md). Validación de esta ampliación: [evidencia](../Evidencias/integracion-por-endpoint.json).

Los ejemplos son sintéticos; los IDs/revisiones/perfiles deben provenir del entorno y de las respuestas actuales. No se activa OCR ni se despliega producción al crear estos documentos.

Cada documento incorpora en su sección16 enlaces a cuatro diagramas exclusivos de su endpoint. [Matriz de los44 diagramas](Diagramas/README.md): casos de uso, secuencia, estados/decisiones y clases/contratos. Los seis diagramas generales del SCRUM se conservan como contexto común.
