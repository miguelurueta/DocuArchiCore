## Context

- Jira issue key: SCRUM-338
- Jira summary: FIX-RADICACION-SOLICITA-DATOS-ACTIVIDAD-INICIO-FLUJO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-338

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT-07-BE-FIX-RAWSELECT-SOLICITA-DATOS-ACTIVIDAD-INICIO-FLUJO Objetivo Realizar un ajuste quirurgico para corregir el error SQL en la funcion migrada Solicita_datos_actividad_inicio_flujo , preservando el comportamiento legacy y sin modificar contratos publicos. ROL ESPERADO Actua como arquitecto backend senior .NET del ecosistema DocuArchiCore, especializado en migracion legacy, repositorios con DapperCrudEngine , QueryOptions , pruebas unitarias focales y fixes quirurgicos sin cambios de contrato. Contexto Al consumir la API de radicacion falla la consulta de actividad inicial de flujo con un error SQL similar a: GetAllAsync You have an error in your SQL syntax ... near '0 AS IdUsuarioWorkflowFlujoTrabajo FROM wf_registro_actividaes_flujos_trabajo' La tabla wf_registro_actividaes_flujos_trabajo si tiene la columna: ID_USUARIO_WORKFLOW int(10) unsigned DEFAULT NULL La documentacion legacy de referencia indica que si ID_USUARIO_WORKFLOW es NULL , la migracion debe retornar 0 : Docs/Workflow/Flujo/SCRUM-83-Migracion-Legacy.md Causa Esperada En: MiApp.Repository/Repositorio/Workflow/Flujo/SolicitaDatosActividadInicioFlujoRepository.cs la consulta usa QueryOptions.Columns con una expresion SQL: "COALESCE(ID_USUARIO_WORKFLOW, 0) AS IdUsuarioWorkflowFlujoTrabajo" DapperCrudEngine.BuildSql sanitiza cada entrada de Columns con Sanitize(c) . Esa sanitizacion es adecuada para nombres simples de columna, pero no para expresiones SQL. El resultado puede convertir: COALESCE(ID_USUARIO_WORKFLOW, 0) en una forma invalida similar a: COALESCEID_USUARIO_WORKFLOW 0 Alcance Cambiar unicamente esta consulta para que use RawSelect en lugar de Columns , preservando: mismo SELECT funcional; misma tabla; mismos filtros; mismos alias; mismo Limit ; mismo manejo de errores; mismo comportamiento legacy NULL -> 0 . Implementacion Esperada En SolicitaDatosActividadInicioFlujoRepository.cs , reemplazar: Columns =
[
    "ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO AS IdRegistroActividadFlujoTrabajo",
    "listado_actividades_workflow_Id_Actividad AS IdActividadFlujoTrabajo",
    "COALESCE(ID_USUARIO_WORKFLOW, 0) AS IdUsuarioWorkflowFlujoTrabajo"
], por: RawSelect = string.Join(", ",
[
    "ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO AS IdRegistroActividadFlujoTrabajo",
    "listado_actividades_workflow_Id_Actividad AS IdActividadFlujoTrabajo",
    "COALESCE(ID_USUARIO_WORKFLOW, 0) AS IdUsuarioWorkflowFlujoTrabajo"
]), Columns debe quedar vacio o no debe contener la expresion COALESCE . Restricciones No modificar DapperCrudEngine globalmente. No cambiar contratos, DTOs, modelos ni respuesta de la API. No cambiar filtros, tabla, alias, Limit ni manejo de errores. No cambiar nombres de propiedades ni alias SQL. No introducir SQL concatenado con valores de entrada. No poblar simultaneamente Columns y RawSelect para esta consulta. No modificar servicios, controllers ni DI si no hay impacto directo. Mantener el comportamiento legacy: si ID_USUARIO_WORKFLOW es NULL , debe retornar 0 . RESTRICCIONES CRITICAS Este prompt no debe crear API nueva, controller nuevo, endpoint nuevo ni contrato HTTP nuevo. Este prompt no debe modificar Program.cs , DI ni extension methods porque el alcance esperado es solo repository y prueba focal. Si durante la implementacion se descubre que existe impacto real en API/controller, detener el cambio y solicitar decision arquitectonica antes de continuar. Si excepcionalmente se autoriza tocar API/controller, debe ubicarse en DocuArchi.Api/Controllers/<Dominio>/<Componente>/ , usar [ApiController] , [Authorize] , AppResponses<T> , Swagger/OpenAPI, no SQL, no acceso directo a repositorios desde controller y delegar a service/use case. Si excepcionalmente se autoriza tocar DI, debe hacerse mediante extension method modular en DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs y Program.cs debe limitarse a una llamada de alto nivel builder.Services.Add<Modulo>(builder.Configuration) . Si excepcionalmente se autoriza tocar API critica, debe aplicar ErrorCatalog , ErrorDescriptor , ErrorResponseFactory , requestId , Code , UserMessage , sanitizacion y documentacion de errores. No registrar en logs tokens, passwords, connection strings, contenido documental, SQL sensible, rutas fisicas ni stack traces completos. No exponer ni persistir datos sensibles adicionales. Mantener trazabilidad tecnica con requestId , usuarioId , durationMs , errorCode y metaStatus solo si el flujo existente ya los maneja; no introducir observabilidad nueva fuera del alcance del fix. Pruebas Obligatorias Agregar o ajustar una prueba unitaria en: tests/TramiteDiasVencimiento.Tests/SolicitaDatosActividadInicioFlujoRepositoryTests.cs Nombre sugerido: SolicitaDatosActividadInicioFlujoAsync_DebeUsarRawSelectParaCoalesceUsuarioWorkflow La prueba debe capturar el QueryOptions enviado a: GetAllAsync<SolicitaDatosActividadInicioFlujo> y validar: RawSelect contiene COALESCE(ID_USUARIO_WORKFLOW, 0) AS IdUsuarioWorkflowFlujoTrabajo . RawSelect contiene las tres columnas esperadas en el mismo orden funcional. Columns queda vacio o no contiene la expresion COALESCE . TableName sigue siendo wf_registro_actividaes_flujos_trabajo . Filters contiene wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO . Filters contiene ACTIVIDAD_INICIO . Limit = 1 . DefaultAlias se trimmea correctamente. GetAllAsync<SolicitaDatosActividadInicioFlujo> se invoca una sola vez. Mantener las pruebas existentes: id de flujo invalido retorna validacion; alias vacio retorna validacion; sin registros retorna ceros; con datos retorna registro; IdUsuarioWorkflowFlujoTrabajo = 0 preserva el comportamiento legacy. Comando De Prueba Ejecutar prueba focal: dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter FullyQualifiedName~SolicitaDatosActividadInicioFlujoRepositoryTests Si el ambiente no permite ejecutar dotnet test , documentar el bloqueo y dejar la prueba agregada. DOCUMENTACION TECNICA Antes de cerrar, ubicar y actualizar documentacion existente relacionada con la funcion migrada: Docs/Workflow/Flujo/SCRUM-83-Migracion-Legacy.md
Docs/Workflow/Flujo/SCRUM-83-Integracion-Backend.md Si el flujo del SCRUM exige documentacion canonica adicional, crear o actualizar: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
  01-Resumen.md
  02-Cambios-Tecnicos.md
  05-Pruebas.md Para este fix, documentar como minimo: funcion modificada; ruta del repository; parametros; retorno; errores; razon de usar RawSelect ; pruebas ejecutadas; pruebas no ejecutadas y motivo. La documentacion debe describir funciones, parametros, retorno y errores de la funcion modificada. Si se detecta impacto API/end-to-end no previsto, crear tambien: 05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Ese impacto no hace parte del alcance esperado y debe quedar aprobado antes de implementarse. Criterios De Aceptacion La consulta generada conserva COALESCE(ID_USUARIO_WORKFLOW, 0) sin sanitizacion destructiva. La API de radicacion deja de fallar por sintaxis SQL en esta consulta. No hay cambios en contratos, DTOs, modelos ni respuesta publica. No se modifica DapperCrudEngine . La prueba focal valida RawSelect , filtros, tabla, alias y Limit . El comportamiento legacy NULL -> 0 queda cubierto. ENTREGABLE FINAL Entregar: archivo repository modificado; prueba unitaria agregada o ajustada; documentacion tecnica actualizada o motivo para no actualizarla; comando de prueba ejecutado y resultado; confirmacion de que no se tocaron API/controller, DI, DTOs, modelos ni DapperCrudEngine ; riesgos residuales si no fue posible ejecutar pruebas.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-338-fix-radicacion-solicita-datos-actividad.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

