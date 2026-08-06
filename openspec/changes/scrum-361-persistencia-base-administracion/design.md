## Context

- Jira issue key: SCRUM-361
- Jira summary: PERSISTENCIA-BASE-ADMINISTRACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-361

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT BE-01 - Persistencia RBAC base del modulo Administrador

## ROL ESPERADO

Actua como arquitecto senior .NET, MySQL/MariaDB y desarrollador backend de DocuArchiCore.

## CONTEXTO Y DEPENDENCIAS

La decision arquitectonica esta en `Docs/Architecture/Administracion/01-exploracion-configuracion-base-modulo-administrador.md` y el DDL candidato en `Docs/Architecture/Administracion/Sql/01-admin-rbac-menu-base.sql`.
Este prompt es la base de BE-02 a QA-01. El desarrollo entrega codigo y el script SQL; la base de datos se crea o modifica exclusivamente mediante ejecucion manual del script por un DBA/operador autorizado. No presupongas que tipos, charset, IDs o aislamiento por `defaultalias` son iguales en todos los ambientes: el SQL debe revisarse contra el esquema real antes de autorizar su ejecucion.

## OBJETIVO

Implementar modelos, repositorios y servicios que consuman un esquema RBAC administrado externamente, sin crear el esquema desde la aplicacion, agregar flags administrativos a tablas legacy ni romper `ra_menu_principal`.

## FRONTERA SQL OBLIGATORIA

- Desarrollo prepara y versiona `01-admin-rbac-menu-base.sql`; no lo ejecuta desde codigo.
- DBA/operador revisa y ejecuta el SQL manualmente en cada ambiente mediante el procedimiento autorizado.
- Prohibido ejecutar DDL o seeds desde API, startup, hosted service, repository, test de aplicacion, instalador o job.
- Prohibido usar migraciones automaticas, `EnsureCreated`, inicializadores de esquema o rutinas C# de autorreparacion.
- El despliegue backend depende de evidencia de que el SQL fue aplicado y verificado previamente.
- Si el esquema no existe o es incompatible, los permisos administrativos deben fallar cerrados, emitir observabilidad sanitizada y nunca intentar crear/reparar tablas.
- Una prueba automatizada puede consumir una base de prueba previamente provisionada; su provisionamiento SQL debe ser un paso externo y explicito del pipeline, no una responsabilidad de la aplicacion.

## ALCANCE OBLIGATORIO

- Validar contra el esquema real tipos y signedness de `remit_dest_interno.id_Remit_Dest_Int` y `ra_menu_principal.IdMenuPrincipal`.
- Resolver y documentar multitenencia: si cada `defaultalias` apunta a una BD aislada, conservar aislamiento por conexion; si una BD comparte organizaciones, incorporar clave de tenant en todas las claves e indices afectados antes de desplegar.
- Implementar modelos, DTOs internos y repositorios para `adm_perfil`, `adm_permiso`, `adm_usuario_perfil`, `adm_perfil_permiso` y `adm_menu_permiso`.
- Consultar permisos efectivos usando exclusivamente perfil, permiso y asignaciones activas; retornar codigos distintos y activos.
- Consultar requisitos activos de permiso por nodo de menu.
- Mantener desactivacion logica y datos de auditoria; no borrar fisicamente asignaciones historicas.
- Validar longitud y patron estable `ADM_<DOMINIO>_<CAPACIDAD>` para seeds futuros.
- Proponer y versionar ajustes al SQL base cuando la inspeccion real lo exija; someterlos a revision antes de su ejecucion manual.
- No implementar aun CRUD administrativo de perfiles ni asignacion masiva de usuarios.

## REGLAS DE DATOS

- Seeds idempotentes y transaccionales cuando el motor lo permita.
- No usar IDs de menu fijos sin validar un rango reservado; preferir resolver asociaciones por `ValueNode` estable.
- No insertar automaticamente usuarios en `adm_usuario_perfil`.
- Una relacion inactiva no concede permiso.
- Perfil o permiso inactivo invalida la concesion aunque las relaciones esten activas.
- Definir comportamiento ante registros huerfanos y probar integridad referencial.
- Repository con `DapperCrudEngine` y `QueryOptions`, valores parametrizados y nombres fisicos controlados por servidor.

