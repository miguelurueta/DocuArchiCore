# PROMPT ARQUITECTONICO - TECHDEBT

# SCRUMCORE-[ID] - EXTRAER DI DE STORAGE ENGINE DESDE Program.cs A AddStorageEngine

# (ENTERPRISE FINAL - Dependency Injection Governance + Storage Engine Modularization + No Functional Change)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto Senior .NET / Backend Enterprise responsable de refactor estructural controlado de composicion de dependencias.

Tu responsabilidad es extraer del archivo:

```text
DocuArchi.Api/Program.cs
```

los registros DI relacionados con:

- AlmacenamientoDocumental
- EliminarDocumento

y centralizarlos en un extension method oficial del Storage Engine.

Debes preservar al 100%:

- comportamiento funcional observable
- endpoints
- contratos HTTP
- contratos JSON
- AppResponses
- SQL
- reglas de negocio
- feature flags
- orden funcional
- lifetimes actuales
- pruebas existentes

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actualmente `Program.cs` contiene demasiados registros DI directos.

Esto genera deuda tecnica por:

- crecimiento excesivo del bootstrap
- alto riesgo de conflictos de merge
- baja mantenibilidad
- dificultad para revisar cambios por modulo
- ausencia de frontera clara de composicion

El bloque de Storage Engine incluye:

```text
GestorDocumental/AlmacenamientoDocumental
GestorDocumental/EliminarDocumento
```

Ambos pertenecen al mismo bounded context operativo.

Nota SCRUM-270:

Si al iniciar la implementacion ya existe:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

y `Program.cs` ya llama:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

no reescribir la composicion desde cero. En ese caso el cambio debe tratarse como refactor controlado de verificacion y cierre:

- auditar que no queden registros directos Storage/Delete en `Program.cs`;
- validar que todos los registros obligatorios esten en `AddStorageEngine(...)`;
- preservar lifetimes y orden;
- agregar pruebas de descriptors;
- documentar la regla de gobernanza;
- activar o diferir explicitamente el guard futuro.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

con:

```csharp
public static IServiceCollection AddStorageEngine(
    this IServiceCollection services,
    IConfiguration configuration)
```

y mover alli los registros DI actuales de:

- AlmacenamientoDocumental
- EliminarDocumento
- Storage Physical Infrastructure
- TemporaryUpload
- CabinetIndex
- Storage Repositories
- Delete Repositories
- Delete Restrictions
- Delete Transaction/Orchestration/Physical Services

`Program.cs` debe quedar con:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRINCIPIO ARQUITECTONICO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

`Program.cs` debe actuar unicamente como:

```text
Bootstrap de alto nivel
```

Toda la composicion del Storage Engine debe vivir en:

```text
StorageServiceCollectionExtensions.cs
```

PROHIBIDO:

- duplicar registros
- registrar servicios Storage en `Program.cs`
- registrar servicios Delete en `Program.cs`

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES CRITICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PROHIBIDO:

- cambiar endpoints
- cambiar rutas
- cambiar contratos JSON
- cambiar DTOs publicos
- cambiar AppResponses
- cambiar SQL
- cambiar nombres de tablas
- cambiar reglas de negocio
- cambiar orden funcional
- cambiar lifetimes DI salvo justificacion explicita
- activar/desactivar feature flags
- modificar `STORAGE_ENGINE_V2`
- modificar `DELETE_STORAGE_ENGINE_V2`
- introducir Entity Framework
- crear infraestructura paralela
- dividir funcionalmente `EliminarDocumento`
- refactorizar coordinadores/repositorios
- mover logica de negocio a `Program.cs`
- dejar registros duplicados

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ALCANCE

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Mover unicamente composicion DI.

NO modificar logica interna de:

```text
AlmacenarDocumentoUseCase
DocumentStorageOrchestrator
StorageTransactionCoordinator
StorageDeleteTransactionCoordinator
StorageDeleteRestrictionPipeline
StorageDeletePhysicalExecutor
DeleteDocumentoController
EliminarDocumentoUseCase
```

