# Cambios Tecnicos

## MiApp.Models

Archivo:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexProviderExecutionContext.cs
```

Cambio:

```csharp
public string? DefaultDbAlias { get; init; }
```

Motivo:

El source service de RADICACION requiere `defaultDbAlias` para consultar fuentes persistentes. El contexto de ejecucion del provider no lo exponia, aunque el `StorageContext` base ya lo tenia.

## MiApp.Services

Archivo:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexProviderExecutionContextBuilder.cs
```

Cambio:

```csharp
DefaultDbAlias = context.DefaultDbAlias
```

Motivo:

Propagar el alias desde el contexto oficial de almacenamiento hacia el contexto especializado de providers.

Archivo:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/RadicacionCabinetIndexProvider.cs
```

Responsabilidad:

- Validar contexto runtime.
- Consumir `IRadicacionCabinetIndexSourceService`.
- Priorizar valores TRD provenientes de fuentes RADICACION.
- Usar seed frontend solo como fallback no bloqueante.
- Mantener `ID_TIPODOCUMENTO` y `TIPODOCUMENTO` como valores propiedad del frontend.
- Retornar `StorageCabinetIndexResolution`.

## DocuArchi.Api

Archivo:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

Cambio:

Registro scoped de:

```text
IStorageCabinetIndexProvider -> RadicacionCabinetIndexProvider
```

Motivo:

`AddStorageEngine(...)` es el punto oficial de composicion DI para Storage Engine. No se agregan registros directos en `Program.cs`.

## DocuArchiCore

Archivos:

```text
tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/RadicacionCabinetIndexProviderTests.cs
tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/RadicacionDependencyInjectionTests.cs
```

Cobertura:

- Resolucion desde fuente.
- Fallback desde seed frontend.
- Tipo documental propiedad del frontend.
- Validaciones runtime.
- Propagacion de `DefaultDbAlias`.
- Registro DI del provider.

