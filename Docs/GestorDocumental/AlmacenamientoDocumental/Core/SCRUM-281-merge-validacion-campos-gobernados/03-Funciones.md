# Funciones

## CabinetIndexEffectiveFieldsService.Build

Nombre: `Build`

Ruta: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexEffectiveFieldsService.cs`

Repo: `MiApp.Services`

Responsabilidad: construir los campos efectivos desde campos seed, resolution del provider y policy de ownership.

Parametros:

| Parametro | Descripcion |
|---|---|
| `StorageContext context` | Contexto de almacenamiento con command y campos seed. |
| `StorageCabinetIndexResolution? resolution` | Resultado ya construido por provider. Puede ser null cuando no hay seed/provider. |
| `StorageCabinetIndexProviderPolicy? policy` | Politica de ownership del provider. |

Retorno: `CabinetIndexEffectiveFieldsResult`

Errores:

| Codigo | Caso |
|---|---|
| `CABIDX_EFFECTIVE_FIELDS_INVALID` | Command ausente, campo seed sin nombre, duplicado seed/provider, campo provider sin nombre, resultado efectivo vacio o campo obligatorio vacio. |

Validaciones agregadas:

- seed field sin nombre logico;
- seed field duplicado;
- provider field sin nombre logico;
- provider field duplicado;
- resultado efectivo vacio;
- campo obligatorio vacio.

Pruebas que la cubren:

- `EffectiveFields_ShouldKeepFrontendOwnedRadicacionTypeFields`
- `EffectiveFields_ShouldKeepFrontendOwnedRadicacionTypeName`
- `EffectiveFields_ShouldUseProviderOwnedWhenSourceExists`
- `EffectiveFields_ShouldUseSeedFallbackWhenConditionalProviderHasNoValue`
- `EffectiveFields_ShouldKeepProviderWinsForNonRadicacionProviderOwnedField`
- `EffectiveFields_ShouldRejectDuplicateSeedFields`
- `EffectiveFields_ShouldRejectDuplicateProviderFields`
- `EffectiveFields_ShouldRejectRequiredEmptyField`

## StorageCabinetIndexProviders configuration

Ruta: `DocuArchi.Api/appsettings.json`

Responsabilidad: declarar `FieldOwnership` para RADICACION sin hardcodear reglas en el merge.

Campos nuevos configurados:

- `ID_AREA`
- `ID_SERIE`
- `ID_SUB_SERIE`
- `NOMBREAREA`
- `NOMBRESERIE`
- `NOMBRESUBSERIE`
