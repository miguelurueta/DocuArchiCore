# Observabilidad

## Correlacion

La evidencia captura:

- `baseUrl`.
- Fecha UTC de ejecucion.
- `requestId` desde `meta.requestId` si el backend lo retorna.
- `metaStatus`.
- HTTP status por escenario.
- Duracion del login.

## Campos Relevantes

| Campo | Fuente | Uso |
|---|---|---|
| `issueKey` | Test | Correlacion SCRUM |
| `baseUrl` | Config E2E | Ambiente probado |
| `discovery.idScript` | DB | Script validado |
| `discovery.campoDestino` | DB | Campo destino real |
| `asignacion.requestId` | API | Trazabilidad backend |
| `negativos.idScriptInvalido.metaStatus` | API | Codigo funcional |

## Fase

| Fase | Evidencia | Error esperado |
|---|---|---|
| `config` | Variables y DB disponibles | Falla por credenciales/connection string ausente |
| `discovery` | Script y registro fuente | Falla si no hay datos vivos |
| `login` | HTTP 200 y duracion | Falla de autenticacion |
| `metadata` | `listaPlantilla` HTTP 200 | Contrato de metadata incorrecto |
| `assignment` | POST HTTP 200 y `requestId` | Error funcional o inesperado |
| `negative-invalid-script` | HTTP 400 | Codigo funcional incorrecto |
| `negative-unauthorized` | HTTP 401/400 | Asignacion permitida sin token |

## Error

Los errores se registran por HTTP status, `metaStatus`, `requestId` y response sanitizado. La evidencia no persiste stack trace ni secreto.

## Sanitizacion

La evidencia no guarda password, token ni connection string. Cualquier token bearer accidental en payload se reemplaza por `Bearer ***`.

## Limitaciones

El endpoint actual no siempre expone duracion por etapa. La prueba mide desde cliente solo en login y registra status/metadata de cada llamada.
