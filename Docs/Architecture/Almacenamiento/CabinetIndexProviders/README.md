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

El resto del StorageEngine debe operar sobre los campos efectivos, incluyendo validacion de gabinete, `StorageDocumentMetadataAnalyzer`, XML, inventario, workflow log e insercion dinamica.

## Documentos

| Archivo | Proposito |
| --- | --- |
| `01-Requerimientos.md` | Requerimientos funcionales, no funcionales, restricciones y criterios de aceptacion. |
| `02-Arquitectura.md` | Arquitectura objetivo, ubicacion en el flujo real y reglas de responsabilidad. |
| `03-Diagrama-Casos-Uso.md` | Casos de uso y diagrama Mermaid. |
| `04-Diagrama-Clases.md` | Contratos, resolvers, providers, policies y validadores. |
| `05-Diagramas-Secuencia.md` | Secuencia principal y escenarios con integracion/API externa. |
| `06-Diagramas-Estado.md` | Estados de resolucion, construccion, validacion y error. |

## Regla critica

La construccion de indices no debe estar dentro del `begin transaction`.

```text
Construir indices -> fuera de la transaccion
Persistir indices -> dentro de la transaccion
```
