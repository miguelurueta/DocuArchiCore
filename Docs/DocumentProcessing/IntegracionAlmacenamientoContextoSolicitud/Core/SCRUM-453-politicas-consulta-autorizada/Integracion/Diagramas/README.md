# Diagramas técnicos por endpoint — SCRUM-453

Once rutas, cada una con cuatro vistas propias: caso de uso, secuencia, estados/decisiones y clases/contratos. Son44 diagramas Mermaid nuevos, además de los seis diagramas generales conservados. Cada guía individual enlaza su conjunto.

| Endpoint | Caso de uso | Secuencia | Estados | Clases |
|---|---|---|---|---|
| GET /api/document-processing/storage/policy | [Caso de uso](01-GET-Politica/01-Casos-De-Uso.md) | [Secuencia](01-GET-Politica/02-Secuencia.md) | [Estados y decisiones](01-GET-Politica/03-Estados.md) | [Clases y contratos](01-GET-Politica/04-Clases.md) |
| PUT /api/document-processing/storage/policy | [Caso de uso](02-PUT-Politica/01-Casos-De-Uso.md) | [Secuencia](02-PUT-Politica/02-Secuencia.md) | [Estados y decisiones](02-PUT-Politica/03-Estados.md) | [Clases y contratos](02-PUT-Politica/04-Clases.md) |
| PUT /api/document-processing/storage/pause | [Caso de uso](03-PUT-Pausa/01-Casos-De-Uso.md) | [Secuencia](03-PUT-Pausa/02-Secuencia.md) | [Estados y decisiones](03-PUT-Pausa/03-Estados.md) | [Clases y contratos](03-PUT-Pausa/04-Clases.md) |
| GET /api/document-processing/storage/intents | [Caso de uso](04-GET-Intenciones/01-Casos-De-Uso.md) | [Secuencia](04-GET-Intenciones/02-Secuencia.md) | [Estados y decisiones](04-GET-Intenciones/03-Estados.md) | [Clases y contratos](04-GET-Intenciones/04-Clases.md) |
| GET /api/document-processing/storage/intents/{intentId} | [Caso de uso](05-GET-Intencion/01-Casos-De-Uso.md) | [Secuencia](05-GET-Intencion/02-Secuencia.md) | [Estados y decisiones](05-GET-Intencion/03-Estados.md) | [Clases y contratos](05-GET-Intencion/04-Clases.md) |
| POST /api/document-processing/storage/intents/{intentId}/retry | [Caso de uso](06-POST-Reintento/01-Casos-De-Uso.md) | [Secuencia](06-POST-Reintento/02-Secuencia.md) | [Estados y decisiones](06-POST-Reintento/03-Estados.md) | [Clases y contratos](06-POST-Reintento/04-Clases.md) |
| POST /api/document-processing/storage/backfills | [Caso de uso](07-POST-Backfill/01-Casos-De-Uso.md) | [Secuencia](07-POST-Backfill/02-Secuencia.md) | [Estados y decisiones](07-POST-Backfill/03-Estados.md) | [Clases y contratos](07-POST-Backfill/04-Clases.md) |
| GET /api/document-processing/storage/operations/{operationId} | [Caso de uso](08-GET-Operacion/01-Casos-De-Uso.md) | [Secuencia](08-GET-Operacion/02-Secuencia.md) | [Estados y decisiones](08-GET-Operacion/03-Estados.md) | [Clases y contratos](08-GET-Operacion/04-Clases.md) |
| POST /api/document-processing/storage/operations/{operationId}/resume | [Caso de uso](09-POST-Reanudar-Operacion/01-Casos-De-Uso.md) | [Secuencia](09-POST-Reanudar-Operacion/02-Secuencia.md) | [Estados y decisiones](09-POST-Reanudar-Operacion/03-Estados.md) | [Clases y contratos](09-POST-Reanudar-Operacion/04-Clases.md) |
| GET /api/document-processing/storage/documents/{documentId}/text | [Caso de uso](10-GET-Texto-Documento/01-Casos-De-Uso.md) | [Secuencia](10-GET-Texto-Documento/02-Secuencia.md) | [Estados y decisiones](10-GET-Texto-Documento/03-Estados.md) | [Clases y contratos](10-GET-Texto-Documento/04-Clases.md) |
| GET /api/document-processing/storage/search | [Caso de uso](11-GET-Busqueda-Texto/01-Casos-De-Uso.md) | [Secuencia](11-GET-Busqueda-Texto/02-Secuencia.md) | [Estados y decisiones](11-GET-Busqueda-Texto/03-Estados.md) | [Clases y contratos](11-GET-Busqueda-Texto/04-Clases.md) |

[Índice de integración](../README.md) · [Inventario de diagramas por ruta](indice-diagramas.json). Las vistas de estados distinguen aceptación HTTP, resultado textual y trabajo durable posterior. Las consultas no generan transiciones de jobs.

Las firmas code y las relaciones de clases se validan contra Roslyn; Mermaid verifica sintaxis/nodos. Dependencias anteriores externas al inventario26 se nombran/justifican como contexto, sin fingir código nuevo. Evidencia actual: [diagramas-por-endpoint.json](../../Evidencias/diagramas-por-endpoint.json). Evidencia runtime previa se mantiene separada.
