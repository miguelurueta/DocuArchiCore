## Context

- Jira issue key: SCRUM-336
- Jira summary: IMPLEMENTACION-API-TERCERO-AUTO-COMPLETE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-336

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Terceros/Remitentes BE-05 - API candidata autocomplete campos de tercero ROL ESPERADO Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Explora e implementa, solo si aplica, la API candidata de autocomplete para campos de terceros/remitentes respetando Controller -> Service -> Repository, AppResponses<T> , seguridad por claims, DapperCrudEngine , QueryOptions , Swagger/OpenAPI y documentacion enterprise. CONTEXTO ARQUITECTONICO La exploracion determino que el formulario dinamico de tercero debe soportar autocomplete/listas para todos sus campos cuando la metadata backend lo indique. Esta API no fue confirmada como existente en el backend moderno. Debe tratarse como API candidata nueva, pendiente de confirmar contra legacy/backend antes de implementar. Ruta legacy base validada: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\webservice\WebService_plantilla_validacion.asmx
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\webservice\WebService_plantilla_validacion.asmx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\js\RadicadorSimplificado\Web_form_radicacion_simpilificada.js Evidencia legacy relacionada: El formulario y CRUD simplificado de terceros usan WebService_plantilla_validacion.asmx . La construccion de opciones visibles se apoya en row_tom /TomSelect en el JS legacy. Este prompt sigue siendo candidato: antes de implementar, validar si el autocomplete por campo existe como funcion legacy independiente o si debe derivarse de metadata de Service_solicita_estructura_formulario_registro_validacion_externo_id . OBJETIVO Explorar y, si no existe equivalente moderno, crear API REST: POST /api/PlantillaRadicado/terceros/campos/autocomplete Debe retornar opciones para un campo especifico del formulario de tercero. UBICACION ESPERADA Rutas canonicas por repo: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/ Archivos esperados si se crea API nueva: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionDtos.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs CONTRATO DEL CONTROLLER Si se crea endpoint nuevo, el controller debe: usar [ApiController] ; usar [Authorize] ; retornar ActionResult<AppResponses<List<RowTomSelectDto>>> ; validar claim defaulalias ; resolver requestId desde HttpContext.TraceIdentifier ; No SQL, no acceso directo a repositories, delegar a service/use case; exponer Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . Codigos HTTP esperados: 200 OK con opciones o respuesta funcional sin resultados; 400 BadRequest para validaciones funcionales o claims invalidos; 500 InternalServerError solo para errores inesperados controlados y sanitizados. CONTRATO PROPUESTO Request: type TerceroCampoAutocompleteRequestDto = {
  idScript: number;
  nombreCampo: string;
  textoBuscado: string;
}; Response: type RowTomSelectDto = {
  idValue: string | number | null;
  texValue: string;
}; Wrapper: AppResponses<List<RowTomSelectDto>> REGLAS FUNCIONALES Antes de crear API nueva, buscar si existe endpoint moderno equivalente. Documentar si se reutiliza endpoint existente o si se crea uno nuevo. Validar idScript > 0 . Validar nombreCampo no vacio. Validar claim defaulalias . Confirmar que nombreCampo pertenece a metadata del idScript . Rechazar campos que no pertenecen a la plantilla. Resolver fuente de datos/lista/autocomplete desde metadata. Retornar contrato { idValue, texValue } cuando aplique. Si el campo es texto libre sin fuente, retornar respuesta funcional sin resultados o indicar que no aplica. No usar texto visible de otro control como identificador. Usar consultas parametrizadas. CANDIDATOS DE METADATA Revisar flags como: tipo_iteractua_campo
tipo_agrupacion_campo
Campo_clasifcacion_identificacion_pqr
Campo_clasificacion_poblacion_pqr
Campo_clasificacion_sexo_pqr
Campo_Iidenti_pqr
Campo_nombre_pqr REPOSITORY Y DATOS El repository debe: usar DapperCrudEngine ; usar QueryOptions ; usar filtros parametrizados; prohibir consultas armadas por interpolacion con datos del usuario; validar metadata y whitelist de nombreCampo antes de consultar; limitar resultados si aplica para evitar respuestas masivas; mantener el acceso a datos fuera del controller y fuera del DTO; devolver errores controlados mediante el patron de errores definido. INYECCION DE DEPENDENCIAS La DI debe implementarse con extension method modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Program.cs debe limitarse a una llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration) Para este modulo, usar una llamada equivalente a: builder.Services.AddTercerosPlantillaValidacion(builder.Configuration) PATRON DE ERRORES Si se crea o ajusta endpoint, debe implementar y probar: ErrorCatalog ; ErrorDescriptor ; ErrorResponseFactory ; Sanitizacion de errores tecnicos; requestId en errores y meta ; Code funcional en errores y metadata; UserMessage apto para frontend; meta.Status o metaStatus ; respuesta sin trazas, SQL sensible, tokens ni connection strings. Codigos funcionales minimos: TERCEROS_AUTOCOMPLETE_VALIDATION
TERCEROS_AUTOCOMPLETE_CLAIM_REQUIRED
TERCEROS_AUTOCOMPLETE_FIELD_NOT_ALLOWED
TERCEROS_AUTOCOMPLETE_NOT_APPLICABLE
TERCEROS_AUTOCOMPLETE_REPOSITORY_ERROR
TERCEROS_AUTOCOMPLETE_UNEXPECTED OBSERVABILIDAD Agregar logs y metadata controlada con: requestId ; usuarioId si esta disponible; fase o stage ; durationMs ; errorCode ; metaStatus . Prohibido registrar: tokens; passwords; connection strings; contenido documental sensible; SQL sensible con parametros de usuario. DOCUMENTACION TECNICA Antes de crear documentos nuevos, ubicar documentacion existente, actualizarla y solicitar ruta si no se encuentra. Crear documentacion tecnica obligatoria en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-autocomplete-campos-tercero/ Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Los diagramas deben ser Mermaid o representacion renderizable. Documentar funciones impactadas con: Funciones, parametros, retorno y errores. nombre; parametros; retorno; errores; dependencias; observabilidad. PRUEBAS OBLIGATORIAS Cubrir: build segun impacto; pruebas unitarias del service; pruebas focales del controller; pruebas del repository con QueryOptions ; pruebas de contrato AppResponses<List<RowTomSelectDto>> ; pruebas de DI si se agrega o ajusta servicio; Swagger/OpenAPI expone request/response si se crea endpoint; pruebas E2E reales en Tools/e2e-agent para la API completa y el flujo completo del endpoint si se crea API nueva; campo con autocomplete exitoso; campo sin fuente de datos; campo inexistente; idScript invalido; falta claim defaulalias ; error repository controlado; sanitizacion de errores; requestId , Code , UserMessage y metaStatus presentes en errores. CRITERIOS DE ACEPTACION Queda documentado si existia endpoint equivalente o si se creo uno nuevo. Si se crea API, existe POST /api/PlantillaRadicado/terceros/campos/autocomplete . Controller ubicado en ruta fisica canonica. Controller usa [ApiController] , [Authorize] y AppResponses<T> . Controller no contiene SQL ni repositories directos. Swagger/OpenAPI documenta request, response y codigos HTTP. La API valida que el campo pertenezca al idScript . Retorna AppResponses<List<RowTomSelectDto>> . Soporta sin resultados de forma controlada. No rompe autoCompleteTercero . Repository usa DapperCrudEngine y QueryOptions . Documentacion tecnica y diagramas quedan completos. Pruebas E2E reales en Tools/e2e-agent pasan o queda justificacion formal si se decide no crear API nueva. Pruebas obligatorias pasan o quedan justificadas si alguna no aplica. RESTRICCIONES CRITICAS No crear API nueva sin buscar primero equivalente moderno. No usar texto visible de otro control como identificador. No construir HTML en backend. No consumir ASMX. No exponer SQL, stack traces, tokens, passwords, connection strings ni contenido documental sensible. No armar consultas por interpolacion con datos de usuario. No acceder a repositories desde controller. No romper autoCompleteTercero . No omitir AppResponses<T> . No omitir pruebas de metadata del campo. ENTREGABLE FINAL Entregar: decision documentada: reutilizar endpoint existente o crear endpoint nuevo; codigo implementado si aplica en Controller, Service, Repository y DTOs; DI actualizado si aplica; Swagger/OpenAPI actualizado si aplica; pruebas unitarias, focales, contrato, repository y DI segun impacto; documentacion tecnica en la ruta obligatoria; diagramas renderizables; evidencia de build/test ejecutado; evidencia de pruebas E2E reales ejecutadas en Tools/e2e-agent si se crea API nueva; resumen de riesgos residuales si aplica.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-336-implementacion-api-tercero-auto-complete.