## PRUEBAS OBLIGATORIAS

- Evidencia aportada por DBA/operador de ejecucion manual del DDL en base de prueba vacia y base con `ra_menu_principal`/usuarios existentes.
- Evidencia de segunda ejecucion manual idempotente sin duplicados.
- Tipos/FK/indices/charset verificados contra el esquema real.
- Usuario sin perfil, perfil inactivo, permiso inactivo y relacion inactiva.
- Multiples perfiles con permisos repetidos retornan codigos distintos.
- Aislamiento entre aliases/tenants demostrado.
- Repository y DI con base real de prueba; no usar solo mocks.
- Rollback operativo documentado sin perdida silenciosa de auditoria.

## CRITERIOS DE ACEPTACION

- El esquema soporta nuevas opciones mediante scripts SQL incrementales de ejecucion manual.
- No se agregan columnas administrativas a perfiles legacy.
- No se modifica el contrato de `ra_menu_principal`.
- Los permisos efectivos se resuelven por usuario autenticado y contexto de datos correcto.
- SQL, modelos, repositorios, DI y pruebas quedan documentados.

## DOCUMENTACION TECNICA

Crear o actualizar `Docs/Administracion/Seguridad/Core/SCRUM-[ID]-rbac-administrador/` con resumen, cambios tecnicos, funciones, contratos internos, pruebas, observabilidad, despliegue, rollback y diagramas de clases/secuencia.

## OBSERVABILIDAD Y ESTANDAR ENTERPRISE

Logs estructurados con `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.
Prohibido registrar tokens, passwords, connection strings, contenido documental o SQL sensible.
Sanitizacion de errores tecnicos obligatoria. Prohibido devolver `ex.Message` crudo hacia frontend. Errores con `Code`, `UserMessage` y `requestId`.

Ruta fisica canonica por capa bajo `MiApp.Models`, `MiApp.DTOs`, `MiApp.Repository` y `MiApp.Services` en `Administracion/Seguridad/Rbac/`.
Registrar DI mediante `DocuArchi.Api/Infrastructure/DependencyInjection/AdministracionServiceCollectionExtensions.cs`; `Program.cs` solo invoca una extension de alto nivel.

## ENTREGABLE FINAL

Codigo por capa, SQL final idempotente no autoejecutable, decision de multitenencia, instructivo para DBA/operador, comandos y resultados de pruebas, evidencia de esquema real, despliegue, rollback y riesgos residuales.

## RESTRICCIONES CRITICAS

Si se crea o modifica una API/controller, su ruta fisica canonica es `DocuArchi.Api/Controllers/Administracion/Seguridad/Rbac/`; debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI. Controller sin SQL, sin acceso directo a repositories y con delegacion a service/use case. API critica usa `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`, con `Code`, `UserMessage` y `requestId`.

Repository obligatorio con `DapperCrudEngine` + `QueryOptions`. Ejecutar build, unit tests, pruebas focales, contract, repository, DI y E2E real en `Tools/e2e-agent/`, o aportar justificacion formal verificable.

Documentacion obligatoria: `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md` y `Diagramas/04-Clases.md`. Documentar funciones, parametros, retorno y errores.

## ANEXO OPSXJ OBLIGATORIO

Rutas canonicas esperadas: `DocuArchi.Api/Controllers/Administracion/Seguridad/Rbac/`, `MiApp.DTOs/DTOs/Administracion/Seguridad/Rbac/`, `MiApp.Models/Models/Administracion/Seguridad/Rbac/`, `MiApp.Services/Service/Administracion/Seguridad/Rbac/` y `MiApp.Repository/Repositorio/Administracion/Seguridad/Rbac/`.
Ruta fisica canonica del controller: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.

Ruta obligatoria: `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`.
No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage.
No SQL, no acceso directo a repositorios desde controller; delegar a service/use case.
Extension DI: `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
Program.cs solo contiene `builder.Services.Add<Modulo>(builder.Configuration)`.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-361-persistencia-base-administracion.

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