# SCRUMCORE-282 - Integracion service-scoped RADICACION

## Decision

El punto de integracion de Cabinet Index para RADICACION queda en `AlmacenarDocumentoUseCase`, despues de construir `StorageContext` y antes de ejecutar `IDocumentStorageOrchestrator`.

## Motivo

Esta ubicacion garantiza que:

- la resolucion ocurre fuera de la transaccion,
- el orquestador recibe un unico `StorageContext` enriquecido,
- no se duplica provider execution context,
- controllers, endpoints, physical executor y repositories quedan intactos.

## Flujo

```text
Request -> BuildStorageContext -> CabinetIndexResolutionPoint -> DocumentStorageOrchestrator
```

## Compatibilidad

Requests legacy sin `CabinetIndexSeed` ni `CamposIndexacion` no invocan Cabinet Index. Requests con seed RADICACION usan el pipeline existente de policy, provider, validation y effective fields.

## Evidencia

- `AlmacenarDocumentoUseCaseTests`
- `CabinetIndexContractAndFlowTests`
- Docs de SCRUM-282 en `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-282-integracion-provider-radicacion/`
