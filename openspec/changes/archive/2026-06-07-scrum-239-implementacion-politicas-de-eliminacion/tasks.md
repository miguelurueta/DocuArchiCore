## 1. Discovery and Source Alignment

- [x] 1.1 Revisar Jira SCRUM-239 y documento fuente `SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md`.
- [x] 1.2 Confirmar diferencia obligatoria entre autorizacion base y override.
- [x] 1.3 Confirmar restricciones explicitas: no endpoint, no `AppResponses`, no workflow/logdocuarchi, no SQL manual nuevo.
- [x] 1.4 Reclasificar repos impactados: `MiApp.Services`, `DocuArchi.Api`, `DocuArchiCore`.
- [x] 1.5 Comparar artefactos OpenSpec posteriores al merge contra el documento fuente y detectar brechas E2E/documentales.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `proposal.md` con estado real: implementacion mergeada y brechas pendientes.
- [x] 2.2 Refinar `design.md` con matriz de override, `NeverOverride`, runtime validation, observabilidad y matriz E2E obligatoria.
- [x] 2.3 Refinar `specs/jira-scrum-239/spec.md` con escenarios E2E completos del documento fuente.
- [x] 2.4 Refinar `sync.md` con PRs mergeados, commits merge y estado archive pendiente.
- [x] 2.5 Validar OpenSpec con `openspec.cmd validate scrum-239-implementacion-politicas-de-eliminacion --strict`.

## 3. Services Implementation

- [x] 3.1 Crear `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Policy/IDeleteOverridePolicy.cs`.
- [x] 3.2 Crear `DeleteOverridePolicy.cs` con default deny, runtime validation, `NeverOverride` y logging.
- [x] 3.3 Crear `DeleteOverrideDecision.cs`.
- [x] 3.4 Crear `DeleteRestrictionCode.cs` alineado a `DeleteErrorCatalog`.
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

## 5. Unit, Matrix and Rule Tests

- [x] 5.1 Crear `DeleteOverridePolicyTests`.
- [x] 5.2 Cubrir `NeverOverride`, allow/deny y aliases legacy.
- [x] 5.3 Actualizar `DeleteRadicadoInventarioRuleTests`.
- [x] 5.4 Actualizar `DeleteSignedRulesTests`.
- [x] 5.5 Ejecutar no regresion de `DeleteOwnershipRule`, `DeleteDocuarchiGabinetePermissionRule` y `DeleteWorkflowStateRule`.
- [x] 5.6 Cubrir runtime validation: `ruleCode`, `context`, `sourceModule`, `requestId`.
- [x] 5.7 Cubrir boundary: policy no construye `AppResponses`, no referencia MVC/HTTP.

## 6. E2E Agent Required by Source Document

- [x] 6.1 Revisar capacidades actuales de `Tools/e2e-agent`.
- [x] 6.2 Ejecutar `npm.cmd --prefix Tools/e2e-agent test` y registrar resultado `79/79`.
- [x] 6.3 Crear fixtures iniciales `scrum-215-delete-override-*.inputs.json` para casos principales.
- [x] 6.4 Crear la matriz completa de fixtures obligatorios:
  - `scrum-215-delete-not-found.inputs.json`
  - `scrum-215-delete-already-removed.inputs.json`
  - `scrum-215-delete-shared-active.inputs.json`
  - `scrum-215-delete-production-radicado-active.inputs.json`
  - `scrum-215-delete-workflow-blocked-produccion.inputs.json`
  - `scrum-215-delete-workflow-blocked-docuarchi.inputs.json`
  - `scrum-215-delete-radicado-inventory-deny.inputs.json`
  - `scrum-215-delete-radicado-inventory-allow.inputs.json`
  - `scrum-215-delete-radicado-inventory-docuarchi-deny.inputs.json`
  - `scrum-215-delete-expediente-blocked-master.inputs.json`
  - `scrum-215-delete-expediente-blocked-firma.inputs.json`
  - `scrum-215-delete-signed-document-deny.inputs.json`
  - `scrum-215-delete-signed-document-allow.inputs.json`
  - `scrum-215-delete-signed-document-master-deny.inputs.json`
  - `scrum-215-delete-signed-versions-deny.inputs.json`
  - `scrum-215-delete-signed-versions-allow.inputs.json`
  - `scrum-215-delete-signed-versions-master-deny.inputs.json`
  - `scrum-215-delete-snapshot-inconsistent.inputs.json`
  - `scrum-215-delete-workflow-owner-allow.inputs.json`
  - `scrum-215-delete-workflow-owner-deny.inputs.json`
  - `scrum-215-delete-docuarchi-eliminar-registro.inputs.json`
  - `scrum-215-delete-docuarchi-master.inputs.json`
  - `scrum-215-delete-docuarchi-no-idusuario.inputs.json`
  - `scrum-215-delete-docuarchi-no-gabinete-permission.inputs.json`
  - `scrum-215-delete-produccion-alias.inputs.json`
  - `scrum-215-delete-docuarchi-alias.inputs.json`
  - `scrum-215-delete-source-invalid-radicacion.inputs.json`
