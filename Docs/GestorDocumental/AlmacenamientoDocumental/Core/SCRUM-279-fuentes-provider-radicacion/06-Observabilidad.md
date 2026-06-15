# Observabilidad

## Log agregado

`RadicacionCabinetIndexSourceService` registra la resolucion de fuente con:

- `requestId`
- `nombreGabinete`
- `sourceName`
- `found`
- `fieldsResolved`
- `errorCode`

## Campos no registrados

No se registran:

- tokens
- passwords
- connection strings
- contenido documental
- SQL sensible

## Warnings funcionales

Los warnings viajan dentro de `RadicacionTrdHerenciaResult.Warnings`.

Casos:

- Expediente no encontrado.
- Documento origen no disponible en payload.
- Columnas TRD faltantes en metadata de gabinete origen.
- Tipo documental detectado en documento origen, pero ignorado por politica frontend-owned.