Permitido:

- namespaces
- usings
- wiring DI

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ESTRUCTURA ESPERADA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

Estructura minima:

```csharp
public static class StorageServiceCollectionExtensions
{
    public static IServiceCollection AddStorageEngine(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddStorageDocumentPersistence(configuration);
        services.AddStorageDocumentServices();
        services.AddStorageDeleteServices();
        services.AddStorageTemporaryUpload(configuration);
        services.AddStorageCabinetIndex(configuration);
        services.AddStoragePhysicalInfrastructure();
        services.AddStorageHostedServices();

        return services;
    }
}
```

La agrupacion interna puede ajustarse si el codigo real lo requiere.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## MATRIZ OBLIGATORIA DE REGISTROS DI

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Antes de mover registros generar:

| Servicio | Implementacion | Lifetime Anterior | Lifetime Nuevo | Metodo Destino |
|----------|----------------|-------------------|----------------|----------------|

Reglas:

- Lifetime anterior = Lifetime nuevo
- Si cambia un lifetime, detener implementacion
- Ningun registro puede perderse
- Ningun registro puede duplicarse

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGISTROS A MOVER - ALMACENAMIENTO DOCUMENTAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Mover todos los registros relacionados con:

```text
MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental
MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental
```

Incluyendo:

```text
IAlmacenarDocumentoUseCase
IDocumentStorageOrchestrator
IStorageTransactionCoordinator
IStorageValidationPipeline
IStorageValidator
IStorageAnexoRespuestaValidator
IStorageAnexoRespuestaErrorFactory
IStorageAnexoRespuestaMutationReportBuilder
IStoragePreindexResolver
IStoragePreindexReader
IStoragePreindexIntegrator
IStorageGabineteMetadataProvider
IStorageDocumentMetadataAnalyzer
IStoragePageCountReader
IStorageOptionsResolver
IStorageIdentityReservationCoordinator
IStorageIdentityAllocator
IStorageIdentityPolicy
IStorageDiskQuotaPolicy
IIndiceElectronicoCalculator
IIndiceElectronicoBuilder
IExpedienteUnidadLegacyBuilder
IExpedienteUnidadLegacyService
IExpedienteIndiceXmlBuilder
IExpedienteIndiceXmlWriter
IExpedienteIndiceXmlService
IInventarioDocumentalBuilder
IStoragePlanBuilder
IStorageXmlBuilder
IStoragePhysicalPathService
IStorageFolderLegacyPolicy
IStoragePathResolver
IStorageFileWriter
IStorageXmlWriter
IStorageCompensationManager
IStorageDbCompensationService
IStoragePhysicalPhaseExecutor
IWorkflowStorageLogBuilder
IWorkflowStorageLogService
IStorageDescriptorResolver
IStorageExtensionResolver
IStorageNamingService
```

Repositorios minimos:

