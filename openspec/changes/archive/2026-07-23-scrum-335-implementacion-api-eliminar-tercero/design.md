## Context

- Jira issue key: SCRUM-335
- Jira summary: IMPLEMENTACION-API-ELIMINAR-TERCERO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-335

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Terceros/Remitentes BE-04 - API eliminar tercero ROL ESPERADO Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa la API critica de eliminacion de terceros/remitentes respetando Controller -> Service -> Repository, AppResponses<T> , seguridad por claims/permisos, DapperCrudEngine , QueryOptions , ErrorCatalog y documentacion enterprise. CONTEXTO ARQUITECTONICO Este prompt migra la capacidad legacy de eliminar tercero/remitente seleccionado. Servicio legacy origen: WebService_plantilla_validacion.asmx/Service_delete_tercero_plantilla_validacion_simplificada Ruta legacy validada: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\webservice\WebService_plantilla_validacion.asmx
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\webservice\WebService_plantilla_validacion.asmx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\js\RadicadorSimplificado\Web_form_radicacion_simpilificada.js Evidencia legacy: WebService_plantilla_validacion.asmx.vb : metodo Service_delete_tercero_plantilla_validacion_simplificada . Web_form_radicacion_simpilificada.js : llamada Ajax a ../webservice/WebService_plantilla_validacion.asmx/Service_delete_tercero_plantilla_validacion_simplificada . Permiso legacy asociado: RA_VALIDACION_ELIMINAR . El legacy eliminaba por id_registro y removia la opcion del TomSelect por row_tom[0].id_value . La API moderna debe eliminar por id y retornar informacion suficiente para limpiar el selector. OBJETIVO Crear API REST: DELETE /api/PlantillaRadicado/terceros/{idRegistro} Debe eliminar el registro de la plantilla de validacion asociada a idScript . UBICACION ESPERADA Rutas canonicas por repo: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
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
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs CONTRATO DEL CONTROLLER El controller debe: usar [ApiController] ; usar [Authorize] ; retornar ActionResult<AppResponses<TerceroOperacionResponseDto>> ; validar claim defaulalias ; validar permiso DocuArchiRAClaims.TerceroEliminar ; resolver requestId desde HttpContext.TraceIdentifier ; No SQL, no acceso directo a repositories, delegar a service/use case; exponer Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . Codigos HTTP esperados: 200 OK cuando el tercero se elimina correctamente; 400 BadRequest para validaciones funcionales, claims invalidos o permisos insuficientes; 500 InternalServerError solo para errores inesperados controlados y sanitizados. CONTRATO Request: type TerceroEliminarRequestDto = {
  idScript: number;
}; Response: type TerceroOperacionResponseDto = {
  idScript: number;
  idRegistro: number;
  rowTom: {
    idValue: number | string;
    texValue?: string;
  };
}; La respuesta debe estar envuelta en: AppResponses<TerceroOperacionResponseDto> Los errores deben incluir requestId , Code , UserMessage y metadata con metaStatus . REGLAS FUNCIONALES Validar idRegistro > 0 . Validar idScript > 0 . Validar claim defaulalias . Validar permiso DocuArchiRAClaims.TerceroEliminar . Resolver plantilla y primary key por idScript . Consultar el registro antes de eliminar. Validar que exista exactamente un registro. Si no existe, retornar error funcional controlado. Si hay mas de un registro por primary key, retornar error funcional controlado. Construir rowTom antes de eliminar cuando sea posible. Eliminar usando IDapperCrudEngine.DeleteAsync<T> con QueryOptions . Usar consultas parametrizadas. No eliminar por texto visible. No aceptar nombre/documento como identificador de eliminacion. No consumir ASMX. No manipular UI. CONSTRUCCION DE ROWTOM Antes de eliminar: Consultar el registro por primary key. Construir rowTom.idValue con la primary key. Construir rowTom.texValue si los campos de display estan disponibles. Retornar rowTom para que el frontend limpie el selector. REPOSITORY Y DATOS El repository debe: usar DapperCrudEngine ; usar QueryOptions ; usar filtros parametrizados; prohibir consultas armadas por interpolacion con datos del usuario; validar plantilla resuelta y primary key antes de eliminar; ejecutar eliminacion con IDapperCrudEngine.DeleteAsync<T> o metodo equivalente existente basado en QueryOptions ; mantener el acceso a datos fuera del controller y fuera del DTO; devolver errores controlados mediante el patron de errores definido. INYECCION DE DEPENDENCIAS La DI debe implementarse con extension method modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Program.cs debe limitarse a una llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration) Para este modulo, usar una llamada equivalente a: builder.Services.AddTercerosPlantillaValidacion(builder.Configuration) PATRON DE ERRORES La API critica debe implementar y probar: ErrorCatalog ; ErrorDescriptor ; ErrorResponseFactory ; Sanitizacion de errores tecnicos; requestId en errores y meta ; Code funcional en errores y metadata; UserMessage apto para frontend; meta.Status o metaStatus ; respuesta sin trazas, SQL sensible, tokens ni connection strings. Codigos funcionales minimos: TERCEROS_ELIMINAR_VALIDATION
TERCEROS_ELIMINAR_CLAIM_REQUIRED
TERCEROS_ELIMINAR_FORBIDDEN
TERCEROS_ELIMINAR_NOT_FOUND
TERCEROS_ELIMINAR_DUPLICATED_PK
TERCEROS_ELIMINAR_REPOSITORY_ERROR
TERCEROS_ELIMINAR_UNEXPECTED OBSERVABILIDAD Agregar logs y metadata controlada con: requestId ; usuarioId si esta disponible; fase o stage ; durationMs ; errorCode ; metaStatus . Prohibido registrar: tokens; passwords; connection strings; contenido documental sensible; SQL sensible con parametros de usuario. DOCUMENTACION TECNICA Crear documentacion tecnica obligatoria en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-eliminar-tercero/ Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Los diagramas deben ser Mermaid o representacion renderizable. Documentar funciones impactadas con: Funciones, parametros, retorno y errores. nombre; parametros; retorno; errores; dependencias; observabilidad. PRUEBAS OBLIGATORIAS Cubrir: build segun impacto; pruebas unitarias del service; pruebas focales del controller; pruebas del repository con QueryOptions ; pruebas de contrato AppResponses<TerceroOperacionResponseDto> ; pruebas de DI para controller/service/repository; Swagger/OpenAPI expone request/response; pruebas E2E reales en Tools/e2e-agent para la API completa y el flujo completo del endpoint; eliminar tercero exitoso; idRegistro invalido; idScript invalido; registro inexistente; primary key duplicada; permiso insuficiente; falta claim defaulalias ; error repository controlado; response con rowTom.idValue ; sanitizacion de errores; requestId , Code , UserMessage y metaStatus presentes en errores. CRITERIOS DE ACEPTACION Existe endpoint DELETE /api/PlantillaRadicado/terceros/{idRegistro} . Controller ubicado en ruta fisica canonica. Controller usa [ApiController] , [Authorize] y AppResponses<T> . Controller no contiene SQL ni repositories directos. Swagger/OpenAPI documenta request, response y codigos HTTP. Elimina por primary key validada. Rechaza usuario sin permiso eliminar. Rechaza registros inexistentes. Rechaza inconsistencia de unicidad. Retorna rowTom.idValue para limpiar selector. No consume ASMX. No manipula UI. Repository usa DapperCrudEngine y QueryOptions . Errores usan ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion. Documentacion tecnica y diagramas quedan completos. Pruebas E2E reales en Tools/e2e-agent pasan o queda justificacion formal si el endpoint no aplica. Pruebas obligatorias pasan o quedan justificadas si alguna no aplica. RESTRICCIONES CRITICAS No migrar jQuery, TomSelect, data.d , modales, ids HTML ni estados globales. No construir HTML en backend. No consumir ASMX. No exponer SQL, stack traces, tokens, passwords, connection strings ni contenido documental sensible. No armar consultas por interpolacion con datos de usuario. No acceder a repositories desde controller. No romper contratos existentes fuera del alcance. No cambiar nombres de tablas ni estructura fisica de base de datos. No relajar autorizacion: la seguridad real debe estar en backend. No eliminar por texto visible. No aceptar nombre/documento como identificador de eliminacion. No omitir AppResponses<T> . No omitir requestId , Code , UserMessage ni metadata de error. ENTREGABLE FINAL Entregar: codigo implementado en Controller, Service, Repository, DTOs y errores; DI actualizado; Swagger/OpenAPI actualizado; pruebas unitarias, focales, contrato, repository y DI; documentacion tecnica en la ruta obligatoria; diagramas renderizables; evidencia de build/test ejecutado; evidencia de pruebas E2E reales ejecutadas en Tools/e2e-agent ; resumen de riesgos residuales si aplica.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-335-implementacion-api-eliminar-tercero.

