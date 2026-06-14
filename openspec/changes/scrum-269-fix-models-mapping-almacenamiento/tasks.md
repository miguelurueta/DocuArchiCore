## 1. Discovery And Inventory

- [x] 1.1 Revisar Jira SCRUM-269 y confirmar que el alcance corresponde a almacenamiento documental, Models independence, mapping y DI.
- [x] 1.2 Ejecutar `rg "MiApp.DTOs" MiApp.Models -g "*.cs"` y documentar inventario archivo/DTO/modelo interno requerido.
- [x] 1.3 Ejecutar busqueda de DTOs de almacenamiento en `MiApp.Models`: `DocumentoEntradaDto`, `CampoIndexacionDto`, `InventarioDocumentalDto`, `TrdStorageDto`, `ExpedienteStorageDto`, `WorkflowStorageDto`, `AnexoRespuestaStorageDto`, `CabinetIndexSeedEnvelope`.
- [x] 1.4 Revisar referencias en `AlmacenarDocumentoCommand`, `StorageContext`, `CabinetIndexCommonContext` y `CabinetIndexEffectiveFieldsResult`.
- [x] 1.5 Revisar servicios, repositorios y controllers de `GestorDocumental/AlmacenamientoDocumental` para identificar firmas afectadas.
- [x] 1.6 Buscar documentacion relacionada en `Docs`, `openspec` y `Tools` para preparar actualizaciones obligatorias.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `proposal.md` con alcance real, repos afectados, no-alcance y criterios de aceptacion.
- [x] 2.2 Refinar `design.md` con arquitectura objetivo, flujo oficial DTO -> Services -> Models -> Repository y estrategia de migracion.
- [x] 2.3 Refinar `specs/jira-scrum-269/spec.md` con requisitos verificables y escenarios testables.
- [x] 2.4 Refinar `sync.md` para marcar repos con impacto real: Models, Services, Api, Repository condicionado, DTOs sin contrato funcional, DocuArchiCore coordinador.
- [x] 2.5 Ejecutar `openspec.cmd validate scrum-269-fix-models-mapping-almacenamiento --strict`.

## 3. Models Independence

- [x] 3.1 Crear `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/`.
- [x] 3.2 Crear modelos internos minimos realmente usados: `StorageDocumentInputModel`, `StorageIndexFieldInputModel`, `StorageInventoryInputModel`, `StorageTrdInputModel`, `StorageExpedienteInputModel`, `StorageWorkflowInputModel`, `StorageAnexoRespuestaInputModel`, `StorageCabinetIndexSeedModel`, `StorageCabinetIndexPayloadModel`.
- [x] 3.3 Reemplazar DTOs internos en `AlmacenarDocumentoCommand`.
- [x] 3.4 Reemplazar DTOs internos en `StorageContext`.
- [x] 3.5 Reemplazar DTOs internos en `CabinetIndexCommonContext`.
- [x] 3.6 Reemplazar DTOs internos en `CabinetIndexEffectiveFieldsResult`.
- [x] 3.7 Compilar `MiApp.Models` con almacenamiento sin referencia directa a DTOs y documentar referencias no-storage restantes.
- [x] 3.8 Evaluar eliminacion de `ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj"` de `MiApp.Models.csproj` y documentar bloqueo no-storage.

## 4. Official Mapping

- [x] 4.1 Crear carpeta `MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/`.
- [x] 4.2 Implementar `StorageCommandMapping.cs` para `AlmacenarDocumentoRequest -> AlmacenarDocumentoCommand` y submodelos internos.
- [x] 4.3 Implementar `StorageCabinetIndexMapping.cs` para seeds/payloads de gabinete cuando aplique.
- [x] 4.4 Crear `StorageTemporaryUploadMapping.cs` solo si existe uso real de DTOs de TemporaryUpload como modelos internos; si no aplica, documentar decision.
- [x] 4.5 Registrar mappings en `MiApp.Services/Service/Mapping/AutoMapperProfile.cs`.
- [x] 4.6 Evitar AutoMapper fuera de Services y no crear infraestructura paralela de mapping.

## 5. Services And Flow Migration

