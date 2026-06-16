# Cambios Tecnicos

## Rutas modificadas

| Repo | Ruta | Cambio |
|---|---|---|
| MiApp.Services | `Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexEffectiveFieldsService.cs` | Agrega validaciones de duplicados, nombres vacios, resultado efectivo vacio y campos obligatorios vacios. |
| DocuArchi.Api | `appsettings.json` | Extiende `StorageCabinetIndexProviders:Providers[*].FieldOwnership` para campos TRD RADICACION. |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/CabinetIndexContractAndFlowTests.cs` | Agrega pruebas focales de ownership, fallback, provider-wins y errores controlados. |

## Matriz de ownership

| Campo | Estrategia |
|---|---|
| `ID_TIPODOCUMENTO` | `FrontendOwned` |
| `TIPODOCUMENTO` | `FrontendOwned` |
| `IdTipoDocumento` | `FrontendOwned` |
| `NombreTipoDocumento` | `FrontendOwned` |
| `ID_AREA` | `ProviderOwnedWhenSourceExists` |
| `ID_SERIE` | `ProviderOwnedWhenSourceExists` |
| `ID_SUB_SERIE` | `ProviderOwnedWhenSourceExists` |
| `NOMBREAREA` | `ProviderOwnedWhenSourceExists` |
| `NOMBRESERIE` | `ProviderOwnedWhenSourceExists` |
| `NOMBRESUBSERIE` | `ProviderOwnedWhenSourceExists` |

## Matriz de precedencia

| Estrategia | Seed/frontend | Provider | Resultado |
|---|---|---|---|
| `FrontendOwned` | Con valor | Con valor distinto | Conserva seed y registra warning. |
| `ProviderOwned` | Con valor | Con valor distinto | Conserva provider. |
| `ProviderOwnedWhenSourceExists` | Con valor | Con valor | Conserva provider. |
| `ProviderOwnedWhenSourceExists` | Con valor | Sin valor | Conserva seed y registra warning. |
| `FailOnConflict` | Con valor | Con valor distinto | Falla con `CABIDX_EFFECTIVE_FIELDS_INVALID`. |

## Decisiones

- La excepcion RADICACION vive en policy/configuracion, no en ramas hardcodeadas del merge generico.
- Las validaciones usan `CabinetIndexStorageValidation` y `CabinetIndexErrorCatalog`.
- La salida final sigue siendo `StorageContext.StorageEffectiveCamposIndexacion`.
