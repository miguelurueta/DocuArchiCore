# Contratos

## HTTP / JSON publico

No hay cambios de contrato HTTP o JSON publico en SCRUM-281.

## Controllers

No se crean ni modifican controllers.

## Swagger

No se modifica Swagger/OpenAPI.

## DTOs publicos

No se modifican DTOs publicos.

## Persistencia

No se crean repositories.

No se modifica SQL.

No se abren transacciones nuevas.

## Contrato interno afectado

El contrato interno afectado es el resultado de merge:

```text
StorageContext.StorageEffectiveCamposIndexacion
```

La salida mantiene el mismo tipo y se endurecen las validaciones previas a su consumo por fases posteriores de almacenamiento.
