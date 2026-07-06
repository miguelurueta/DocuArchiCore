# Observabilidad

## Logs

Los controllers registran:

- `idRespuestaRadicado`
- `usuarioId`
- `alias`
- parametros de paginacion en ruta canonica

El repository registra:

- filas retornadas
- total calculado
- pagina y pageSize
- duracion en ms

## Errores esperados

- `Validation`: claims o parametros invalidos.
- `Security`: acceso denegado.
- `Query`: error de consulta en `ra_anexos_respuesta` o `ra_respuesta_radicado`.

## Datos sensibles

No se exponen rutas fisicas ni stack traces en el service. El contrato solo retorna gabinete/nombre logico de archivo.
