## Context

- Jira issue key: SCRUM-334
- Jira summary: IMPLEMENTACION-API-EDITAR
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-334

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Terceros/Remitentes BE-03 - API editar tercero ROL ESPERADO Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa la API critica de edicion de terceros/remitentes respetando Controller -> Service -> Repository, AppResponses<T> , seguridad por claims/permisos, DapperCrudEngine , QueryOptions , ErrorCatalog y documentacion enterprise. CONTEXTO ARQUITECTONICO Este prompt migra la capacidad legacy de actualizar tercero/remitente seleccionado desde REMITENTE_COR . Servicio legacy origen: WebService_plantilla_validacion.asmx/Service_update_tercero_plantilla_validacion_simplificada Ruta legacy validada: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\webservice\WebService_plantilla_validacion.asmx
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\webservice\WebService_plantilla_validacion.asmx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\js\RadicadorSimplificado\Web_form_radicacion_simpilificada.js Evidencia legacy: WebService_plantilla_validacion.asmx.vb : metodo Service_update_tercero_plantilla_validacion_simplificada . Web_form_radicacion_simpilificada.js : llamada Ajax a ../webservice/WebService_plantilla_validacion.asmx/Service_update_tercero_plantilla_validacion_simplificada . Permiso legacy asociado: RA_VALIDACION_EDITAR . El legacy identificaba el registro por idd/id_registro y actualizaba TomSelect por row_tom[0].id_value . La migracion debe conservar identificacion por id, no por texto visible. OBJETIVO Crear API REST: PUT /api/PlantillaRadicado/terceros/{idRegistro} Debe actualizar el tercero existente en la plantilla asociada a idScript y retornar rowTom actualizado. UBICACION ESPERADA Rutas canonicas por repo: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/ Archivos esperados: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionDtos.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorCatalog.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorDescriptor.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorResponseFactory.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs CONTRATO DEL CONTROLLER El controller debe: usar [ApiController] ; usar [Authorize] ; retornar ActionResult<AppResponses<TerceroOperacionResponseDto>> ; validar claim defaulalias ; validar permiso DocuArchiRAClaims.TerceroEditar ; resolver requestId desde HttpContext.TraceIdentifier ; No SQL, no acceso directo a repositories, delegar a service/use case; exponer Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . Codigos HTTP esperados: 200 OK cuando el tercero se actualiza correctamente; 400 BadRequest para validaciones funcionales, claims invalidos o permisos insuficientes; 500 InternalServerError solo para errores inesperados controlados y sanitizados. CONTRATO Request: type TerceroActualizarRequestDto = {
  idScript: number;
  campos: Record<string, unknown>;
}; Response: type TerceroOperacionResponseDto = {
  idScript: number;
  idRegistro: number;
  rowTom: {
    idValue: number | string;
    texValue: string;
  };
}; La respuesta debe estar envuelta en: AppResponses<TerceroOperacionResponseDto> Los errores deben incluir requestId , Code , UserMessage y metadata con metaStatus . REGLAS FUNCIONALES Validar idRegistro > 0 . Validar idScript > 0 . Validar claim defaulalias . Validar permiso DocuArchiRAClaims.TerceroEditar . Resolver plantilla y primary key por idScript . Validar que idRegistro exista en esa plantilla. Validar unicidad: por primary key debe existir exactamente un registro. Filtrar campos contra metadata. No permitir modificar primary key salvo regla explicita de metadata. Validar campos obligatorios y tipos segun metadata. Validar duplicados de negocio si se actualizan campos unicos. Usar IDapperCrudEngine y QueryOptions . Usar consultas parametrizadas. No usar texValue como fuente para buscar el registro. No consumir ASMX. No construir HTML ni devolver ids DOM legacy. CONSTRUCCION DE ROWTOM Despues de actualizar: Consultar de nuevo el registro por primary key. Construir rowTom con primary key y campos de display. Retornar rowTom para que el frontend reemplace la opcion seleccionada. REPOSITORY Y DATOS El repository debe: usar DapperCrudEngine ; usar QueryOptions ; usar filtros parametrizados; prohibir consultas armadas por interpolacion con datos del usuario; usar RawSelect solo cuando la consulta requiera expresiones SQL o alias complejos; validar whitelist de campos contra metadata antes de actualizar; proteger el update por primary key, plantilla resuelta y filtros parametrizados; mantener el acceso a datos fuera del controller y fuera del DTO; devolver errores controlados mediante el patron de errores definido. INYECCION DE DEPENDENCIAS La DI debe implementarse con extension method modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Program.cs debe limitarse a una llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration) Para este modulo, usar una llamada equivalente a: builder.Services.AddTercerosPlantillaValidacion(builder.Configuration) PATRON DE ERRORES La API critica debe implementar y probar: ErrorCatalog ; ErrorDescriptor ; ErrorResponseFactory ; Sanitizacion de errores tecnicos; requestId en errores y meta ; Code funcional en errores y metadata; UserMessage apto para frontend; meta.Status o metaStatus ; respuesta sin trazas, SQL sensible, tokens ni connection strings. Codigos funcionales minimos: TERCEROS_EDITAR_VALIDATION
TERCEROS_EDITAR_CLAIM_REQUIRED
TERCEROS_EDITAR_FORBIDDEN
TERCEROS_EDITAR_NOT_FOUND
TERCEROS_EDITAR_DUPLICATED_PK
TERCEROS_EDITAR_FIELD_NOT_ALLOWED
TERCEROS_EDITAR_PRIMARY_KEY_CHANGE_FORBIDDEN
TERCEROS_EDITAR_DUPLICATED_FIELD
TERCEROS_EDITAR_REPOSITORY_ERROR
TERCEROS_EDITAR_UNEXPECTED OBSERVABILIDAD Agregar logs y metadata controlada con: requestId ; usuarioId si esta disponible; fase o stage ; durationMs ; errorCode ; metaStatus . Prohibido registrar: tokens; passwords; connection strings; contenido documental sensible; SQL sensible con parametros de usuario. DOCUMENTACION TECNICA Crear documentacion tecnica obligatoria en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-editar-tercero/ Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Los diagramas deben ser Mermaid o representacion renderizable. Documentar funciones impactadas con: Funciones, parametros, retorno y errores. nombre; parametros; retorno; errores; dependencias; observabilidad. PRUEBAS OBLIGATORIAS Cubrir: build segun impacto; pruebas unitarias del service; pruebas focales del controller; pruebas del repository con QueryOptions ; pruebas de contrato AppResponses<TerceroOperacionResponseDto> ; pruebas de DI para controller/service/repository; Swagger/OpenAPI expone request/response; pruebas E2E reales en Tools/e2e-agent para la API completa y el flujo completo del endpoint; editar tercero exitoso; idRegistro invalido; idScript invalido; registro inexistente; consulta por primary key con mas de un resultado; campo no permitido; intento de modificar primary key; duplicado por campo unico; permiso insuficiente; falta claim defaulalias ; error repository controlado; rowTom actualizado; sanitizacion de errores; requestId , Code , UserMessage y metaStatus presentes en errores. CRITERIOS DE ACEPTACION Existe endpoint PUT /api/PlantillaRadicado/terceros/{idRegistro} . Controller ubicado en ruta fisica canonica. Controller usa [ApiController] , [Authorize] y AppResponses<T> . Controller no contiene SQL ni repositories directos. Swagger/OpenAPI documenta request, response y codigos HTTP. Actualiza solo el registro de la plantilla asociada al idScript . Rechaza registro inexistente. Rechaza primary key duplicada. Rechaza usuario sin permiso editar. Retorna rowTom actualizado. No consume ASMX. No depende de texto visible. Repository usa DapperCrudEngine y QueryOptions . Errores usan ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion. Documentacion tecnica y diagramas quedan completos. Pruebas E2E reales en Tools/e2e-agent pasan o queda justificacion formal si el endpoint no aplica. Pruebas obligatorias pasan o quedan justificadas si alguna no aplica. RESTRICCIONES CRITICAS No migrar jQuery, TomSelect, data.d , modales, ids HTML ni estados globales. No construir HTML en backend. No consumir ASMX. No exponer SQL, stack traces, tokens, passwords, connection strings ni contenido documental sensible. No armar consultas por interpolacion con datos de usuario. No acceder a repositories desde controller. No romper contratos existentes fuera del alcance. No cambiar nombres de tablas ni estructura fisica de base de datos. No relajar autorizacion: la seguridad real debe estar en backend. No usar texValue como fuente para buscar el registro. No permitir modificar primary key salvo regla explicita de metadata. No omitir AppResponses<T> . No omitir requestId , Code , UserMessage ni metadata de error. ENTREGABLE FINAL Entregar: codigo implementado en Controller, Service, Repository, DTOs y errores; DI actualizado; Swagger/OpenAPI actualizado; pruebas unitarias, focales, contrato, repository y DI; documentacion tecnica en la ruta obligatoria; diagramas renderizables; evidencia de build/test ejecutado; evidencia de pruebas E2E reales ejecutadas en Tools/e2e-agent ; resumen de riesgos residuales si aplica.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-334-implementacion-api-editar.

