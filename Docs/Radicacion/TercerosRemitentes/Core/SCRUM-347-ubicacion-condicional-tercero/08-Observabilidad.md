# Observabilidad

## requestId

Los endpoints usan `HttpContext.TraceIdentifier` o un GUID alterno. Los errores se construyen con `TercerosPlantillaValidacionErrorResponseFactory` e incluyen `meta.RequestId`.

## fase

Los codigos funcionales separan fases:

- `ubicacion`
- `claims`
- `configuration`
- `repository`
- `unexpected`

## error

Errores controlados:

- `TERCEROS_UBICACION_VALIDATION`
- `TERCEROS_UBICACION_CLAIM_REQUIRED`
- `TERCEROS_UBICACION_DISABLED`
- `TERCEROS_UBICACION_CAMPO_NO_CONFIGURADO`
- `TERCEROS_UBICACION_REPOSITORY_ERROR`
- `TERCEROS_UBICACION_UNEXPECTED`

## log

El service registra exito de metadata y opciones con:

- `requestId`
- `usuarioId`
- `idScript`
- campo consultado
- cantidad de resultados

No debe registrar tokens, connection strings, SQL sensible ni contenido documental.
