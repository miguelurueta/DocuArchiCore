# SCRUM-219 — Metadata

## Cambio OpenSpec

- Change: `scrum-219-implementacion-eliminacion-fisica-docume`
- PR coordinador: `DocuArchiCore#296`

## Repos impactados

- `MiApp.Models`
  - `StorageDeletePhysicalResult` (nuevo)
  - `StorageDeleteMutationReport` (+`Carpeta`)
  - `StorageDeleteTransactionResult` (+`PhysicalResult`)

- `MiApp.Services`
  - Orquestador delete actualizado (`DB + Physical`)
  - Nuevos servicios físicos, compensación y auditoría
  - `StorageDeleteTransactionCoordinator` reporta carpeta física

- `DocuArchi.Api`
  - Registro DI de nuevos servicios de fase física

- `DocuArchiCore`
  - OpenSpec refinado
  - pruebas focales y documentación técnica SCRUM-219

## Riesgos residuales

- Estrategia de compensación actual en SCRUM-219 es operativa (registro de inconsistencia), no reversión de negocio DB.
- Cobertura de artefactos adicionales fuera de `DIG/FXL` queda sujeta a siguientes iteraciones si aparecen nuevas variantes legacy.
