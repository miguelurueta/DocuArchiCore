## Context

- Jira issue key: SCRUM-270
- Jira summary: FIX-DI-ALMACENAMIENTO-ELIMINAR
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-270

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

SCRUMCORE-[ID] — Extraer DI de Storage Engine desde Program.cs a AddStorageEngine Tipo Tech Debt / Refactor estructural Objetivo Extraer toda la composición de dependencias (DI) relacionada con: AlmacenamientoDocumental EliminarDocumento TemporaryUpload CabinetIndex Storage Physical Infrastructure Storage Hosted Services desde: DocuArchi.Api/Program.cs hacia: DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs mediante el método: builder.Services.AddStorageEngine(builder.Configuration); Documento arquitectónico oficial La especificación completa, reglas, restricciones, inventario de servicios, validaciones, pruebas, criterios de aceptación y documentación obligatoria se encuentran en: Docs/Architecture/Core/Prompts/PROMPT-AddStorageEngine-DI-Governance.md Ruta local de referencia: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Core\Prompts\PROMPT-AddStorageEngine-DI-Governance.md Instrucción obligatoria Implementar el ticket siguiendo íntegramente el documento arquitectónico referenciado. No resumir, reinterpretar ni omitir restricciones definidas en dicho documento. Restricciones críticas No cambiar comportamiento funcional. No cambiar endpoints. No cambiar contratos HTTP/JSON. No cambiar SQL. No cambiar reglas de negocio. No cambiar Feature Flags. No cambiar lifetimes DI. No dejar registros duplicados entre Program.cs y AddStorageEngine. Entregable esperado Implementación completa según el documento arquitectónico. Build exitoso. Tests ejecutados. Documentación actualizada. Resumen de archivos modificados y validaciones realizadas.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-270-fix-di-almacenamiento-eliminar.

## PR Composition Strategy

Strategy: pending

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |