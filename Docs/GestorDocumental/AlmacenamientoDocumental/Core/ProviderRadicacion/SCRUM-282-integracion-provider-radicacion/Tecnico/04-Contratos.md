# Contratos

## HTTP/JSON publico

SCRUM-282 no cambia contratos HTTP ni Swagger.

El contrato `CabinetIndexSeed` ya existia en el modelo de almacenamiento. Esta tarea solo conecta el contrato interno al flujo real del servicio.

Los ejemplos completos para frontend quedan documentados en `../Integracion-Frontend/README.md`. Ese documento debe tomarse como contrato operativo para CORRESPO, ESAL, radicado-only, proveedor SII y request tradicional sin provider.

## Contrato interno

`StorageContext` es el contrato interno consumido por el orquestador:

- `StorageCabinetIndexSeed`: seed normalizada desde el request.
- `CabinetIndexProviderContext`: contexto comun y payload especializado para el provider.
- `CabinetIndexResolution`: salida estandar del provider.
- `StorageEffectiveCamposIndexacion`: campos finales que debe consumir el resto del StorageEngine.

## Errores

Los errores Cabinet Index siguen el catalogo `CABIDX_*` y viajan como `StorageValidationException`. El caso de uso los devuelve mediante el patron existente de `AppResponses<T>` con `meta.Status=validation`.

## Campos visibles vs indexables

Los campos visibles para UI y los campos indexables del backend son conceptos distintos:

- UI debe listar campos con metadata visible (`VISIBLE = 1`).
- Storage/provider debe validar contra metadata indexable, que incluye campos reales del gabinete aunque `VISIBLE = 0`.
- `CamposIndexacion=[]` es valido cuando el provider resuelve los campos.
- `ID_TIPODOCUMENTO` corresponde a `Trd.IdTipoDocumento`; se conserva como dato comun del contrato.
