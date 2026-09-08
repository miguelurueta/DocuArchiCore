# Observabilidad

## Logs locales de E2E

Durante la validacion real se inicio la API local y se redireccionaron logs a:

```txt
Tools/e2e-agent/reports/scrum-327-rotulo-radicacion-pdf-live/api.stdout.log
Tools/e2e-agent/reports/scrum-327-rotulo-radicacion-pdf-live/api.stderr.log
```

## Trazas funcionales

El endpoint no retorna detalles SQL ni excepciones internas. Los errores se expresan con codigos funcionales:

- `RADICACION_ROTULO_VALIDATION`
- `RADICACION_ROTULO_NOT_FOUND`
- `RADICACION_ROTULO_TEMPLATE_NOT_FOUND`
- `RADICACION_ROTULO_DYNAMIC_DATA_ERROR`
- `RADICACION_ROTULO_PDF_INVALID`
- `RADICACION_ROTULO_REPOSITORY_ERROR`

## Evidencia JSON

Los reportes E2E capturan:

- URL base.
- Fecha UTC de ejecucion.
- Id de estado radicado usado.
- Estado HTTP.
- Duracion por solicitud.
- `Content-Type`.
- `Content-Disposition`.
- Validacion de encabezado `%PDF`.
- Estadisticas de concurrencia.

