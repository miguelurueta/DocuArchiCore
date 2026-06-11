# SCRUM-267 - Changelog

## 2026-06-11

- Agregado `CabinetIndexSeedEnvelope`.
- Extendidos `AlmacenarDocumentoRequest`, `AlmacenarDocumentoCommand` y
  `StorageContext`.
- Agregados modelos internos de Cabinet Index.
- Agregados servicios base de validation, context builder, policy/provider
  resolution, ownership, effective fields y resolution point.
- Agregado `StorageCabinetIndexProviderPolicyCatalog` configurable desde
  `StorageCabinetIndexProviders:Providers`.
- Refactorizado `StorageCabinetIndexPolicyResolver` para eliminar providers
  hardcodeados.
- Integrado `CabinetIndexResolutionPoint` antes de validacion storage.
- Agregados codigos de error Cabinet Index al catalogo storage.
- Agregadas pruebas unitarias y fixtures E2E.
