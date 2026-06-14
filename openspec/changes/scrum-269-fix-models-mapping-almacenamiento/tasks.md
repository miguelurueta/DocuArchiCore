## 1. Discovery And Inventory

- [ ] 1.1 Revisar Jira SCRUM-269 y confirmar que el alcance corresponde a almacenamiento documental, Models independence, mapping y DI.
- [ ] 1.2 Ejecutar `rg "MiApp.DTOs" MiApp.Models -g "*.cs"` y documentar inventario archivo/DTO/modelo interno requerido.
- [ ] 1.3 Ejecutar busqueda de DTOs de almacenamiento en `MiApp.Models`: `DocumentoEntradaDto`, `CampoIndexacionDto`, `InventarioDocumentalDto`, `TrdStorageDto`, `ExpedienteStorageDto`, `WorkflowStorageDto`, `AnexoRespuestaStorageDto`, `CabinetIndexSeedEnvelope`.
- [ ] 1.4 Revisar referencias en `AlmacenarDocumentoCommand`, `StorageContext`, `CabinetIndexCommonContext` y `CabinetIndexEffectiveFieldsResult`.
- [ ] 1.5 Revisar servicios, repositorios y controllers de `GestorDocumental/AlmacenamientoDocumental` para identificar firmas afectadas.
- [ ] 1.6 Buscar documentacion relacionada en `Docs`, `openspec` y `Tools` para preparar actualizaciones obligatorias.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `proposal.md` con alcance real, repos afectados, no-alcance y criterios de aceptacion.
- [x] 2.2 Refinar `design.md` con arquitectura objetivo, flujo oficial DTO -> Services -> Models -> Repository y estrategia de migracion.
- [x] 2.3 Refinar `specs/jira-scrum-269/spec.md` con requisitos verificables y escenarios testables.
- [x] 2.4 Refinar `sync.md` para marcar repos con impacto real: Models, Services, Api, Repository condicionado, DTOs sin contrato funcional, DocuArchiCore coordinador.
- [x] 2.5 Ejecutar `openspec.cmd validate scrum-269-fix-models-mapping-almacenamiento --strict`.

## 3. Models Independence

- [ ] 3.1 Crear `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/`.
- [ ] 3.2 Crear modelos internos minimos realmente usados: `StorageDocumentInputModel`, `StorageIndexFieldInputModel`, `StorageInventoryInputModel`, `StorageTrdInputModel`, `StorageExpedienteInputModel`, `StorageWorkflowInputModel`, `StorageAnexoRespuestaInputModel`, `StorageCabinetIndexSeedModel`, `StorageCabinetIndexPayloadModel`.
- [ ] 3.3 Reemplazar DTOs internos en `AlmacenarDocumentoCommand`.
- [ ] 3.4 Reemplazar DTOs internos en `StorageContext`.
- [ ] 3.5 Reemplazar DTOs internos en `CabinetIndexCommonContext`.
- [ ] 3.6 Reemplazar DTOs internos en `CabinetIndexEffectiveFieldsResult`.
- [ ] 3.7 Compilar `MiApp.Models` sin referencia directa a DTOs.
- [ ] 3.8 Eliminar `ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj"` de `MiApp.Models.csproj`.

## 4. Official Mapping

- [ ] 4.1 Crear carpeta `MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/`.
- [ ] 4.2 Implementar `StorageCommandMapping.cs` para `AlmacenarDocumentoRequest -> AlmacenarDocumentoCommand` y submodelos internos.
- [ ] 4.3 Implementar `StorageCabinetIndexMapping.cs` para seeds/payloads de gabinete cuando aplique.
- [ ] 4.4 Crear `StorageTemporaryUploadMapping.cs` solo si existe uso real de DTOs de TemporaryUpload como modelos internos; si no aplica, documentar decision.
- [ ] 4.5 Registrar mappings en `MiApp.Services/Service/Mapping/AutoMapperProfile.cs`.
- [ ] 4.6 Evitar AutoMapper fuera de Services y no crear infraestructura paralela de mapping.