## Architecture Alignment With Create Tercero

SCRUM-334 MUST align edit validation with the existing create tercero implementation from `POST /api/PlantillaRadicado/terceros`.

Current baseline to reuse or centralize:

| Concern | Existing create source | Edit requirement |
|---|---|---|
| Claim | `defaulalias` validation in controller/service | Same claim required. |
| Permission | `DocuArchiRAClaims.TerceroAdicionar` | Use `DocuArchiRAClaims.TerceroEditar`. |
| Request validation | Create already validates `campos` before insert | Extract or reuse a shared field-validation pipeline, then add edit-only `idRegistro > 0`. |
| Metadata | `ICamposPlantillaValidacionR.SolicitaCamposPlantillaValidacionPqr` | Same metadata source. |
| Required fields | `Obligatorio_Campo == 1` | Same source of truth. |
| Type/length | `Tipo_Campo` validation for varchar/int/numeric/date | Same rules for edited fields. |
| Email | `Campo_correo_electrnico_pqr == 1` | Same email rule. |
| Field whitelist | Metadata field names and primary key blocked | Same whitelist; primary key change returns edit-specific code. |
| Duplicates | Repository uses `Unico_campo`, `Campo_Iidenti_pqr`, `Campo_nombre_pqr` | Same business identity, excluding current `idRegistro`. |
| RowTom | `BuildRowTomText` prefers identification/name | Same display construction after reload. |

