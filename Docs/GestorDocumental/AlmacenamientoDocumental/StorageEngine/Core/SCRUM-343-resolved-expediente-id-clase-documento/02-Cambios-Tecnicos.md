# Cambios Tecnicos

## Funcion Modificada

`AlmacenarDocumentoUseCase.ApplyResolvedExpedienteFromCabinetIndex`

Responsabilidad: aplicar al command el expediente resuelto por CabinetIndex antes de entrar al orquestador de almacenamiento.

## Funcion Nueva

`CompleteResolvedExpedienteClaseDocumentoFromTrd`

Parametros:

- `StorageContext context`: contexto de almacenamiento con command, usuario, gabinete y resolucion CabinetIndex.
- `StorageExpedienteInputModel resolved`: expediente resuelto por provider.

Retorno:

- `StorageExpedienteInputModel`: el mismo expediente si ya tiene clase documental o si no hay TRD valido; un clon con `IdClaseDocumento = StorageTrd.IdTipoDocumento` si aplica fallback.

Errores:

- No lanza errores nuevos.
- Si no hay fallback valido, conserva el comportamiento existente y permite que validadores existentes decidan.

## Regla Legacy Ajustada

`ExpedienteUnidadLegacyService.ExecuteAsync`

Antes se consultaba `UNIDAD_CONSERVA` para todo plan con expediente o unidad. El E2E real mostro que para un plan solo con `IdExpediente` y sin `IdUnidadConservacion`, `UNIDAD_CONSERVA` no es necesaria para actualizar folios del expediente.

Nueva regla:

- Si `TieneUnidadConservacion = true`, `UNIDAD_CONSERVA` sigue siendo obligatoria y debe resolver `DIGITALIZADO` o `ELECTRONICO`.
- Si `TieneUnidadConservacion = false`, el flujo conserva `UnidadConservaTipo = Ninguna` y no falla por `Tipo de unidad de conservación no determinado`.

## Prioridad

1. `StorageExpediente.IdClaseDocumento` enviado por request.
2. `ResolvedExpediente.IdClaseDocumento` resuelto por provider.
3. `StorageTrd.IdTipoDocumento` como fallback.

## Observabilidad

El fallback emite log informativo con `requestId`, `usuarioId`, `stage`, `durationMs`, provider, gabinete, `idExpediente`, `idClaseDocumento`, `source=StorageTrd.IdTipoDocumento` y `metaStatus`.

No se registran tokens, passwords, connection strings, SQL sensible ni contenido documental.
