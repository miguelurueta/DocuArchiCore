## Context

- Jira issue key: SCRUM-275
- Jira summary: VAIDACION-OPSX-CODE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-275

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

PROMPT ARQUITECTONICO — OPSXJ GOVERNANCE SCRUM-[ID] — INTEGRAR BACKEND-ARCHITECTURE-REVIEW AL FLUJO OPSXJ SIN ROMPER FLUJO EXISTENTE (ENTERPRISE FINAL — Orchestrate New Task Alignment + Skill-Based Review Gate + Publish Safety + No Regression) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ESPERADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actua como Arquitecto Senior .NET / Backend Enterprise y responsable de tooling multi-repo opsxj . Tu responsabilidad es integrar el estandar arquitectonico backend-architecture-review al flujo: opsxj:orchestrate:new
opsxj:orchestrate:publish sin romper: creacion de OpenSpec; lectura de Jira; generacion de PR coordinador; deteccion de repos impactados; sync.md ; workspace guard ; PR Composition Strategy; publicacion de PRs satelite; archive; cierre Jira. El cambio debe ser incremental, testeable, compatible hacia atras y sin reescribir el flujo existente. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actualmente el comando: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-266 -NonInteractive genera artefactos OpenSpec desde Jira: proposal.md
design.md
tasks.md
spec.md
sync.md La generacion ocurre en: Tools/jira-open/opsxj.ps1 funcion: Write-ChangeArtifacts Problema detectado: El tasks.md inicial nace con tareas genericas y algunas inducen deuda tecnica, por ejemplo: Registrar interfaces en Program.cs Eso contradice la gobernanza actual: Program.cs = bootstrap alto nivel
DI nuevo = extension method del modulo Tambien falta que las tareas nazcan alineadas con: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md El objetivo no es descubrir deuda al final, sino evitar que el agente la cree desde el inicio. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Implementar una integracion segura del estandar arquitectonico al flujo opsxj : orchestrate:new debe crear tareas ya alineadas al estandar. La implementacion debe trabajar contra esas tareas. Antes de orchestrate:publish , debe existir revision arquitectonica basada en el SKILL. Si el codigo cambia despues de la revision, la revision queda invalida. orchestrate:publish no debe publicar si la revision esta ausente, fallida o desactualizada. Flujo esperado: opsxj:orchestrate:new
  ↓
tasks.md nace alineado al backend-architecture-review
  ↓
implementacion
  ↓
backend-architecture-review
  ↓
evidencia ligada a commit HEAD
  ↓
opsxj:orchestrate:publish
  ↓
PRs publicados ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FUENTE NORMATIVA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ La fuente normativa inicial es: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md Si durante el SCRUM ya existe el skill real: .codex/skills/backend-architecture-review/SKILL.md usar ese como fuente principal y mantener el documento de Docs como referencia tecnica. PROHIBIDO: inventar reglas que contradigan el documento; reemplazar el documento por reglas internas dispersas; duplicar reglas sin referencia; usar criterio libre del agente como gate. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RESTRICCIONES CRITICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PROHIBIDO: reescribir completo opsxj.ps1 ; cambiar el formato de sync.md ; romper orchestrate:new ; romper orchestrate:publish ; romper orchestrate:archive ; saltarse Assert-TasksCompletedForFlow ; saltarse Assert-OpenSpecReviewGate ; saltarse Assert-PrCompositionStrategy ; eliminar workspace guard ; cambiar transiciones Jira existentes; publicar PRs sin pasar los gates existentes; exigir migracion de documentacion historica; bloquear por deuda historica fuera del diff; ejecutar E2E siempre; crear reglas que modifiquen repos satelite sin diff real; introducir dependencias externas nuevas sin justificacion. PERMITIDO: actualizar la plantilla inicial de tasks.md ; agregar referencia normativa al skill en proposal.md y design.md ; agregar archivo nuevo de evidencia de revision; agregar una nueva funcion de gate antes de publish; agregar pruebas del tooling; agregar modo advisory si se requiere despliegue gradual; agregar validaciones changed-only. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ IMPLEMENTACION POR FASES OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FASE 1 — ALINEAR TASKS DESDE orchestrate:new Modificar unicamente la generacion de artefactos en: Tools/jira-open/opsxj.ps1 funcion: Write-ChangeArtifacts Actualizar el bloque $tasks para que nazca con secciones reales: 1. Discovery
2. Validacion Arquitectonica Inicial
3. Especificacion
4. Implementacion Por Repo
5. Documentacion Tecnica
6. Pruebas
7. Revision Arquitectonica Antes De Publish
8. Publicacion
9. Cierre Debe eliminarse cualquier tarea que sugiera registrar DI directamente en Program.cs . Texto obligatorio dentro de tasks.md : Leer y aplicar Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md. Tareas minimas obligatorias: ## 2. Validacion Arquitectonica Inicial

