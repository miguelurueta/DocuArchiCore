## Context

- Jira issue key: SCRUM-337
- Jira summary: IMPLEMENTACION-CONTRATO-TERCEROS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-337

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Terceros/Remitentes BE-06 - Contrato de permisos tercero ROL ESPERADO Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Define e implementa el contrato transversal de permisos para terceros/remitentes respetando Controller -> Service -> Repository, AppResponses<T> , seguridad por claims/permisos, ErrorCatalog y documentacion enterprise. CONTEXTO ARQUITECTONICO El frontend necesita saber que acciones mostrar, pero la autorizacion real debe ejecutarse siempre en backend. Claims funcionales: ra.interna.tercero.adicionar
ra.interna.tercero.editar
ra.interna.tercero.eliminar Constantes existentes esperadas: DocuArchiRAClaims.TerceroAdicionar
DocuArchiRAClaims.TerceroEditar
DocuArchiRAClaims.TerceroEliminar Ruta legacy validada: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\webservice\WebService_plantilla_validacion.asmx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Global.asax.vb Equivalencia legacy/moderno: RA_VALIDACION_AGREGAR -> DocuArchiRAClaims.TerceroAdicionar / ra.interna.tercero.adicionar . RA_VALIDACION_EDITAR -> DocuArchiRAClaims.TerceroEditar / ra.interna.tercero.editar . RA_VALIDACION_ELIMINAR -> DocuArchiRAClaims.TerceroEliminar / ra.interna.tercero.eliminar . Este contrato aplica a: formulario tercero; crear tercero; editar tercero; eliminar tercero; autocomplete de campos si expone informacion sensible. OBJETIVO Definir e implementar de forma consistente el contrato de permisos para las capacidades de tercero/remitente. El endpoint de formulario debe incluir: type TerceroPermisosDto = {
  puedeAdicionar: boolean;
  puedeEditar: boolean;
  puedeEliminar: boolean;
}; Los endpoints de mutacion deben bloquear la operacion cuando falte el permiso requerido. UBICACION ESPERADA Rutas canonicas por repo: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/ Archivos esperados: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionPermissionService.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionDtos.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorCatalog.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorDescriptor.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorResponseFactory.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs CONTRATO DEL CONTROLLER Todo controller afectado debe: usar [ApiController] ; usar [Authorize] ; retornar AppResponses<T> ; validar claim defaulalias cuando el endpoint lo requiera; resolver requestId desde HttpContext.TraceIdentifier ; No SQL, no acceso directo a repositories, delegar a service/use case; exponer Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . Codigos HTTP esperados: 200 OK cuando el permiso permite consultar o ejecutar; 400 BadRequest para claims invalidos, validaciones funcionales o permisos insuficientes; 500 InternalServerError solo para errores inesperados controlados y sanitizados. CONTRATO DE PERMISOS Reglas: No confiar en flags enviados por frontend. Validar permisos en controller o service segun patron existente. Retornar AppResponses<T> con error estructurado cuando falte permiso. Crear requiere TerceroAdicionar . Editar requiere TerceroEditar . Eliminar requiere TerceroEliminar . Formulario modo crear requiere al menos TerceroAdicionar . Formulario modo editar requiere al menos TerceroEditar . El formulario retorna banderas puedeAdicionar , puedeEditar , puedeEliminar . Las banderas son informacion de renderizado; no reemplazan la autorizacion backend. REGLAS POR ENDPOINT POST /api/PlantillaRadicado/terceros/formulario Retorna TerceroPermisosDto . Evalua permisos segun modo . POST /api/PlantillaRadicado/terceros Exige DocuArchiRAClaims.TerceroAdicionar . PUT /api/PlantillaRadicado/terceros/{idRegistro} Exige DocuArchiRAClaims.TerceroEditar . DELETE /api/PlantillaRadicado/terceros/{idRegistro} Exige DocuArchiRAClaims.TerceroEliminar . Autocomplete de campos de tercero Debe exigir permiso si expone informacion sensible o permite inferir datos restringidos. REPOSITORY Y DATOS Este prompt es principalmente de contrato/autorizacion. Si algun repository resulta impactado, debe: usar DapperCrudEngine ; usar QueryOptions ; usar filtros parametrizados; prohibir consultas armadas por interpolacion con datos del usuario; mantener el acceso a datos fuera del controller y fuera del DTO; devolver errores controlados mediante el patron de errores definido. INYECCION DE DEPENDENCIAS La DI debe implementarse con extension method modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Program.cs debe limitarse a una llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration) Para este modulo, usar una llamada equivalente a: builder.Services.AddTercerosPlantillaValidacion(builder.Configuration) PATRON DE ERRORES La API critica debe implementar y probar: ErrorCatalog ; ErrorDescriptor ; ErrorResponseFactory ; Sanitizacion de errores tecnicos; requestId en errores y meta ; Code funcional en errores y metadata; UserMessage apto para frontend; meta.Status o metaStatus ; respuesta sin trazas, SQL sensible, tokens ni connection strings. Codigos funcionales minimos: TERCEROS_PERMISOS_CLAIM_REQUIRED
TERCEROS_PERMISOS_FORBIDDEN
TERCEROS_PERMISOS_VALIDATION
TERCEROS_PERMISOS_UNEXPECTED OBSERVABILIDAD Agregar logs y metadata controlada con: requestId ; usuarioId si esta disponible; fase o stage ; durationMs ; errorCode ; metaStatus . Prohibido registrar: tokens; passwords; connection strings; contenido documental sensible; SQL sensible con parametros de usuario. DOCUMENTACION TECNICA Crear documentacion tecnica obligatoria en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-contrato-permisos-tercero/ Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Los diagramas deben ser Mermaid o representacion renderizable. Documentar funciones impactadas con: Funciones, parametros, retorno y errores. nombre; parametros; retorno; errores; dependencias; observabilidad. PRUEBAS OBLIGATORIAS Cubrir: build segun impacto; pruebas unitarias del service de permisos; pruebas focales del controller; pruebas de contrato AppResponses<T> ; pruebas de DI para services de permisos; Swagger/OpenAPI expone request/response; usuario con todos los permisos; usuario solo adicion; usuario solo edicion; usuario solo eliminacion; usuario sin permisos; permiso faltante en cada endpoint; formulario retorna banderas de permisos correctas; mutaciones bloquean permiso faltante aunque el frontend envie flags favorables; sanitizacion de errores; requestId , Code , UserMessage y metaStatus presentes en errores. CRITERIOS DE ACEPTACION Todos los endpoints de tercero validan permisos. El formulario retorna banderas de permisos. Los errores de permiso son controlados y trazables. No se exponen acciones no autorizadas como exitosas. Controller ubicado en ruta fisica canonica. Controller usa [ApiController] , [Authorize] y AppResponses<T> . Controller no contiene SQL ni repositories directos. Swagger/OpenAPI documenta request, response y codigos HTTP. Errores usan ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion. Documentacion tecnica y diagramas quedan completos. Pruebas obligatorias pasan o quedan justificadas si alguna no aplica. RESTRICCIONES CRITICAS No confiar en flags enviados por frontend. No relajar autorizacion: la seguridad real debe estar en backend. No construir HTML en backend. No consumir ASMX. No exponer SQL, stack traces, tokens, passwords, connection strings ni contenido documental sensible. No armar consultas por interpolacion con datos de usuario. No acceder a repositories desde controller. No romper contratos existentes fuera del alcance. No cambiar nombres de claims sin actualizar consumidores. No omitir AppResponses<T> . No omitir requestId , Code , UserMessage ni metadata de error. ENTREGABLE FINAL Entregar: contrato de permisos implementado; Controller/Service/DTOs/errores actualizados; DI actualizado; Swagger/OpenAPI actualizado; pruebas unitarias, focales, contrato y DI; documentacion tecnica en la ruta obligatoria; diagramas renderizables; evidencia de build/test ejecutado; resumen de riesgos residuales si aplica.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-337-implementacion-contrato-terceros.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO contract compiles |
| 2 | MiApp.Services | implementation | repo_build | MiApp.DTOs | permission service, catalog and claim helper compile |
| 3 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services | controller and DI compile |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Services, DocuArchi.Api | build, focal tests, OpenSpec strict, docs, architecture review |