- [x] 5.1 Ajustar use cases/orquestadores de almacenamiento para consumir modelos internos despues de la frontera API.
- [x] 5.2 Preservar `StorageEngineV2`, feature flags, claims, status codes, `AppResponses`, requestId y errores existentes.
- [x] 5.3 Preservar TemporaryUpload, AnexoRespuesta, CabinetIndex, Workflow, Expediente, Inventario, Gabinete y XML.
- [x] 5.4 Actualizar pruebas/mocks afectados por nuevos modelos internos.
- [x] 5.5 Documentar matriz DTO publico -> modelo interno -> mapper.

## 6. Dependency Injection

- [x] 6.1 Crear `DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs`.
- [x] 6.2 Implementar `AddStorageEngine(this IServiceCollection services, IConfiguration configuration)`.
- [x] 6.3 Mover options de Storage: `StoragePathOptions`, `StorageUploadOptions`, `StorageMetadataOptions`, `CabinetIndexProviderCatalogOptions`.
- [x] 6.4 Mover registros DI de almacenamiento documental preservando lifetimes.
- [x] 6.5 Dejar `Program.cs` invocando `builder.Services.AddStorageEngine(builder.Configuration);`.
- [x] 6.6 Validar que no queden registros Storage duplicados en `Program.cs`.

## 7. Repository Review

- [x] 7.1 Revisar repositorios de almacenamiento con interfaz e implementacion mezcladas.
- [x] 7.2 Separar interface/implementation solo si reduce deuda sin cambiar namespace, SQL ni comportamiento.
- [x] 7.3 Documentar como fase 2 cualquier separacion que eleve riesgo o sea independiente del objetivo Models -> DTOs.

## 8. Tests And Validation

- [x] 8.1 Ejecutar `rg "MiApp.DTOs" MiApp.Models -g "*.cs"` y documentar coincidencias no-storage restantes.
- [x] 8.2 Confirmar estado de `MiApp.Models.csproj` frente a `MiApp.DTOs.csproj` y documentar bloqueo no-storage.
- [x] 8.3 Ejecutar busqueda de nombres DTO de almacenamiento en `MiApp.Models` y confirmar 0 coincidencias o documentar excepcion.
- [x] 8.4 Ejecutar contract tests de `AlmacenarDocumentoRequest`, `AlmacenarDocumentoResponse` y `AppResponses<AlmacenarDocumentoResponse>`.
- [x] 8.5 Ejecutar mapping tests para request, documento, campos, inventario, trd, expediente, workflow, anexo y cabinet index.
- [x] 8.6 Ejecutar pruebas focales de controller/use case/repository/transaction coordinator afectadas.
- [x] 8.7 Ejecutar `dotnet build DocuArchiCore.sln`.
- [x] 8.8 Evaluar E2E con `Tools/e2e-agent`; si no puede ejecutarse, documentar motivo, cobertura alternativa y riesgo residual.

## 9. Documentation

- [x] 9.1 Actualizar documentacion tecnica existente en `Docs/GestorDocumental/AlmacenamientoDocumental/*`.
- [x] 9.2 Actualizar documentacion de arquitectura multi-repo y reglas estructurales si aplica.
- [x] 9.3 Documentar regla: `MiApp.Models` no referencia `MiApp.DTOs`.
- [x] 9.4 Documentar mapping oficial en `MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/`.
- [x] 9.5 Documentar `AddStorageEngine(...)` como punto oficial de DI para Storage Engine.

## 10. Closeout

- [x] 10.1 Actualizar `sync.md` con PRs reales por repo.
- [x] 10.2 Confirmar builds/checks de GitHub en todos los repos impactados.
- [ ] 10.3 Ejecutar `opsxj:orchestrate:publish` cuando los cambios esten listos.
- [ ] 10.4 Ejecutar `opsxj:orchestrate:archive` despues del merge, sincronizar repos locales y cerrar Jira.
- [x] 10.5 Despues de mergear `MiApp.Services`, ejecutar fase final en `MiApp.Models` para eliminar propiedades legacy DTO de almacenamiento y validar 0 referencias storage a `MiApp.DTOs`.
