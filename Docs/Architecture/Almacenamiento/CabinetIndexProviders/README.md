# Construccion extensible de indices de gabinete

Estado: Exploracion arquitectonica aprobada

Fecha: 2026-06-09

Alcance: StorageEngine / Almacenamiento documental / Gabinetes dinamicos

## Proposito

Este paquete documenta la arquitectura aprobada para construir indices de gabinete antes del almacenamiento transaccional.

La decision central es:

```text
Muchos providers disponibles.
Un solo provider seleccionado por operacion.
Cada provider puede tener parametros propios.
Todos devuelven una salida estandar.
La construccion ocurre fuera del begin transaction.
La persistencia ocurre dentro de StorageTransactionCoordinator.
```

Decision complementaria:

```text
Fuente frontend/request actual:
  Command.CamposIndexacion

Fuente provider:
  StorageCabinetIndexResolution.Fields

Contrato interno comun:
  StorageContext.EffectiveCamposIndexacion
```

Decision adicional aprobada:

```text
Cuando se seleccione un provider, los campos enviados por frontend pueden viajar como valores semilla.
El provider puede usar esos valores para resolver, completar o normalizar indices.
Para los campos que el provider gobierna, prevalece el valor resuelto por el provider.
El resultado final siempre se normaliza en StorageContext.EffectiveCamposIndexacion.
```

Decision de ownership por campo:

```text
La prevalencia provider-wins no es una regla global ciega.
Cada conflicto se resuelve con StorageCabinetIndexProviders:Providers[*].FieldOwnership.
RADICACION protege ID_TIPODOCUMENTO, TIPODOCUMENTO, IdTipoDocumento y NombreTipoDocumento como FrontendOwned.
Los campos de area, serie y subserie de RADICACION usan ProviderOwnedWhenSourceExists.
```

El resto del StorageEngine debe operar sobre los campos efectivos, incluyendo validacion de gabinete, `StorageDocumentMetadataAnalyzer`, XML, inventario, workflow log e insercion dinamica.

## Metadata De Gabinete

La metadata usada por almacenamiento y providers es indexable/backend. Debe listar todos los campos reales del gabinete, incluyendo campos `VISIBLE=0`, porque un campo no visible para UI puede ser llenado por frontend oculto o por backend.

La metadata visible UI es un contrato distinto y debe filtrar `VISIBLE=1`. No se debe usar metadata visible para validar ni persistir `CamposIndexacion` del provider.

## Documentos

| Archivo | Proposito |
| --- | --- |
| `Architecture/` | Documentos base de arquitectura, requerimientos y diagramas. |
| `Prompts/` | Prompts generales de implementacion de Cabinet Index Providers. |
| `Prompts-Radicacion/` | Prompts de implementacion para el primer provider RADICACION y reglas TRD. |
| `Tickets/SCRUMCORE-281/` | Matriz y diagrama de ownership merge para campos gobernados RADICACION. |
| `Tickets/SCRUMCORE-282/` | Decision de integracion service-scoped del provider RADICACION antes del orquestador. |

## Regla critica

La construccion de indices no debe estar dentro del `begin transaction`.

```text
Construir indices -> fuera de la transaccion
Persistir indices -> dentro de la transaccion
```
