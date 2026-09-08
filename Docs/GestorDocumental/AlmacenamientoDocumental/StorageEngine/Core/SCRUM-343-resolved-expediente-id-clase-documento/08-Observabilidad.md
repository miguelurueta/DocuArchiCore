# Observabilidad

## requestId

El flujo conserva `requestId` en logs de API, use case, provider, validacion, transaccion y fase fisica.

## fase

Las fases relevantes son:

- `usecase.cabinetIndexResolution`
- `usecase.cabinetIndexResolvedExpedienteFallback`
- `validation.ExpedienteUnidadRulesValidator`
- `transaction.expedienteUnidad`
- `transaction.indiceElectronico`
- `transaction.anexoRespuesta`
- `physical.updateExpedienteXml`

## log

Log agregado para fallback:

```text
CabinetIndex IdClaseDocumento fallback aplicado requestId=... usuarioId=... fase=CabinetIndex stage=usecase.cabinetIndexResolvedExpedienteFallback durationMs=0 provider=RadicacionCabinetIndexProvider nombreGabinete=CORRESPO idExpediente=576 idClaseDocumento=70 source=StorageTrd.IdTipoDocumento metaStatus=fallback errorCode=(null)
```

## error

El fix evita `EXP_CLASE_REQUIRED` cuando existe fallback TRD valido. Si no hay TRD valido, se conserva el error funcional existente del StorageEngine.

## Sanitizacion

No se registran tokens, passwords, connection strings, SQL sensible, rutas fisicas sensibles ni contenido documental.
