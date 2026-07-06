# Observabilidad

## Campos Relevantes

- `requestId`
- metodo HTTP
- ruta
- usuario autenticado por claim
- alias por claim
- total de filas cuando aplica
- error code funcional cuando aplica

## Restricciones

No se debe registrar:

- JWT
- Authorization header
- passwords
- connection strings
- SQL completo con datos sensibles
- contenido documental

## Evidencia De Operacion

El E2E real genera evidencia JSON con:

- URL base
- timestamp UTC
- status de login
- status por escenario
- columnas retornadas
- total y pageSize
- primer registro funcional sin secretos

Ruta:

`Tools/e2e-agent/reports/scrum-318-pendientes-radicacion-live/summary.json`

## Errores

El controller retorna error sanitizado para fallos inesperados mediante codigo `RADICACION_PENDIENTES_ERROR` y `requestId`.

## Riesgo Observado Y Corregido

Durante E2E real se encontro ambiguedad SQL en filtros con join. Se corrigio calificando condiciones sobre `ra_rad_estados_modulo_radicacion` y manteniendo parametros.

