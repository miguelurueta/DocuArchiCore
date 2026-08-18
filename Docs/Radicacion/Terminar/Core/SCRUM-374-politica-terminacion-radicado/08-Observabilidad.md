# Observabilidad

Cada respuesta incluye `meta.requestId`. Este identificador es el único dato que debe compartir soporte para correlacionar una incidencia.

## Señales recomendadas al activar el piloto

| Señal | Uso |
|---|---|
| Conteo por `AppError.Code` | Detectar configuración inválida, denegaciones y capacidad Workflow ausente. |
| Latencia de la consulta | Separar lectura DA de resolución Workflow. |
| Proporción por `mode` | Validar que la matriz real coincide con la configuración esperada. |
| `requestId` en logs de borde y adaptador | Trazar un único intento sin exponer tokens o aliases. |

No registrar tokens de preview, datos de destino, SQL, credenciales ni el contenido de excepciones. Los errores de P00 son sanitizados deliberadamente.

## Fase de registro

Registrar `fase=policy-read` y, cuando exista el adaptador, `fase=workflow-preview`. Cada log debe incluir `requestId`, `errorCode`, `metaStatus` y duración, sin información sensible.