- [x] 6.5 Cada fixture debe documentar precondiciones de datos, permisos, HTTP esperado, codigo esperado, decision Allow/Deny y si es destructivo/disposable.
- [x] 6.6 Ejecutar dry-run por fixture cuando la API/configuracion de login este disponible.
- [x] 6.7 Ejecutar E2E real solo con datos semilla descartables; documentar skips por fixture si no hay semilla segura.
- [ ] 6.8 Si el agente no valida `expectedResponse` automaticamente, ampliar compatiblemente `contractValidator`, `businessRules`, `reporter` y tests.

## 7. Documentation Required by Source Document

- [x] 7.1 Crear `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-DeleteOverridePolicy.md`.
- [x] 7.2 Crear `SCRUM-215-Matriz-Overrides-Delete.md`.
- [x] 7.3 Crear `SCRUM-215-Pruebas-OverridePolicy-Delete.md`.
- [x] 7.4 Crear `SCRUM-215-E2E-Agent-DeleteOverridePolicy.md`.
- [x] 7.5 Crear `SCRUM-215-Observabilidad-OverridePolicy-Delete.md`.
- [x] 7.6 Crear `SCRUM-215-Compatibilidad-Frontend-DeleteOverridePolicy.md`.
- [x] 7.7 Crear `SCRUM-215-ADR-DeleteOverridePolicy.md`.
- [x] 7.8 Actualizar `Arquitectura-Final/05-Matriz-Reglas-Prioridad-NoAmbiguedad.md` y ADR final.
- [x] 7.9 Expandir `SCRUM-215-DeleteOverridePolicy.md` con comparativa punto por punto contra el TIKET fuente.
- [x] 7.10 Expandir `SCRUM-215-E2E-Agent-DeleteOverridePolicy.md` con matriz completa, comandos, reportes generados, clasificacion E2E, precondiciones y skips.
- [x] 7.11 Actualizar `Arquitectura-Final/08-Pruebas-Criterios-Cierre-Delete.md` si aplica.
- [x] 7.12 Revisar/actualizar documentos agregados en el prompt fuente: implementacion detallada, pruebas generales, observabilidad general y compatibilidad SCRUM-237 si aplica.

## 8. Build and Validation

- [x] 8.1 Ejecutar `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore`.
- [x] 8.2 Ejecutar `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore`.
- [x] 8.3 Ejecutar `dotnet build DocuArchiCore.sln --no-restore`.
- [x] 8.4 Ejecutar tests focalizados de override/rules/delete: `38/38`.
- [x] 8.5 Ejecutar tests disponibles de E2E Agent: `79/79`.
- [x] 8.6 Ejecutar validacion E2E Agent dry-run por matriz completa cuando login/API local funcione.
- [x] 8.7 Reportar E2E real passed/failed/skipped por fixture.

## 9. Publish / Merge / Archive

- [x] 9.1 Publicar PRs satelite y coordinador.
- [x] 9.2 Mergear `MiApp.Services` PR 173.
- [x] 9.3 Mergear `DocuArchi.Api` PR 135.
- [x] 9.4 Mergear `DocuArchiCore` PR 329.
- [x] 9.5 No archivar hasta que OpenSpec y documentacion queden sincronizados con el TIKET fuente.
- [x] 9.6 Ejecutar `opsxj:orchestrate:archive` solo despues de validar/mergear la correccion final `IdUsuarioDa` y aprobar cierre operativo.
