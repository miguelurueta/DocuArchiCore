## 1. Discovery

- [x] 1.1 Revisar issue Jira SCRUM-239 y documento fuente `SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md`.
- [x] 1.2 Confirmar que el alcance real es `DeleteOverridePolicy`, no una API nueva.
- [x] 1.3 Confirmar clases existentes de restriction pipeline y tests relacionados.
- [x] 1.4 Reclasificar repos impactados: `MiApp.Services`, `DocuArchi.Api` y `DocuArchiCore`.
- [ ] 1.5 Verificar estado actual post SCRUM-258 en branches/worktrees antes de implementar.

## 2. Specs and Design

- [x] 2.1 Completar `proposal.md` con objetivo, non-goals e impacto real.
- [x] 2.2 Completar `design.md` con arquitectura, matriz, NeverOverride, DI, E2E y documentacion.
- [x] 2.3 Completar `specs/jira-scrum-239/spec.md` con requisitos testables.
- [x] 2.4 Incluir referencia explicita a `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 2.5 Validar OpenSpec con `openspec.cmd validate scrum-239-implementacion-politicas-de-eliminacion --strict`.

## 3. Services Implementation

- [ ] 3.1 Crear `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Policy/IDeleteOverridePolicy.cs`.
- [ ] 3.2 Crear `DeleteOverridePolicy.cs` con default deny, runtime validation, NeverOverride y logging.
- [ ] 3.3 Crear `DeleteOverrideDecision.cs`.
- [ ] 3.4 Crear `DeleteRestrictionCode.cs` con valores alineados a `DeleteErrorCatalog`.
- [ ] 3.5 Crear `DeletePermissionCode.cs` mapeando a constantes existentes cuando apliquen.
- [ ] 3.6 Adoptar `IDeleteOverridePolicy` en `DeleteRadicadoInventarioRule`.
- [ ] 3.7 Adoptar `IDeleteOverridePolicy` en `DeleteSignedDocumentRule`.
- [ ] 3.8 Adoptar `IDeleteOverridePolicy` en `DeleteSignedVersionsRule`.
- [ ] 3.9 Preservar sin conversion a override `DeleteOwnershipRule`.
- [ ] 3.10 Preservar sin conversion a override `DeleteDocuarchiGabinetePermissionRule`.
- [ ] 3.11 No modificar logica de `DeleteWorkflowStateRule`.

## 4. API / DI

- [ ] 4.1 Registrar `IDeleteOverridePolicy` y `DeleteOverridePolicy` en `DocuArchi.Api/Program.cs`.
- [ ] 4.2 Verificar que no se cambian rutas, controllers, contratos HTTP ni `AppResponses`.

## 5. Tests

- [ ] 5.1 Crear `DeleteOverridePolicyTests`.
- [ ] 5.2 Crear `DeleteOverridePolicyMatrixTests` para `NeverOverride`, allow/deny y aliases legacy.
- [ ] 5.3 Actualizar `DeleteRadicadoInventarioRuleTests`.
- [ ] 5.4 Actualizar `DeleteSignedRulesTests` o separar tests de `DeleteSignedDocumentRule` y `DeleteSignedVersionsRule`.
- [ ] 5.5 Agregar pruebas de no regresion para `DeleteOwnershipRule`, `DeleteDocuarchiGabinetePermissionRule` y `DeleteWorkflowStateRule`.
- [ ] 5.6 Agregar pruebas de runtime validation: ruleCode/context/sourceModule/requestId faltantes o invalidos.
- [ ] 5.7 Agregar pruebas de boundary: policy no construye `AppResponses`, no referencia MVC/HTTP y no cambia codigos/mensajes.

## 6. E2E Agent

- [ ] 6.1 Revisar capacidades actuales de `Tools/e2e-agent`.
- [ ] 6.2 Crear fixtures `scrum-215-delete-override-*.inputs.json` con matriz observable.
- [ ] 6.3 Si el agente no valida `expectedResponse`, ampliar compatiblemente `contractValidator/businessRules/reporter`.
- [ ] 6.4 Ejecutar `npm.cmd --prefix Tools/e2e-agent test`.
- [ ] 6.5 Ejecutar dry-run para fixtures creados.
- [ ] 6.6 Ejecutar E2E reales solo para datos disponibles y seguros; documentar skips por falta de semilla.

## 7. Documentation

- [ ] 7.1 Crear `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-DeleteOverridePolicy.md`.
- [ ] 7.2 Crear `SCRUM-215-Matriz-Overrides-Delete.md`.
- [ ] 7.3 Crear `SCRUM-215-Pruebas-OverridePolicy-Delete.md`.
- [ ] 7.4 Crear `SCRUM-215-E2E-Agent-DeleteOverridePolicy.md`.
- [ ] 7.5 Crear `SCRUM-215-Observabilidad-OverridePolicy-Delete.md`.
- [ ] 7.6 Crear `SCRUM-215-Compatibilidad-Frontend-DeleteOverridePolicy.md`.
- [ ] 7.7 Crear `SCRUM-215-ADR-DeleteOverridePolicy.md`.
- [ ] 7.8 Actualizar arquitectura final y documentacion SCRUM-215/SCRUM-237 aplicable.

## 8. Build and Validation

- [ ] 8.1 Ejecutar `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore`.
- [ ] 8.2 Ejecutar `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore`.
- [ ] 8.3 Ejecutar `dotnet build DocuArchiCore.sln --no-restore`.
- [ ] 8.4 Ejecutar tests focalizados de override/rules/delete.
- [ ] 8.5 Ejecutar tests E2E Agent disponibles.
- [ ] 8.6 Reportar passed/failed/skipped/warnings y riesgos residuales.

## 9. Publish / Archive

- [ ] 9.1 Actualizar `sync.md` con PRs reales por repo cuando existan.
- [ ] 9.2 Ejecutar `opsxj:orchestrate:publish`.
- [ ] 9.3 Mergear PRs satelite y coordinador cuando validen.
- [ ] 9.4 Ejecutar `opsxj:orchestrate:archive`.
