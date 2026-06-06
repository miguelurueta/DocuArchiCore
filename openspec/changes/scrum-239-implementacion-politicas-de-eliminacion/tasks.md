## 1. Discovery

- [x] 1.1 Revisar issue Jira SCRUM-239 y documento fuente `SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md`.
- [x] 1.2 Confirmar que el alcance real es `DeleteOverridePolicy`, no una API nueva.
- [x] 1.3 Confirmar clases existentes de restriction pipeline y tests relacionados.
- [x] 1.4 Reclasificar repos impactados: `MiApp.Services`, `DocuArchi.Api` y `DocuArchiCore`.
- [x] 1.5 Verificar estado actual post SCRUM-258 en branches/worktrees antes de implementar.

## 2. Specs and Design

- [x] 2.1 Completar `proposal.md` con objetivo, non-goals e impacto real.
- [x] 2.2 Completar `design.md` con arquitectura, matriz, NeverOverride, DI, E2E y documentacion.
- [x] 2.3 Completar `specs/jira-scrum-239/spec.md` con requisitos testables.
- [x] 2.4 Incluir referencia explicita a `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 2.5 Validar OpenSpec con `openspec.cmd validate scrum-239-implementacion-politicas-de-eliminacion --strict`.

## 3. Services Implementation

- [x] 3.1 Crear `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Policy/IDeleteOverridePolicy.cs`.
- [x] 3.2 Crear `DeleteOverridePolicy.cs` con default deny, runtime validation, NeverOverride y logging.
- [x] 3.3 Crear `DeleteOverrideDecision.cs`.
- [x] 3.4 Crear `DeleteRestrictionCode.cs` con valores alineados a `DeleteErrorCatalog`.
- [x] 3.5 Crear `DeletePermissionCode.cs` mapeando a constantes existentes cuando apliquen.
- [x] 3.6 Adoptar `IDeleteOverridePolicy` en `DeleteRadicadoInventarioRule`.
- [x] 3.7 Adoptar `IDeleteOverridePolicy` en `DeleteSignedDocumentRule`.
- [x] 3.8 Adoptar `IDeleteOverridePolicy` en `DeleteSignedVersionsRule`.
- [x] 3.9 Preservar sin conversion a override `DeleteOwnershipRule`.
- [x] 3.10 Preservar sin conversion a override `DeleteDocuarchiGabinetePermissionRule`.
- [x] 3.11 No modificar logica de `DeleteWorkflowStateRule`.

## 4. API / DI

- [x] 4.1 Registrar `IDeleteOverridePolicy` y `DeleteOverridePolicy` en `DocuArchi.Api/Program.cs`.
- [x] 4.2 Verificar que no se cambian rutas, controllers, contratos HTTP ni `AppResponses`.

## 5. Tests

- [x] 5.1 Crear `DeleteOverridePolicyTests`.
- [x] 5.2 Crear `DeleteOverridePolicyMatrixTests` para `NeverOverride`, allow/deny y aliases legacy.
- [x] 5.3 Actualizar `DeleteRadicadoInventarioRuleTests`.
- [x] 5.4 Actualizar `DeleteSignedRulesTests` o separar tests de `DeleteSignedDocumentRule` y `DeleteSignedVersionsRule`.
- [x] 5.5 Agregar pruebas de no regresion para `DeleteOwnershipRule`, `DeleteDocuarchiGabinetePermissionRule` y `DeleteWorkflowStateRule`.
- [x] 5.6 Agregar pruebas de runtime validation: ruleCode/context/sourceModule/requestId faltantes o invalidos.
- [x] 5.7 Agregar pruebas de boundary: policy no construye `AppResponses`, no referencia MVC/HTTP y no cambia codigos/mensajes.

## 6. E2E Agent

- [x] 6.1 Revisar capacidades actuales de `Tools/e2e-agent`.
- [x] 6.2 Crear fixtures `scrum-215-delete-override-*.inputs.json` con matriz observable.
- [x] 6.3 Si el agente no valida `expectedResponse`, ampliar compatiblemente `contractValidator/businessRules/reporter`.
- [x] 6.4 Ejecutar `npm.cmd --prefix Tools/e2e-agent test`.
- [x] 6.5 Ejecutar dry-run para fixtures creados; intento genero reporte pero quedo bloqueado por `Login failed with HTTP 0`.
- [x] 6.6 Ejecutar E2E reales solo para datos disponibles y seguros; skip documentado por falta de semilla segura.

## 7. Documentation

- [x] 7.1 Crear `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-DeleteOverridePolicy.md`.
- [x] 7.2 Crear `SCRUM-215-Matriz-Overrides-Delete.md`.
- [x] 7.3 Crear `SCRUM-215-Pruebas-OverridePolicy-Delete.md`.
- [x] 7.4 Crear `SCRUM-215-E2E-Agent-DeleteOverridePolicy.md`.
- [x] 7.5 Crear `SCRUM-215-Observabilidad-OverridePolicy-Delete.md`.
- [x] 7.6 Crear `SCRUM-215-Compatibilidad-Frontend-DeleteOverridePolicy.md`.
- [x] 7.7 Crear `SCRUM-215-ADR-DeleteOverridePolicy.md`.
- [x] 7.8 Actualizar arquitectura final y documentacion SCRUM-215/SCRUM-237 aplicable.

## 8. Build and Validation

- [x] 8.1 Ejecutar `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore`.
- [x] 8.2 Ejecutar `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore`.
- [x] 8.3 Ejecutar `dotnet build DocuArchiCore.sln --no-restore`.
- [x] 8.4 Ejecutar tests focalizados de override/rules/delete.
- [x] 8.5 Ejecutar tests E2E Agent disponibles.
- [x] 8.6 Reportar passed/failed/skipped/warnings y riesgos residuales.

## 9. Publish / Archive

- [x] 9.1 Actualizar `sync.md` con PRs reales por repo cuando existan.
- [x] 9.2 Ejecutar `opsxj:orchestrate:publish`.
- [x] 9.3 Mergear PRs satelite y coordinador cuando validen.
- [x] 9.4 Ejecutar `opsxj:orchestrate:archive`.
