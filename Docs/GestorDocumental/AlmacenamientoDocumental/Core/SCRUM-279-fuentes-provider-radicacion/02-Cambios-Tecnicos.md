# Cambios tecnicos

## MiApp.Models

Ruta:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/
```

Archivos:

- `RadicacionCabinetIndexSourceStatus.cs`
- `RadicacionTrdHerenciaResult.cs`

Responsabilidad:

- Estados internos de fuente.
- Resultado tipado de TRD heredable.
- Warnings funcionales.
- Error tecnico controlado.

No contiene DTOs HTTP ni `AppResponses<T>`.

## MiApp.Repository

Ruta:

```text
MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/
```

Archivos:

- `IRadicacionExpedienteValueRepository.cs`
- `IRadicacionDocumentoOrigenIndexRepository.cs`

Responsabilidad:

- Leer datos con `DapperCrudEngine + QueryOptions`.
- Diferenciar `Found`, `NotFound`, `InvalidInput` y `TechnicalError`.
- No aplicar precedencia de negocio.
- No retornar DTOs HTTP.

## MiApp.Services

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/
```

Archivo:

- `IRadicacionCabinetIndexSourceService.cs`

Responsabilidad:

- Orquestar precedencia.
- Validar consistencia runtime.
- Preservar fallback a seed frontend.
- Mantener al provider futuro desacoplado de SQL.

## DocuArchi.Api

Ruta:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

Registros agregados:

- `IRadicacionCabinetIndexSourceService`
- `IRadicacionExpedienteValueRepository`
- `IRadicacionDocumentoOrigenIndexRepository`

No se agregaron registros directos en `Program.cs`.

