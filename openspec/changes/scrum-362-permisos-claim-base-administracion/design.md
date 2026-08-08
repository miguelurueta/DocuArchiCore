## Context

- Jira issue key: SCRUM-362
- Jira summary: PERMISOS-CLAIM-BASE-ADMINISTRACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-362

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT BE-02 - Resolucion de permisos y claims del modulo Administrador

## ROL ESPERADO

Actua como arquitecto senior de seguridad .NET, autenticacion JWT y compatibilidad legacy.

## DEPENDENCIA

Implementar despues de BE-01 y de recibir evidencia de que el SQL base fue ejecutado manualmente en el ambiente objetivo. Reutilizar el repositorio RBAC aprobado; no consultar tablas administrativas directamente desde controller, login o builder.

## OBJETIVO

Incorporar permisos efectivos `ADM_*` al flujo real de autenticacion como claims canonicos `perm`, conservando todos los permisos legacy actuales y sin aceptar autorizacion suministrada por el cliente.

## IMPLEMENTACION OBLIGATORIA

- Localizar el flujo completo login -> `PermissionClaimsOrchestrator` -> builders -> JWT.
- Crear un proveedor/builder administrativo con una interfaz explicita y una sola responsabilidad.
- Resolver por `id_Remit_Dest_Int` y el alias/tenant validado por servidor.
- Agregar sus claims al orquestador sin quitar ni renombrar claims legacy.
- Emitir un claim `perm` por codigo activo, sin duplicados y con comparacion ordinal definida.
- No emitir nombres de perfil como sustituto de permisos.
- `CurrentUserService.HasPermission()` debe reconocer los permisos nuevos sin una rama especial `ADM_*`.
- No aceptar permisos desde body, query, headers personalizados, local storage ni datos React.
- Documentar que altas, revocaciones o cambios requieren nuevo login en la primera fase.
- Una falla del repositorio RBAC debe tener politica explicita de fail closed para permisos administrativos, error sanitizado y observabilidad; no conceder acceso por indisponibilidad.
- La ausencia o incompatibilidad de tablas se trata como dependencia de infraestructura no provisionada: no ejecutar DDL, migraciones, seeds ni reparaciones automaticas desde el login o la aplicacion.

## COMPATIBILIDAD

- Los usuarios sin perfil administrativo deben autenticarse normalmente y conservar claims legacy.
- Los permisos operativos legacy de Contexto Historico no deben convertirse implicitamente en `ADM_CTX_HIST_*`.
- No exigir simultaneamente permiso legacy y administrativo a una API administrativa salvo transicion expresamente documentada.
- No introducir una segunda clase de claim para Administracion.

## PRUEBAS OBLIGATORIAS

- Usuario sin perfil: login exitoso, cero claims `ADM_*`.
- Usuario con uno y multiples perfiles: union distinta de permisos activos.
- Perfil/permiso/relacion/asignacion inactivos no conceden acceso.
- Claims legacy permanecen sin regresion.
- Alias/tenant incorrecto no cruza permisos.
- Repositorio indisponible no concede claims administrativos ni expone detalles.
- Esquema ausente/incompatible no dispara creacion automatica y no emite claims `ADM_*`.
- Token nuevo refleja asignacion/revocacion; token anterior conserva comportamiento documentado hasta expirar.
- Pruebas unitarias, integracion de login, DI y E2E con token real decodificado de manera segura.

## CRITERIOS DE ACEPTACION

- El JWT real contiene `perm=ADM_MENU_VER` y permisos asociados solo para usuarios autorizados.
- `HasPermission` funciona sin conocimiento de tablas RBAC.
- No se rompen login ni permisos legacy.
- Revocacion, renovacion y limitacion temporal del JWT quedan documentadas.

## DOCUMENTACION TECNICA

Actualizar la documentacion de BE-01 con flujo de autenticacion, funciones, decisiones de fail closed, pruebas, riesgos de token obsoleto y diagrama de secuencia.

## OBSERVABILIDAD Y ESTANDAR ENTERPRISE

Logs estructurados con `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`; registrar conteos, nunca codigos completos de permisos por usuario si la politica los considera sensibles.
Prohibido registrar tokens, passwords, connection strings, contenido documental o SQL sensible.
Sanitizacion obligatoria y prohibido devolver `ex.Message` crudo.

Registrar DI mediante extension method modular y limitar `Program.cs` a una llamada de alto nivel; prohibido agregar `AddScoped`, `AddTransient`, `AddSingleton` o `AddHostedService` directos alli.

## ENTREGABLE FINAL

Proveedor de claims, integracion al orquestador, pruebas de login reales, archivos modificados, evidencia, compatibilidad, riesgos y rollback.

## RESTRICCIONES CRITICAS

Ruta fisica canonica de cualquier controller impactado: `DocuArchi.Api/Controllers/Administracion/Seguridad/Rbac/`. Todo controller debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI; controller sin SQL, sin acceso directo a repositories y con delegacion a service/use case. API critica usa `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`, con `Code`, `UserMessage` y `requestId`.

Repository obligatorio con `DapperCrudEngine` + `QueryOptions`. Ejecutar build, unit tests, pruebas focales, contract, repository, DI y E2E real en `Tools/e2e-agent/`, o aportar justificacion formal verificable.

Documentacion obligatoria: `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md` y `Diagramas/04-Clases.md`. Documentar funciones, parametros, retorno y errores.

## ANEXO OPSXJ OBLIGATORIO

Ruta fisica canonica del controller: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.

Ruta obligatoria: `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`.
No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage.
No SQL, no acceso directo a repositorios desde controller; delegar a service/use case.
Extension DI: `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
Program.cs debe limitarse a `builder.Services.Add<Modulo>(builder.Configuration)`. Prohibido registrar servicios uno a uno en `Program.cs`.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-362-permisos-claim-base-administracion.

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
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO build passes |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs merged | Repository build and fail-closed tests pass |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository merged | JWT-claim tests and DI validation pass |
| 4 | DocuArchiCore | final_integration | full_reconstruct | component PRs merged | E2E real, architecture review and documentation approved |

## Decision log

- BE-01/SCRUM-361 already provides the RBAC data boundary in DTOs, repository,
  service and modular DI. This change extends it; it does not create a second
  RBAC repository, controller or claim type.
- The authenticated `RemitDestInterno.Id_Remit_Dest_Int` and module alias are
  resolved server-side in the Gestor Documental login path. They are the only
  inputs used to resolve administrative permissions.
- The provider runs only in the Gestor Documental login path, which is the
  canonical path that has the internal-user identity required by
  `adm_usuario_perfil`. The workflow-only path retains its legacy claims and
  cannot infer or manufacture an administrative identity.
- RBAC source unavailability is distinguishable from a successful empty result.
  The provider emits no `ADM_*` claim and logs sanitized structured metadata;
  it does not block issuance of valid legacy claims and it never runs DDL.
- Database schema validation is evidenced for development by SCRUM-361. The
  target deployment remains gated on the DBA/operator evidence required by the
  Jira issue; application code will not provision or repair the schema.

- Composition correction: the initial orchestration classified DTOs, Repository
  and Services as traceability only. The implementation confirms that the
  three repositories have code changes and must use implementation PRs; Api
  and Models do not have a SCRUM-362 code diff.