Architectural decision: edit MUST NOT duplicate the metadata-driven validation logic from create. The implementation should extract or reuse a shared validator/helper/service for:

- normalizing `campos` values, including `JsonElement`;
- validating metadata whitelist;
- validating `Obligatorio_Campo`;
- validating `Tipo_Campo` type and length;
- validating `Campo_correo_electrnico_pqr`;
- producing a reusable validation result that create and edit can map to operation-specific error catalogs.

Create and edit remain different use cases around that shared pipeline:

| Boundary | Create | Edit |
|---|---|---|
| Permission | `DocuArchiRAClaims.TerceroAdicionar` | `DocuArchiRAClaims.TerceroEditar` |
| Route/input identity | New record from `idScript` | Existing record from `idRegistro` and `idScript` |
| Persistence | Insert dynamic record | Update dynamic record |
| Existing record check | Not applicable before insert | Required before update |
| Duplicate handling | Reject any existing business duplicate | Reject duplicates excluding current `idRegistro` |
| Primary key | Never accepted from request as identity | Cannot be modified by request |

This keeps validations consistent without hiding edit-specific security and data-integrity rules.

## PR Composition Strategy

Strategy: single_repo

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore https://github.com/miguelurueta/DocuArchiCore/pull/449

Full reconstruct policy: final_pr_only

Full reconstruct rationale: SCRUM-334 changes the endpoint contract and shared validation behavior for the tercero/remitente API. The final PR must validate OpenSpec, build, focal tests, contract tests, DI tests, Swagger/OpenAPI coverage, and the applicable E2E evidence or a formal non-applicability justification.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | OpenSpec valid, shared create/edit validation tests, API contract tests, DI tests, Swagger/OpenAPI evidence, E2E evidence or formal justification |