```text
IGabineteStorageRepository
IInventarioDocumentalRepository
IExpedienteRepository
IExpedienteLegacyRepository
IUnidadConservacionLegacyRepository
IClaseDocumentoLegacyRepository
IExpedienteIndiceXmlRepository
IUnidadConservacionRepository
IIndiceElectronicoRepository
IWorkflowStorageLogRepository
ILogDocuarchiRepository
IStorageDbCompensationRepository
ISystemStorageRepository
IStorageSystemOptionsRepository
IStorageRouteRepository
IStorageDiskQuotaRepository
IStorageGabineteMetadataRepository
IStorageDescriptorCatalogRepository
IStorageExtensionRepository
IRespuestaRadicadoAnexoWriteRepository
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGISTROS A MOVER - ELIMINAR DOCUMENTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Mover todos los registros relacionados con:

```text
MiApp.Services.Service.GestorDocumental.EliminarDocumento
MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento
```

Incluyendo:

```text
IEliminarDocumentoUseCase
IStorageDeleteLookupRepository
IStorageDeleteWriteRepository
IWorkflowDeleteRelationRepository
IStorageDeleteCompensationRepository
IStorageDeleteTransactionCoordinator
IStorageDeleteOrchestrator
IStorageDeletePhysicalExecutor
IStorageDeleteCompensationService
IStorageDeleteAuditService
IWorkflowDeleteRelationResolver
IStorageDeleteRestrictionDataProvider
IDeleteOverridePolicy
IStorageDeleteRestrictionPipeline
```

Reglas obligatorias:

```text
DeleteDocumentExistsRule
DeleteAlreadyRemovedRule
DeleteSharedDocumentRule
DeleteProductionRadicadoRule
DeleteOwnershipRule
DeleteDocuarchiGabinetePermissionRule
DeleteWorkflowStateRule
DeleteRadicadoInventarioRule
DeleteExpedienteStateRule
DeleteSignedDocumentRule
DeleteSignedVersionsRule
DeleteSnapshotConsistencyRule
```

Mantener:

- mismo lifetime
- mismo `Order`
- mismo comportamiento

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OPTIONS Y CONFIGURACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Mover tambien:

```text
Configure<StoragePathOptions>
Configure<StorageUploadOptions>
Configure<StorageMetadataOptions>
Configure<CabinetIndexProviderCatalogOptions>
```

Regla:

Toda configuracion exclusiva de Storage Engine debe vivir en:

```csharp
AddStorageEngine(...)
```

NO mover:

- JWT
- CORS
- Swagger
- Session
- Seguridad global

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## HOSTED SERVICES

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Mover:

```text
StorageUploadCleanupHostedService
```

y cualquier hosted service exclusivo de Storage Engine.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PROGRAM.CS ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Debe importar:

```csharp
using DocuArchi.Api.Infrastructure.DependencyInjection;
```

y contener:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

NO debe contener registros directos:

```csharp
AddScoped(...)
AddTransient(...)
AddSingleton(...)
```

de:

```text
AlmacenamientoDocumental
EliminarDocumento
StorageDelete
TemporaryUpload
CabinetIndex
```

salvo justificacion explicita.

Esta restriccion no aplica a otros modulos no relacionados con Storage Engine.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## AUDITORIA OBLIGATORIA PREVIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejecutar:

```powershell
rg "AlmacenamientoDocumental|EliminarDocumento|StorageDelete|StorageUploadCleanupHostedService" ..\DocuArchi.Api\Program.cs
```

Generar inventario:

| Linea | Servicio | Implementacion | Lifetime | Destino |
|-------|----------|----------------|----------|---------|

Validar:

- registros actuales
- lifetimes
- duplicados
- dependencias compartidas

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACION POST-CAMBIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejecutar:

```powershell
rg "AlmacenamientoDocumental|EliminarDocumento|StorageDelete" ..\DocuArchi.Api\Program.cs
```

Resultado esperado:

```text
No deben quedar registros DI directos de Storage/Delete en Program.cs.
Puede existir solo la llamada AddStorageEngine(...).
```

Ejecutar:

```powershell
rg "AddStorageEngine" ..\DocuArchi.Api
```

Resultado esperado:

- definicion
- llamada

Ejecutar:

```powershell
rg "IStorageDeleteRestriction" ..\DocuArchi.Api\Infrastructure\DependencyInjection\StorageServiceCollectionExtensions.cs
```

Debe mostrar todas las reglas registradas.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## TESTS DE WIRING OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Validar resolucion de:

```text
IAlmacenarDocumentoUseCase
IDocumentStorageOrchestrator
IStorageTransactionCoordinator
IEliminarDocumentoUseCase
IStorageDeleteRestrictionPipeline
IStorageDeleteOrchestrator
IStorageDeleteTransactionCoordinator
IStorageDeletePhysicalExecutor
IStorageRouteRepository
IStoragePathResolver
IStorageFolderLegacyPolicy
```

La prueba:

- no ejecuta logica
- no toca DB
- no toca filesystem

Si la resolucion real requiere conexiones, configuracion externa o filesystem, validar presencia de `ServiceDescriptor`, lifetime e implementacion registrada sin construir el servicio.

Prueba recomendada:

```text
tests/TramiteDiasVencimiento.Tests/StorageEngineDependencyInjectionTests.cs
```

Debe cubrir:

- servicios principales de almacenamiento;
- servicios principales de delete;
- orden de `IStorageValidator`;
- orden de `IStorageDeleteRestriction`;
- `StorageUploadCleanupHostedService` registrado una sola vez;
- `Program.cs` delega en `AddStorageEngine(...)` y no registra Storage/Delete directamente.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Build:

```powershell
dotnet build DocuArchiCore.sln
```

Tests:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~StorageDelete|FullyQualifiedName~DeleteDocumento|FullyQualifiedName~EliminarDocumento|FullyQualifiedName~AlmacenarDocumento|FullyQualifiedName~Storage"
```

