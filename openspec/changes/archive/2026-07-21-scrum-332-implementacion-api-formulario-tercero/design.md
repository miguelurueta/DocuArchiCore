## Context

- Jira issue key: SCRUM-332
- Jira summary: IMPLEMENTACION-API-FORMULARIO-TERCERO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-332

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Terceros/Remitentes BE-01 - API formulario dinamico de tercero ROL ESPERADO Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa una API REST para formulario dinamico de terceros/remitentes respetando la arquitectura Controller -> Service -> Repository, el contrato AppResponses<T> , seguridad por claims, DapperCrudEngine y documentacion enterprise. CONTEXTO ARQUITECTONICO Este prompt hace parte de la migracion del CRUD legacy de terceros/remitentes asociado a REMITENTE_COR . Contexto obligatorio: D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\radicacion\terceros-remitentes\analisis-migracion-crud-terceros-remitentes.md
D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\radicacion\terceros-remitentes\PROMPT-BE-MIGRACION-CRUD-TERCEROS-REMITENTES.md Servicio legacy origen: WebService_plantilla_validacion.asmx/Service_solicita_estructura_formulario_registro_validacion_externo_id No migrar jQuery, TomSelect, data.d , modales, ids HTML ni estados globales. OBJETIVO Crear una API REST para obtener la estructura dinamica del formulario de tercero/remitente por idScript . API objetivo: POST /api/PlantillaRadicado/terceros/formulario Debe soportar: modo crear; modo editar; carga de valores actuales cuando se envie idRegistro ; metadata de campos; permisos de tercero. UBICACION ESPERADA Ruta fisica canonica obligatoria del controller: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs Archivos esperados: MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionDtos.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorCatalog.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorDescriptor.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorResponseFactory.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs CONTRATO DEL CONTROLLER El controller debe: usar [ApiController] ; usar [Authorize] ; retornar ActionResult<AppResponses<TerceroFormularioResponseDto>> ; validar claim defaulalias ; resolver requestId desde HttpContext.TraceIdentifier ; delegar toda la logica al service/use case; prohibir SQL directo; prohibir acceso directo a repositories; No SQL, no acceso directo a repositories, delegar a service/use case. exponer metadata Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . Codigos HTTP esperados: 200 OK cuando la estructura se resuelve correctamente; 400 BadRequest para validaciones funcionales o claims invalidos; 500 InternalServerError solo para errores inesperados controlados y sanitizados. CONTRATO Request: type TerceroFormularioRequestDto = {
  idScript: number;
  idRegistro?: number | null;
  modo: "crear" | "editar";
}; Response: type TerceroFormularioResponseDto = {
  idScript: number;
  idRegistro?: number | null;
  nombrePlantillaValidacion: string;
  campoPrimaryKey: string;
  campos: TerceroCampoFormularioDto[];
  permisos: {
    puedeAdicionar: boolean;
    puedeEditar: boolean;
    puedeEliminar: boolean;
  };
};

