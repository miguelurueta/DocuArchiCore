## Context

- Jira issue key: SCRUM-239
- Jira summary: IMPLEMENTACION-POLITICAS-DE-ELIMINACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-239

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

Implementar SCRUM-215 según el prompt técnico completo documentado en: Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/TIKET/SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md Objetivo: Centralizar quirúrgicamente los overrides reales de eliminación documental mediante IDeleteOverridePolicy y DeleteOverridePolicy, preservando compatibilidad funcional, AppResponses, endpoint HTTP, ownership, permisos DocuArchi por gabinete y reglas workflow/logdocuarchi. Alcance obligatorio: Crear IDeleteOverridePolicy, DeleteOverridePolicy, DeleteOverrideDecision, DeleteRestrictionCode y DeletePermissionCode. Adoptar la policy solo en: DeleteRadicadoInventarioRule DeleteSignedDocumentRule DeleteSignedVersionsRule No convertir DeleteOwnershipRule ni DeleteDocuarchiGabinetePermissionRule en override. No tocar la lógica de DeleteWorkflowStateRule. Garantizar default deny y NeverOverride. Usar módulos canónicos: PRODUCCION, WORKFLOW, DOCUARCHI. Mantener GD_PRODUCCION y DA_CONSULTA_LIBRE únicamente como aliases legacy. No cambiar endpoint, AppResponses, contratos frontend, mensajes técnicos ni catálogo de errores. No introducir SQL manual nuevo. Pruebas obligatorias: Unit tests de DeleteOverridePolicy. Matrix tests Regla x Permiso x SourceModule. Tests de reglas actualizadas. Component E2E .NET para todas las restricciones observables. Fixtures y ejecución E2E Agent bajo Tools/e2e-agent según la matriz definida en el archivo técnico. Ejecutar dotnet build, dotnet test y npm.cmd --prefix Tools/e2e-agent test. Documentación obligatoria: Actualizar/crear la documentación indicada en el archivo técnico dentro de: Docs/GestorDocumental/EliminarDocumento/StorageEngine/ Criterio de cierre: Cumplir íntegramente el archivo SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md, reportando archivos modificados, pruebas ejecutadas, E2E ejecutadas/omitidas con motivo, warnings y riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-239-implementacion-politicas-de-eliminacion.