Validation Mode: full_reconstruct

Rationale:

- El fix original de SCRUM-338 modifica `MiApp.Repository` para cambiar la consulta de `SolicitaDatosActividadInicioFlujoRepository` de `Columns` a `RawSelect`.
- La validacion y trazabilidad central se concentran en `DocuArchiCore` mediante OpenSpec, documentacion y pruebas.
- Durante las pruebas E2E reales de radicacion se detectaron ajustes compatibles adicionales en radicacion para datos resueltos por backend: `Destinatario_Cor`, `USUARIO_RESPONSABLE`, `Asunto` y normalizacion defensiva de `Remitente_Cor` cuando el front envia `Nombre|Identificacion`.
- Los cambios son compatibles hacia adelante: no crean endpoint, no cambian contratos HTTP publicos, no modifican `Program.cs`, no introducen DI nuevo y no cambian `DapperCrudEngine` globalmente.
- La integracion final debe reconstruir desde el estado completo de repos involucrados para evitar validar un PR parcial que omita cambios satelite requeridos por el flujo E2E.

## E2E Validation Requirement

- Este cambio requiere E2E real en `Tools/e2e-agent` para el flujo de radicacion afectado.
- Flujo minimo requerido: `POST /api/radicacion/registrar-entrante`.
- Comando ejecutado:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target registrar-entrante --input-file "D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\reports\api-e2e-auto-20260715T220953Z-registrar-entrante\api-e2e-auto-20260715T220953Z.inputs.json" --allow-mutations
```

- Evidencia generada:
  - JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260715T221741Z-registrar-entrante/api-e2e-auto-20260715T221741Z.summary.json`
  - HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260715T221741Z-registrar-entrante/api-e2e-auto-20260715T221741Z.report.html`
- Resultado: `passed`, HTTP `200`, contrato valido, `1/1` pasos ejecutados, `0` fallos, `0` warnings.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | full_reconstruct | none | build/test consumers |
| 2 | MiApp.Repository | implementation | full_reconstruct | MiApp.DTOs | focal repository tests pass |
| 3 | MiApp.Services | implementation | full_reconstruct | MiApp.DTOs, MiApp.Repository | focal service tests pass |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services | OpenSpec review, focal tests and E2E evidence pass |
