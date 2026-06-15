## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-270 y confirmar que el alcance es DI governance de Storage Engine.
- [x] 1.2 Revisar `Docs/Architecture/Core/Prompts/PROMPT-AddStorageEngine-DI-Governance.md`.
- [x] 1.3 Inspeccionar `DocuArchi.Api/Program.cs` para confirmar llamada actual a `AddStorageEngine(...)`.
- [x] 1.4 Inspeccionar `DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs`.
- [x] 1.5 Confirmar que el cambio es refactor estructural de DI, no cambio funcional de endpoints/servicios.

## 2. OpenSpec Refinement

- [x] 2.1 Reemplazar `design.md` generico por diseño especifico de `AddStorageEngine`.
- [x] 2.2 Reemplazar `specs/jira-scrum-270/spec.md` con requisitos verificables.
- [x] 2.3 Reemplazar `tasks.md` generico por tareas reales de auditoria, wiring, docs y validacion.
- [x] 2.4 Ejecutar `openspec.cmd validate scrum-270-fix-di-almacenamiento-eliminar --strict`.
- [x] 2.5 Commit/push del refinamiento OpenSpec al PR coordinador.

## 3. Pre-Implementation Audit

- [x] 3.1 Ejecutar auditoria de `Program.cs`:

```powershell
rg "AlmacenamientoDocumental|EliminarDocumento|StorageDelete|TemporaryUpload|CabinetIndex|StorageUploadCleanupHostedService|Configure<Storage" ..\DocuArchi.Api\Program.cs
```

- [x] 3.2 Generar matriz DI:

| Servicio | Implementacion | Lifetime Antes | Lifetime Despues | Metodo Destino |
|---|---|---|---|---|

- [x] 3.3 Validar que `Program.cs` solo conserva `builder.Services.AddStorageEngine(builder.Configuration)` para Storage Engine.
- [x] 3.4 Validar que no existan duplicados entre `Program.cs` y `StorageServiceCollectionExtensions.cs`.
- [x] 3.5 Validar que el orden de `IStorageValidator` se conserve.
- [x] 3.6 Validar que el orden de `IStorageDeleteRestriction` se conserve.
- [x] 3.7 Confirmar si hay registros Storage/Delete faltantes respecto al prompt arquitectonico.

## 4. Implementation

- [x] 4.1 Completar `StorageServiceCollectionExtensions.cs` si falta algun registro de Storage Engine.
- [x] 4.2 Eliminar de `Program.cs` cualquier registro directo residual de Storage/Delete.
- [x] 4.3 Mantener `using DocuArchi.Api.Infrastructure.DependencyInjection;` en `Program.cs`.
- [x] 4.4 Mantener una sola llamada `builder.Services.AddStorageEngine(builder.Configuration);`.
- [x] 4.5 Preservar todos los lifetimes existentes.
- [x] 4.6 Preservar orden de validators/restrictions cuando se enumeran por interfaz.
- [x] 4.7 No modificar controladores, casos de uso, repositorios, SQL, DTOs, `AppResponses` ni feature flags salvo cambios estrictos de wiring/usings.

## 5. Wiring Tests

- [x] 5.1 Agregar o actualizar prueba de descriptor DI para `AddStorageEngine(...)`.
- [x] 5.2 Validar presencia/lifetime de:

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

- [x] 5.3 Validar que `StorageUploadCleanupHostedService` queda registrado una sola vez.
- [x] 5.4 Validar todos los `IStorageDeleteRestriction` obligatorios.
- [x] 5.5 Validar que los tests no ejecutan DB, filesystem ni flujos funcionales.

## 6. Guard Governance

- [x] 6.1 Evaluar activacion del guard `program_no_storage_di`.
- [x] 6.2 Si se activa, validar que permite `AddStorageEngine(...)` y bloquea registros directos de Storage Engine en `Program.cs`. No aplica: guard diferido.
- [x] 6.3 Si se difiere, documentar motivo y condicion de habilitacion.
- [x] 6.4 No crear guard que bloquee otros modulos no relacionados con Storage Engine.

## 7. Documentation

- [x] 7.1 Actualizar `Docs/Architecture/Core/Prompts/PROMPT-AddStorageEngine-DI-Governance.md` si el codigo real exige precision adicional.
- [x] 7.2 Actualizar `Docs/Architecture/MultiRepo/*` con el resultado SCRUM-270.
- [x] 7.3 Actualizar documentacion de `Docs/GestorDocumental/AlmacenamientoDocumental/*`.
- [x] 7.4 Actualizar documentacion de `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/*`.
- [x] 7.5 Documentar la regla futura: Storage Engine DI se registra en `AddStorageEngine(...)`, nunca directamente en `Program.cs`.

## 8. Validation

- [ ] 8.1 Ejecutar:

```powershell
dotnet build DocuArchiCore.sln
```

Bloqueado: el proyecto de tests no compila por errores existentes en tests que usan propiedades antiguas de `AlmacenarDocumentoCommand`.

- [ ] 8.2 Ejecutar pruebas focales:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~StorageDelete|FullyQualifiedName~DeleteDocumento|FullyQualifiedName~EliminarDocumento|FullyQualifiedName~AlmacenarDocumento|FullyQualifiedName~Storage"
```

Bloqueado: `dotnet test` no llega a ejecutar filtros porque la compilacion completa del proyecto falla por deuda previa de tests de Storage.

- [x] 8.3 Ejecutar validaciones estaticas post-cambio:

```powershell
rg "AlmacenamientoDocumental|EliminarDocumento|StorageDelete|TemporaryUpload|CabinetIndex|StorageUploadCleanupHostedService|Configure<Storage" ..\DocuArchi.Api\Program.cs
rg "AddStorageEngine" ..\DocuArchi.Api
rg "IStorageDeleteRestriction" ..\DocuArchi.Api\Infrastructure\DependencyInjection\StorageServiceCollectionExtensions.cs
```

- [x] 8.4 Ejecutar `openspec.cmd validate scrum-270-fix-di-almacenamiento-eliminar --strict`.
- [ ] 8.5 Confirmar que GitHub Actions ejecuta `full_reconstruct` para el PR final.
- [x] 8.6 Documentar cualquier prueba no ejecutada con motivo y cobertura alternativa.

## 9. Closeout

- [ ] 9.1 Entregar archivos modificados por repo.
- [ ] 9.2 Entregar matriz de registros DI/lifetimes.
- [ ] 9.3 Entregar validaciones, build, tests y riesgos residuales.
- [ ] 9.4 Confirmar working tree limpio.
- [ ] 9.5 Ejecutar `opsxj:orchestrate:archive` despues del merge.
