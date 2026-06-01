## Why

SCRUM-233 busca explicar con evidencia la latencia alta observada en pruebas reales de concurrencia del almacenamiento documental.

El agente E2E ejecuto carga ligera sobre `POST /api/gestor-documental/almacenamiento` con 20 usuarios y multiples iteraciones. El resultado funcional fue estable: 300/300 requests exitosos, 0 HTTP 500, 0 timeouts y 0 rate limit. Sin embargo, el POST final presento p95 aproximado entre 10s y 12.8s, con promedio entre 6.8s y 8.6s.

La hipotesis inicial es contencion por gabinete, disco, transaccion, expediente o XML cuando varias peticiones trabajan sobre recursos similares. Antes de optimizar, el sistema debe medir con precision cada etapa critica.

## What Changes

- Instrumentar observabilidad de performance por etapas en el flujo de almacenamiento documental.
- Medir `durationMs` con logs estructurados usando `ILogger<T>` y `Stopwatch`.
- Correlacionar cada medicion con `requestId`, `nombreGabinete`, `usuarioId`, `idAlmacen`, `idExpediente`, `disco` y `carpeta` cuando existan.
- Cubrir el flujo `Controller -> UseCase -> Orchestrator -> Validation -> Metadata -> Transaction -> Physical -> XML expediente`.
- Medir locks y secciones internas de transaccion para ubicar esperas o contencion.
- Mantener intacto el contrato API, reglas de negocio, AppResponses, error mapping y comportamiento funcional.
- Dejar documentada la forma de repetir la prueba `flow:load` y consolidar una tabla por stage con promedio, p95 y maximo.

## Capabilities

### New Capabilities

- `jira-scrum-233`: Observabilidad tecnica de performance para almacenamiento documental.

### Modified Capabilities

- Ninguna capacidad funcional cambia. El cambio agrega medicion interna y evidencia operativa sin modificar el resultado de negocio.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-233
- OpenSpec change path: `openspec/changes/scrum-233-observabilidad-almacenamiento/`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- API impactada: `POST /api/gestor-documental/almacenamiento`
- Repos con codigo esperado:
  - `DocuArchi.Api`: instrumentacion del controller.
  - `MiApp.Services`: instrumentacion de use case, orchestrator, validation, metadata, transaction, physical y XML.
  - `DocuArchiCore`: coordinacion OpenSpec, documentacion y evidencia.
- Repos sin cambio esperado:
  - `MiApp.DTOs`: no debe cambiar contrato.
  - `MiApp.Repository`: no se deben cambiar queries/indices sin evidencia posterior.
  - `MiApp.Models`: no se esperan modelos persistentes nuevos.

## Out Of Scope

- No optimizar todavia el flujo.
- No eliminar reglas de negocio.
- No cambiar contrato frontend/API.
- No agregar colas/background jobs.
- No hacer OpenTelemetry o Application Insights obligatorio.
- No cambiar indices DB, aislamiento transaccional o XML sin evidencia.
- No exponer rutas fisicas, secretos, JWT, passwords, connection strings o stacktrace en responses.
