# PROMPT-05 - Integracion en orchestrator y politica RADICACION

## Rol

Actua como ingeniero senior .NET. Integra el provider RADICACION en el flujo real de almacenamiento sin mover la transaccion.

## Contexto

La construccion de indices debe ocurrir en `DocumentStorageOrchestrator` antes de `StorageTransactionCoordinator.ExecuteAsync`.

## Tarea

1. Registrar `RadicacionCabinetIndexProvider` en DI.
2. Agregar politica/configuracion para seleccionar el provider cuando el modulo/fuente sea RADICACION.
3. Asegurar esta secuencia:

```text
BuildStorageContext
  -> resolver fuente de indices
  -> construir RequestIndexSeed
  -> ejecutar RadicacionCabinetIndexProvider
  -> merge con reglas RADICACION
  -> StorageContext.EffectiveCamposIndexacion
  -> CabinetIndexValidationService
  -> StorageDocumentMetadataAnalyzer
  -> StorageIdentityReservationCoordinator
  -> StorageTransactionCoordinator.ExecuteAsync
```

4. Confirmar que el camino actual frontend/request sin provider sigue funcionando.
5. Agregar logs o trazabilidad minima del provider seleccionado y fuentes usadas.

## Restricciones

- No abrir transaccion antes del provider.
- No consultar repositorios de provider dentro del transaction coordinator.
- No duplicar validacion de gabinete si ya existe servicio reusable; reutilizarlo.
- No cambiar firmas publicas innecesariamente.

## Criterios de aceptacion

- RADICACION selecciona exactamente un provider.
- La transaccion recibe indices efectivos, no seed ni salida cruda del provider.
- Si no hay provider aplicable o hay mas de uno, falla por configuracion.
- El flujo actual sin provider no se degrada.

