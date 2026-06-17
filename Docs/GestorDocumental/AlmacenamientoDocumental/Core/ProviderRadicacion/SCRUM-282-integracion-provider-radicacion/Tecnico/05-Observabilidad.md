# Observabilidad

## Etapa nueva

`AlmacenarDocumentoUseCase` mide la resolucion con:

```text
usecase.cabinetIndexResolution
```

La etapa usa `StorageStageTimer.MeasureAsync` y comparte `StoragePerfContext` con el resto del caso de uso:

- `RequestId`
- `NombreGabinete`
- `UsuarioId`
- `IdExpediente`

## Logs existentes

`CabinetIndexResolutionPoint` conserva logs de:

- request sin seed,
- resolution exitosa,
- warnings de merge/ownership.

## Errores

Los errores se registran por `LogStorageError` del caso de uso como `StorageValidationFailed`, manteniendo sanitizacion del mensaje publico.