- [ ] 2.1 Leer `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- [ ] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [ ] 2.3 Confirmar rutas destino antes de crear archivos.
- [ ] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [ ] 2.5 Confirmar ruta de documentacion tecnica esperada `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`.

## 4. Implementacion Por Repo

- [ ] 4.1 Controller solo en `DocuArchi.Api` si aplica.
- [ ] 4.2 DTOs solo en `MiApp.DTOs` si aplica.
- [ ] 4.3 Models solo en `MiApp.Models` si aplica.
- [ ] 4.4 Services/UseCases solo en `MiApp.Services` si aplica.
- [ ] 4.5 Repositories solo en `MiApp.Repository` usando `DapperCrudEngine + QueryOptions`.
- [ ] 4.6 DI nuevo en extension method del modulo, nunca directamente en `Program.cs`.

## 5. Documentacion Tecnica

- [ ] 5.1 Crear/actualizar documentacion en `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`.
- [ ] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [ ] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [ ] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [ ] 6.1 Ejecutar build.
- [ ] 6.2 Ejecutar tests unitarios/focales.
- [ ] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [ ] 6.4 Ejecutar DI tests si toca composicion.
- [ ] 6.5 Ejecutar E2E en `Tools/e2e-agent/` si el cambio es grande o end to end.

## 7. Revision Arquitectonica Antes De Publish

- [ ] 7.1 Ejecutar revision contra `backend-architecture-review`.
- [ ] 7.2 Registrar evidencia de revision ligada al commit HEAD.
- [ ] 7.3 Corregir hallazgos bloqueantes antes de `orchestrate:publish`. La numeracion puede ajustarse si el archivo ya tiene otras secciones, pero el contenido no puede omitirse. FASE 2 — REFERENCIAR EL ESTANDAR EN proposal.md Y design.md Actualizar Write-ChangeArtifacts para agregar referencia a: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md en: proposal.md
design.md Debe quedar claro que: el SCRUM debe cumplir rutas por repo; documentacion tecnica por SCRUM; DI fuera de Program.cs ; repositories con DapperCrudEngine + QueryOptions ; manejo de errores API critico cuando aplique; pruebas y E2E segun riesgo. FASE 3 — EVIDENCIA DE REVISION ARQUITECTONICA Crear un archivo de evidencia por cambio: openspec/changes/<change>/architecture-review.json Formato minimo: {
  "schemaVersion": "1.0.0",
  "changeName": "<change>",
  "issueKey": "SCRUM-000",
  "skill": "backend-architecture-review",
  "skillSource": "Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md",
  "reviewedAtUtc": "YYYY-MM-DDTHH:mm:ssZ",
  "reviewedBy": "Codex",
  "commitSha": "<HEAD>",
  "status": "passed",
  "findings": [],
  "requiredE2E": false,
  "e2eEvidence": null
} Estados permitidos: passed
failed
advisory Regla: Si HEAD actual != architecture-review.json.commitSha, la revision esta desactualizada. FASE 4 — GATE ANTES DE orchestrate:publish Agregar funcion nueva: Assert-ArchitectureReviewGate No reemplazar ningun gate existente. Debe llamarse en: Invoke-OrchestratePublish despues de: Assert-OpenSpecReviewGate y antes de publicar PRs satelite. Orden recomendado: Invoke-WorkspaceGuardGate ...
Assert-TasksCompletedForFlow ...
Assert-OpenSpecReviewGate ...
Assert-ArchitectureReviewGate ...
Assert-PrCompositionStrategy ... El gate debe validar: existe architecture-review.json ; status = passed ; skill = backend-architecture-review ; commitSha coincide con HEAD actual; reviewedAtUtc no esta vacio; si requiredE2E = true , existe evidencia E2E; no hay findings bloqueantes. Si falla: Policy enforced: backend architecture review is required before opsxj:orchestrate:publish. FASE 5 — MODO ADVISORY CONTROLADO Si se requiere adopcion gradual, permitir variable: OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE Valores: required
advisory
off Default recomendado: required Si se decide comenzar en advisory , debe documentarse explicitamente y agregarse tarea para pasarlo a required . PROHIBIDO: dejar off como default; silenciar fallas sin log; permitir publish con review desactualizada en modo required . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear: Docs/Architecture/Core/Opsxj/SCRUM-[ID]-backend-architecture-review-gate/ con: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Flujo-Opsxj.md
04-Evidencia-Architecture-Review.md
05-Pruebas.md Debe documentar: punto exacto de integracion en Write-ChangeArtifacts ; punto exacto de gate en Invoke-OrchestratePublish ; formato de architecture-review.json ; comportamiento cuando HEAD cambia despues de revision; variables de configuracion; modo advisory/required; comandos de prueba; riesgos residuales. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBAS OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Agregar o actualizar pruebas en: Tools/jira-open/ Pruebas minimas: test-opsxj-orchestrate-new-architecture-tasks.ps1
test-opsxj-architecture-review-gate.ps1 Validar: orchestrate:new genera tasks.md con referencia al skill. tasks.md no contiene Registrar interfaces en Program.cs . tasks.md contiene repository con DapperCrudEngine + QueryOptions . tasks.md contiene DI en extension method del modulo. tasks.md contiene documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ . tasks.md contiene E2E en Tools/e2e-agent/ cuando aplique. orchestrate:publish falla si no existe architecture-review.json . orchestrate:publish falla si status != passed . orchestrate:publish falla si commitSha != HEAD . orchestrate:publish pasa si la evidencia es valida. Actualizar suite si existe: Tools/jira-open/test-opsxj-orchestrated-suite.ps1 ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ VALIDACIONES OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Ejecutar: npm.cmd --prefix Tools/jira-open test Ejecutar pruebas focales nuevas: npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-new-architecture-tasks
npm.cmd --prefix Tools/jira-open run opsxj:test-architecture-review-gate Validar OpenSpec si el cambio se implementa bajo SCRUM: openspec.cmd validate <change> --strict No ejecutar E2E para este cambio salvo que el tooling modifique runtime funcional de API. Este cambio es tooling/gobernanza. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CRITERIOS DE ACEPTACION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Debe cumplirse: orchestrate:new genera tareas alineadas al estandar. tasks.md referencia backend-architecture-review . tasks.md no induce registro DI en Program.cs . tasks.md exige repositorios con DapperCrudEngine + QueryOptions . tasks.md exige documentacion en Core/SCRUM-ID-asunto . tasks.md exige E2E en Tools/e2e-agent/ para cambios grandes/end-to-end. proposal.md y design.md referencian el estandar. Existe architecture-review.json como evidencia. orchestrate:publish bloquea si no hay revision. orchestrate:publish bloquea si la revision no corresponde al HEAD actual. No se rompen gates existentes. No se cambia sync.md . No se rompe orchestrate:archive . Pruebas del tooling exitosas. Documentacion tecnica creada. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ENTREGABLE FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Entregar: archivos modificados; resumen de cambios en Write-ChangeArtifacts ; resumen de cambios en Invoke-OrchestratePublish ; formato final de architecture-review.json ; pruebas agregadas; comandos ejecutados; resultado de pruebas; riesgos residuales; modo final del gate: required , advisory u off ; confirmacion de que no se altero sync.md ni archive. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ INSTRUCCION FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Integra backend-architecture-review al flujo opsxj de forma incremental y segura: las tareas deben nacer alineadas desde orchestrate:new , la revision debe ejecutarse antes de orchestrate:publish , la evidencia debe quedar ligada al commit revisado y ningun PR debe publicarse si el HEAD actual no corresponde a una revision arquitectonica aprobada. No reescribas el tooling. No rompas gates existentes. No migres deuda historica. No publiques PRs si la revision arquitectonica falta, falla o esta desactualizada.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-275-vaidacion-opsx-code.

## PR Composition Strategy

Strategy: single_repo

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR https://github.com/miguelurueta/DocuArchiCore/pull/355

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | tooling tests, multi-repo build and OpenSpec validation |