## Legacy Delete Integrity Restrictions

La revision focal del sistema legacy confirma que `Service_delete_tercero_plantilla_validacion_simplificada` no solo valida permiso `RA_VALIDACION_ELIMINAR`; delega en `Class_plantilla_validacion.Delete_tercero_pantilla_validacion`, que bloquea la eliminacion antes del `delete` cuando existen dependencias funcionales.

Restricciones que deben portarse en este SCRUM antes de ejecutar el delete fisico:

- Guias de envio: consultar `ra_guia_interna` por `Destinatario_Ext = idRegistro`. Si existe al menos una fila, retornar error funcional `TERCEROS_ELIMINAR_HAS_GUIAS_ENVIO`.
- Plantillas de radicacion relacionadas al script: resolver nombres desde `ra_script_actividades` por `Id_Script = idScript`; para cada plantilla, verificar `remit_dest_interno_id_remit_dest_int = idRegistro`. Si existe al menos una referencia, retornar `TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES` e incluir nombres de plantillas en metadata cuando esten disponibles.
- Relacion validacion-radicacion: consultar `ra_relacion_pla_validacion_pla_radicacion` por `id_plantilla_validacion` e `id_registro_plantilla_validacion = idRegistro`. Si existe al menos una fila, retornar `TERCEROS_ELIMINAR_HAS_RADICACION_RELATION`.

Estas validaciones deben vivir en Service/Repository, con consultas parametrizadas, sin SQL en Controller, sin consumir ASMX y sin exponer SQL sensible en errores o logs.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR with backend satellites reconstructed and validated.

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO contract compiles and keeps AppResponses compatibility |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | QueryOptions and DapperCrudEngine delete/restriction queries validated |
| 3 | MiApp.Services | implementation | architecture_guard | MiApp.DTOs, MiApp.Repository | Service validations block legacy relations before delete |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services | DELETE endpoint compiles with auth, claims and AppResponses contract |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | OpenSpec, docs-review, build, focal tests and live E2E evidence pass |
