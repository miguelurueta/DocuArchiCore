# Funciones

## `AlmacenarDocumentoUseCase.ExecuteAsync`

Responsable de integrar la resolucion Cabinet Index en el flujo de servicio.

Entradas relevantes:

- `AlmacenarDocumentoRequest.CabinetIndexSeed`
- `AlmacenarDocumentoRequest.CamposIndexacion`
- Bloques comunes usados por el provider: inventario, TRD, expediente, workflow y anexo respuesta.

Salidas relevantes en `StorageContext`:

- `StorageCabinetIndexSeed`
- `CabinetIndexProviderContext`
- `CabinetIndexResolution`
- `StorageEffectiveCamposIndexacion`

## `ShouldResolveCabinetIndex`

Activa la resolucion cuando:

- `StorageContext.StorageCabinetIndexSeed` existe, o
- `StorageContext.Command.StorageCamposIndexacion` tiene elementos.

Esto evita ejecutar validaciones Cabinet Index en requests legacy que no envian seed ni campos.

## `ICabinetIndexResolutionPoint.ResolveAsync`

Punto unico de resolucion existente. Valida seed/policy, arma provider context, resuelve provider, ejecuta `BuildAsync`, valida resolution y consolida campos efectivos.