## DTO Decision

- No reutilizar `MiApp.DTOs.DTOs.General.rowTomSelect` para el nuevo endpoint. Es un contrato legacy, de nombre no estandar, con `idValue` entero y campo adicional `textValueDescritipo` que no pertenece al contrato de SCRUM-336.
- No reutilizar `ReturnAutoComplete` ni `ParameterAutoComplete` para este flujo. Esos DTOs permiten una semantica basada en tabla/campo enviados por cliente, contraria a la regla de resolver y validar el campo contra metadata backend.
- Usar un DTO especifico de dominio en `MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion`, por ejemplo `TerceroCampoAutocompleteOptionDto`, con `object? IdValue` y `string TexValue`.
- `TerceroRowTomDto` puede servir como referencia estructural, pero no debe convertirse en contrato compartido si queda semanticamente ligado a operaciones CRUD (`TerceroOperacionResponseDto.RowTom`).
- El contrato publico debe serializarse como `idValue` y `texValue` bajo `AppResponses<List<TerceroCampoAutocompleteOptionDto>>`, sin campos extra.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR #452

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation_required | repo_build | none | DTO contract compiles and exposes `TerceroCampoAutocompleteOptionDto` without legacy DTO reuse |
| 2 | MiApp.Repository | implementation_required | repo_build | MiApp.DTOs | QueryOptions autocomplete repository compiles and focal repository tests pass |
| 3 | MiApp.Services | implementation_required | repo_build | MiApp.DTOs, MiApp.Repository | Service validation and metadata tests pass |
| 4 | DocuArchi.Api | implementation_required | repo_build | MiApp.DTOs, MiApp.Services | Controller contract tests pass and endpoint is additive |
| 5 | DocuArchiCore | coordinator_final | full_reconstruct | all implementation PRs | Build, focal tests, OpenSpec validate, docs-review and architecture-review evidence present |
