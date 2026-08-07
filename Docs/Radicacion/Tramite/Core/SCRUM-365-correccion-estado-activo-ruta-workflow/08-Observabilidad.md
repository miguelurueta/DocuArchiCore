# Observabilidad

El servicio registra el evento estructurado `radicacion_estado_activo` con:

| Campo | Propósito |
|---|---|
| `requestId` | Correlación de la petición. |
| `usuarioId` | Usuario autenticado que consulta. |
| `durationMs` | Duración de la operación. |
| `errorCode` | Código funcional o `null` en éxito normal. |
| `metaStatus` | Resultado operativo expuesto en `meta.status`. |

Valores relevantes de `errorCode`: `RADICACION_ACTIVO_WORKFLOW_ALIAS_UNAVAILABLE` y
`RADICACION_ACTIVO_WORKFLOW_ROUTE_UNRESOLVED`.

## Fase y log

La fase de este log es `estado-activo`; el mismo evento cubre resolución documental y
resolución de ruta Workflow. Ante error controlado, `errorCode` identifica la condición y
`metaStatus` permite distinguir alias no disponible de ruta no resuelta sin registrar la
excepción, SQL ni datos sensibles.

No se registran JWT, encabezados Authorization, aliases, contraseñas, cadenas de conexión,
SQL, contenido documental ni excepciones crudas.