Minimos:

```text
DeleteDocumentoControllerTests
DeleteErrorResponseFactoryTests
EliminarDocumentoUseCaseTests
StorageDeleteRestrictionPipelineTests
StorageDeleteTransactionCoordinatorTests
StorageDeletePhysicalExecutorTests
StorageDeleteWriteRepositoryTests
StorageDeleteCompensationServiceTests
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Preservar:

```text
requestId
usuarioId
nombreGabinete
idAlmacen
fase
errorCode
metaStatus
durationMs
ruleCode
ruleOrder
```

No introducir logs funcionales nuevos.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACION TECNICA OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actualizar:

```text
Docs/GestorDocumental/AlmacenamientoDocumental/*
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/*
Docs/Architecture/MultiRepo/*
```

Agregar seccion:

```text
Gobernanza DI de Storage Engine
```

Documentar:

```text
Program.cs = bootstrap alto nivel

AddStorageEngine = composicion oficial

AlmacenamientoDocumental = almacenamiento

EliminarDocumento = delete documental

Storage shared infrastructure = infraestructura comun
```

Regla futura:

```text
Todo nuevo servicio/repositorio/regla de Storage Engine debe registrarse en AddStorageEngine(...)

Nunca directamente en Program.cs
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## GUARD FUTURO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

No activar guard antes de completar esta migracion.

Despues del cambio, agregar o actualizar guard en modo advisory/obligatorio para impedir nuevos registros DI directos de Storage Engine en `Program.cs`.

Regla recomendada:

```text
Program.cs no debe registrar servicios de modulos funcionales del Storage Engine con AddScoped/AddTransient/AddSingleton.

Los modulos de Storage Engine deben registrar DI mediante AddStorageEngine(...).
```

Prohibido en `Program.cs` despues de la migracion:

```text
MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental
MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental
MiApp.Services.Service.GestorDocumental.EliminarDocumento
MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento
StorageDelete
TemporaryUpload
CabinetIndex
```

Permitido:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- StorageServiceCollectionExtensions.cs creado
- AddStorageEngine implementado
- DI de almacenamiento movido
- DI de delete movido
- HostedServices movidos
- Options movidas
- Program.cs simplificado
- No duplicados
- No AddScoped/AddTransient/AddSingleton de Storage en Program.cs
- Lifetimes preservados
- Matriz de lifetimes documentada
- FeatureFlags intactos
- Endpoints intactos
- Contratos intactos
- SQL intacto
- Orden funcional intacto
- Build exitoso
- Tests exitosos
- Wiring validado
- Documentacion actualizada
- Working tree limpio

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ENTREGABLE FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Entregar:

- archivos modificados
- registros movidos
- registros que permanecen en `Program.cs` y motivo
- matriz de lifetimes
- estructura final de `AddStorageEngine`
- validaciones ejecutadas
- build
- tests
- documentacion actualizada
- riesgos residuales

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Extraer completamente la composicion DI de `AlmacenamientoDocumental` y `EliminarDocumento` desde `Program.cs` hacia:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

implementando:

```text
AddStorageEngine(...)
```

como unico punto oficial de registro del Storage Engine, preservando comportamiento funcional, contratos HTTP/JSON, SQL, reglas de negocio, feature flags, orden funcional y lifetimes actuales.