## 5. Services And Flow Migration

- [ ] 5.1 Ajustar use cases/orquestadores de almacenamiento para consumir modelos internos despues de la frontera API.
- [ ] 5.2 Preservar `StorageEngineV2`, feature flags, claims, status codes, `AppResponses`, requestId y errores existentes.
- [ ] 5.3 Preservar TemporaryUpload, AnexoRespuesta, CabinetIndex, Workflow, Expediente, Inventario, Gabinete y XML.
- [ ] 5.4 Actualizar pruebas/mocks afectados por nuevos modelos internos.
- [ ] 5.5 Documentar matriz DTO publico -> modelo interno -> mapper.

## 6. Dependency Injection

- [ ] 6.1 Crear `DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs`.
- [ ] 6.2 Implementar `AddStorageEngine(this IServiceCollection services, IConfiguration configuration)`.
- [ ] 6.3 Mover options de Storage: `StoragePathOptions`, `StorageUploadOptions`, `StorageMetadataOptions`, `CabinetIndexProviderCatalogOptions`.
- [ ] 6.4 Mover registros DI de almacenamiento documental preservando lifetimes.
- [ ] 6.5 Dejar `Program.cs` invocando `builder.Services.AddStorageEngine(builder.Configuration);`.
- [ ] 6.6 Validar que no queden registros Storage duplicados en `Program.cs`.

## 7. Repository Review

- [ ] 7.1 Revisar repositorios de almacenamiento con interfaz e implementacion mezcladas.
- [ ] 7.2 Separar interface/implementation solo si reduce deuda sin cambiar namespace, SQL ni comportamiento.
- [ ] 7.3 Documentar como fase 2 cualquier separacion que eleve riesgo o sea independiente del objetivo Models -> DTOs.

## 8. Tests And Validation

- [ ] 8.1 Ejecutar `rg "MiApp.DTOs" MiApp.Models -g "*.cs"` y confirmar 0 coincidencias.
- [ ] 8.2 Confirmar que `MiApp.Models.csproj` no referencia `MiApp.DTOs.csproj`.
- [ ] 8.3 Ejecutar busqueda de nombres DTO de almacenamiento en `MiApp.Models` y confirmar 0 coincidencias o documentar excepcion.
- [ ] 8.4 Ejecutar contract tests de `AlmacenarDocumentoRequest`, `AlmacenarDocumentoResponse` y `AppResponses<AlmacenarDocumentoResponse>`.
- [ ] 8.5 Ejecutar mapping tests para request, documento, campos, inventario, trd, expediente, workflow, anexo y cabinet index.
- [ ] 8.6 Ejecutar pruebas focales de controller/use case/repository/transaction coordinator afectadas.
- [ ] 8.7 Ejecutar `dotnet build DocuArchiCore.sln`.
- [ ] 8.8 Evaluar E2E con `Tools/e2e-agent`; si no puede ejecutarse, documentar motivo, cobertura alternativa y riesgo residual.

## 9. Documentation

- [ ] 9.1 Actualizar documentacion tecnica existente en `Docs/GestorDocumental/AlmacenamientoDocumental/*`.
- [ ] 9.2 Actualizar documentacion de arquitectura multi-repo y reglas estructurales si aplica.
- [ ] 9.3 Documentar regla: `MiApp.Models` no referencia `MiApp.DTOs`.
- [ ] 9.4 Documentar mapping oficial en `MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/`.
- [ ] 9.5 Documentar `AddStorageEngine(...)` como punto oficial de DI para Storage Engine.

## 10. Closeout

- [ ] 10.1 Actualizar `sync.md` con PRs reales por repo.
- [ ] 10.2 Confirmar builds/checks de GitHub en todos los repos impactados.
- [ ] 10.3 Ejecutar `opsxj:orchestrate:publish` cuando los cambios esten listos.
- [ ] 10.4 Ejecutar `opsxj:orchestrate:archive` despues del merge, sincronizar repos locales y cerrar Jira.