type TerceroCampoFormularioDto = {
  nombreCampo: string;
  aliasCampo: string;
  tipoCampo: string;
  orden: number;
  visible: boolean;
  obligatorio: boolean;
  esPrimaryKey: boolean;
  esCampoNombre: boolean;
  esCampoIdentificacion: boolean;
  control: "input" | "select" | "autocomplete" | "date" | "number";
  autocomplete?: boolean;
  valor?: unknown;
}; La respuesta debe estar envuelta en: AppResponses<TerceroFormularioResponseDto> Los errores deben incluir requestId , Code , UserMessage y metadata con metaStatus . REGLAS FUNCIONALES Validar idScript > 0 . Validar claim defaulalias . Resolver configuracion usando IPlantillaValidacionL.ConstruirEstructuraConsultaAutoCompletePlantValidacion . Resolver campos usando ICamposPlantillaValidacionR.SolicitaCamposPlantillaValidacionPqr . Ordenar campos por Orden_Campos . Retornar solo campos visibles o marcar claramente visible=false . Si modo = editar , validar idRegistro > 0 y cargar valores actuales por primary key. Si la busqueda por primary key retorna 0 registros, responder error funcional controlado. Si retorna mas de 1 registro, responder error funcional controlado por inconsistencia de unicidad. No construir HTML en backend. No devolver nombres de contenedores, modales ni ids DOM legacy. Incluir metadata suficiente para que frontend decida si renderiza input, select o autocomplete. PERMISOS Modo crear requiere capacidad de adicion. Modo editar requiere capacidad de edicion. La respuesta debe incluir banderas de permisos para que el frontend pueda ocultar acciones. La seguridad real debe permanecer en backend; el frontend no es fuente de autorizacion. REPOSITORY Y DATOS El repository debe: usar DapperCrudEngine ; usar QueryOptions ; usar filtros parametrizados; prohibir consultas armadas por interpolacion con datos del usuario; usar RawSelect solo cuando la consulta requiera expresiones SQL o alias complejos; mantener el acceso a datos fuera del controller y fuera del DTO; devolver errores controlados mediante el patron de errores definido. INYECCION DE DEPENDENCIAS La DI debe implementarse con extension method modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Program.cs debe limitarse a una llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration) Para este modulo, usar una llamada equivalente a: builder.Services.AddTercerosPlantillaValidacion(builder.Configuration) PATRON DE ERRORES La API critica debe implementar y probar: ErrorCatalog ; ErrorDescriptor ; ErrorResponseFactory ; Sanitizacion de errores tecnicos; requestId en errores y meta ; Code funcional en errores y metadata; UserMessage apto para frontend; meta.Status o metaStatus ; respuesta sin trazas, SQL sensible, tokens ni connection strings. Codigos funcionales minimos: TERCEROS_FORMULARIO_VALIDATION
TERCEROS_FORMULARIO_CLAIM_REQUIRED
TERCEROS_FORMULARIO_FORBIDDEN
TERCEROS_FORMULARIO_NOT_FOUND
TERCEROS_FORMULARIO_DUPLICATED_PK
TERCEROS_FORMULARIO_REPOSITORY_ERROR
TERCEROS_FORMULARIO_UNEXPECTED OBSERVABILIDAD Agregar logs y metadata controlada con: requestId ; usuarioId si esta disponible; fase o stage ; durationMs ; errorCode ; metaStatus . Prohibido registrar: tokens; passwords; connection strings; contenido documental sensible; SQL sensible con parametros de usuario. DOCUMENTACION TECNICA Crear documentacion tecnica obligatoria en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-formulario-dinamico-tercero/ Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Los diagramas deben ser Mermaid o representacion renderizable. Documentar funciones impactadas con: Funciones, parametros, retorno y errores. nombre; parametros; retorno; errores; dependencias; observabilidad. PRUEBAS OBLIGATORIAS Cubrir: build segun impacto; pruebas unitarias del service; pruebas focales del controller; pruebas del repository con QueryOptions ; pruebas de contrato AppResponses<TerceroFormularioResponseDto> ; pruebas de DI para controller/service/repository; Swagger/OpenAPI expone request/response; pruebas E2E reales en Tools/e2e-agent para la API completa y el flujo completo del endpoint; formulario crear exitoso; formulario editar exitoso; idScript invalido; idRegistro inexistente; primary key duplicada; falta claim defaulalias ; permiso insuficiente; error controlado de repositorio; sanitizacion de errores; requestId , Code , UserMessage y metaStatus presentes en errores. CRITERIOS DE ACEPTACION Existe endpoint POST /api/PlantillaRadicado/terceros/formulario . Controller ubicado en ruta fisica canonica. Controller usa [ApiController] , [Authorize] y AppResponses<T> . Controller no contiene SQL ni repositories directos. Swagger/OpenAPI documenta request, response y codigos HTTP. Retorna estructura para crear con idScript valido. Retorna estructura y valores para editar con idRegistro valido. Rechaza idScript invalido. Rechaza editar sin idRegistro . Rechaza registros inexistentes. No retorna HTML ni datos de UI legacy. Incluye metadata de autocomplete por campo cuando aplique. Repository usa DapperCrudEngine y QueryOptions . Errores usan ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y sanitizacion. Documentacion tecnica y diagramas quedan completos. Pruebas E2E reales en Tools/e2e-agent pasan o queda justificacion formal si el endpoint no aplica. Pruebas obligatorias pasan o quedan justificadas si alguna no aplica. RESTRICCIONES CRITICAS No migrar jQuery, TomSelect, data.d , modales, ids HTML ni estados globales. No construir HTML en backend. No exponer SQL, stack traces, tokens, passwords, connection strings ni contenido documental sensible. No armar consultas por interpolacion con datos de usuario. No acceder a repositories desde controller. No romper contratos existentes fuera del alcance. No cambiar nombres de tablas ni estructura fisica de base de datos. No relajar autorizacion: la seguridad real debe estar en backend. No omitir AppResponses<T> . No omitir requestId , Code , UserMessage ni metadata de error. ENTREGABLE FINAL Entregar: codigo implementado en Controller, Service, Repository, DTOs y errores; DI actualizado; Swagger/OpenAPI actualizado; pruebas unitarias, focales, contrato, repository y DI; documentacion tecnica en la ruta obligatoria; diagramas renderizables; evidencia de build/test ejecutado; evidencia de pruebas E2E reales ejecutadas en Tools/e2e-agent ; resumen de riesgos residuales si aplica.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-332-implementacion-api-formulario-tercero.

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
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | Repository compiles with DTO contract |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | Service compiles with repository contract |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services, MiApp.Repository | API compiles and DI registered |
| 5 | DocuArchiCore | final_integration | full_reconstruct | all previous repos | build, tests, E2E and docs review pass |
