# SCRUM-270 - Gobernanza DI de AlmacenamientoDocumental

## Regla oficial

Los servicios, repositorios, validators, policies, builders, resolvers, hosted services y options de `AlmacenamientoDocumental` se registran en:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

por medio de:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

`Program.cs` no debe contener registros directos de este modulo.

## Frontera de composicion

| Capa | Responsabilidad |
|---|---|
| `Program.cs` | Bootstrap de alto nivel |
| `AddStorageEngine(...)` | Composicion oficial de Storage Engine |
| `AddStorageServices()` | Casos de uso, orquestadores, validators, builders, resolvers y servicios fisicos |
| `AddStorageRepositories()` | Persistencia de almacenamiento documental |
| `AddStorageTemporaryUpload()` | Servicios de carga temporal |
| `AddStorageCabinetIndex()` | Politicas y resolucion de Cabinet Index |
| `AddStorageHostedServices()` | Hosted services exclusivos de Storage Engine |
| `AddStorageOptions()` | Options exclusivas de Storage Engine |

## Validacion estructural

Auditoria esperada sobre `Program.cs`:

```powershell
rg "AlmacenamientoDocumental|TemporaryUpload|CabinetIndex|StorageUploadCleanupHostedService|Configure<Storage" ..\DocuArchi.Api\Program.cs
```

Resultado esperado:

```text
0 coincidencias
```

La unica referencia permitida a la composicion de Storage Engine es:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

## Cobertura agregada

Se agrego `StorageEngineDependencyInjectionTests` para validar por descriptor:

- `IAlmacenarDocumentoUseCase`
- `IDocumentStorageOrchestrator`
- `IStorageTransactionCoordinator`
- `IStorageRouteRepository`
- `IStoragePathResolver`
- `IStorageFolderLegacyPolicy`
- orden de `IStorageValidator`
- `StorageUploadCleanupHostedService`

La prueba no ejecuta logica funcional, no abre DB y no escribe filesystem.

## Validacion

Validaciones SCRUM-270:

```powershell
dotnet build DocuArchiCore.sln
```

Resultado: correcto con warnings existentes.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~StorageDelete|FullyQualifiedName~DeleteDocumento|FullyQualifiedName~EliminarDocumento|FullyQualifiedName~AlmacenarDocumento|FullyQualifiedName~Storage"
```

Resultado:

```text
310 superadas
3 omitidas
0 fallas
```

Los tests internos de Storage fueron alineados al modelo actual con propiedades `Storage*`. Los DTOs publicos conservan su contrato externo.
