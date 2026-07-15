# Funciones

## Prueba E2E SCRUM-325

Archivo:

```text
Tools/e2e-agent/test/scrum325ContextHistoryDocumentProcessingCloseout.live.e2e.test.js
```

Responsabilidades:

- Cargar configuracion local de `Tools/e2e-agent/config.local.json` o `E2E_CONFIG`.
- Obtener JWT real con `E2E_USER` y `E2E_PASSWORD`.
- Validar permiso operativo en el token.
- Ejecutar la API administrativa existente de indexacion documental.
- Consultar MySQL con `Tools/e2e-agent/src/mysqlQuery.ps1`.
- Validar correlacion por `operationId`.
- Descubrir varios fixtures reales desde `ra_context_history_document_index` o usar `SCRUM325_ID_RESPUESTA_RADICADOS`.
- Esperar que jobs OCR/Office/DocProc salgan de estados no terminales.
- Ejecutar concurrencia controlada con `SCRUM325_CONCURRENCY`.
- Emitir resumen JSON de evidencia sin imprimir texto documental ni rutas fisicas.

## Parametros relevantes

- `RUN_SCRUM325_LIVE_E2E=1`: habilita ejecucion real.
- `SCRUM325_ID_RESPUESTA_RADICADO`: fixture de respuesta historica.
- `SCRUM325_MYSQL_CONNECTION_STRING`: conexion MySQL.
- `SCRUM325_REQUIRED_PERMISSION`: permiso esperado en JWT.
- `SCRUM325_INCLUDE_OCR=1`: habilita OCR en la solicitud cuando el ambiente lo soporta.
- `SCRUM325_ID_RESPUESTA_RADICADOS`: lista separada por coma para fijar varios fixtures reales.
- `SCRUM325_MIN_FIXTURES`: minimo de fixtures requeridos, por defecto `2`.
- `SCRUM325_WORKER_WAIT_MS`: tiempo maximo de espera de workers, por defecto `300000`.
- `SCRUM325_CONCURRENCY`: numero de corridas concurrentes, por defecto `2`.
- `SCRUM325_REQUIRE_READY=0`: permite validar solo terminalidad/trazabilidad cuando el ambiente no tiene fixture que genere `ready`; el cierre completo debe dejarlo sin esta excepcion.
