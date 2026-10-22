# Catálogo de códigos

SCRUM-429 · GET /api/gestion-expedientes/{idExpediente} · Implementación integrada en main con CI verificado; despliegue no certificado. El archivo y Jira siguen el flujo nativo.

| Código | HTTP / ubicación | Significado | Etapa / operación | Qué revisar / causa |
|---|---|---|---|---|
| OK | 200 | Lectura satisfecha | — | 31 campos; no cambio persistido |
| EXPEDIENTE_ID_INVALID | 400 | ID no positivo | validación, sin diagnóstico técnico | Revisar ruta enviada |
| EXPEDIENTE_NOT_FOUND | 404 | ID consultado sin fila | lectura, sin Metadata técnica | Comprobar ID y contexto autorizado |
| EXPEDIENTE_READ_FAILED | 400 | Fallo técnico de detalle | Según Metadata | Correlacionar RequestId; no inferir SQL del mensaje público |
| EXPEDIENTE_DETAIL_QUERY_FAILED | 400 / Metadata | Falló SELECT principal | read / read-expediente | Confirmado1054 en Docker; posibles esquema/acceso/timeout |
| EXPEDIENTE_DETAIL_ORGANIZATION_FAILED | 400 / Metadata | Falló lectura de relación | relation / resolve-organization | Confirmado1054 en Docker; revisar esquema/permiso, no confundir con relación ausente |
| EXPEDIENTE_DETAIL_MAPPING_FAILED | 400 / Metadata | No se pudo construir DTO | mapping / map-detail | Probado con doble/null público incompatible; revisar tipos/null de esquema |
| EXPEDIENTE_DETAIL_TECHNICAL_FAILURE | 400 / Metadata | Fallo sin contexto tipado disponible | read / read-expediente | Probado con doble; no atribuir causa desconocida |

Los códigos técnicos no sustituyen errors[].Code. RequestId relaciona respuesta y log, no describe una causa. TechnicalDetail es texto controlado: clasificación de proveedor por número (columna/tabla/acceso/unicidad/integridad/largo/concurrencia), o tipo seguro IO/acceso/timeout/cancelación disponible. Solo columna1054 se indujo en este E2E; las demás clasificaciones se probaron por unidad y no son incidentes confirmados.

EXPEDIENTE_DETAIL_READ_FAILED y EXPEDIENTE_DETAIL_PUBLIC_STATE_MISSING son marcadores internos, no nuevos códigos públicos. El 401 del middleware no se normaliza aquí. No incluir códigos del POST (por ejemplo EXPEDIENTE_CREATE_FAILED) en este catálogo de lectura.

[Salidas reales](evidencias/implementacion/live-detail.json), [fallo conocido HTTP sin Console](evidencias/implementacion/http-known.json) y [matriz de pruebas](07-Pruebas.md).
