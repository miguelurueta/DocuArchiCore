## Context

- Jira issue key: SCRUM-364
- Jira summary: TEST-BASE-ADMIISTRACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-364

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT QA-01 - Pruebas integrales de la base RBAC del modulo Administrador

## ROL ESPERADO

Actua como arquitecto de calidad y seguridad especializado en .NET, React, JWT, MySQL/MariaDB y pruebas E2E.

## DEPENDENCIAS

Ejecutar despues de BE-01, BE-02, BE-03 y FE-01. Este prompt verifica la integracion terminada; no reemplaza las pruebas unitarias de cada entrega.

## OBJETIVO

Demostrar que persistencia, login, claims, menu, rutas React y autorizacion backend forman una frontera de seguridad coherente, compatible con el sistema legacy y extensible por configuracion.

## FRONTERA DE PROVISIONAMIENTO SQL

- QA no valida una migracion ejecutada por la aplicacion, porque esa capacidad esta prohibida.
- El SQL se ejecuta manualmente por DBA/operador o como paso externo, visible y autorizado del pipeline sobre una base de prueba.
- La aplicacion, startup, repositories, workers y pruebas funcionales nunca ejecutan DDL, seeds ni autorreparacion.
- Registrar como evidencia quien autorizo, ambiente, version/hash del script, fecha y resultado sanitizado de las consultas de verificacion.
- El despliegue de codigo no puede continuar sin gate de esquema aplicado y compatible.

## MATRIZ MINIMA

| Caso | JWT | Menu | Ruta React | API administrativa |
|---|---|---|---|---|
| Sin perfil administrativo | Sin `ADM_*` | Sin Administrador | 403 | 403 |
| Solo consulta Contexto Historico | Claim consulta | Ancestros + opcion | Permitida | GET permitido; operacion 403 |
| Solo consulta Homonimia | Claim consulta | Ancestros + opcion | Permitida | Consulta permitida; operar 403 |
| Perfil Administrador activo | Claims asociados activos | Opciones autorizadas | Permitidas | Segun permiso |
| Perfil revocado + login nuevo | Sin claims revocados | Opcion desaparece | 403 | 403 |
| Relacion o permiso inactivo | Sin concesion | Opcion desaparece | 403 | 403 |

## PRUEBAS OBLIGATORIAS

- Coordinar y verificar la ejecucion manual del SQL en ambiente limpio y su segunda ejecucion manual para idempotencia.
- Verificar FKs, indices, charset, signedness, seeds y ausencia de asignaciones masivas.
- Login real y verificacion de claims sin registrar el token.
- `/api/Menu/inicioMenu` mantiene contrato y jerarquia.
- Invocacion directa de APIs sin permiso retorna 403, aunque se manipule el frontend.
- Tampering: permisos en body/query/header/local storage no conceden acceso.
- Aislamiento entre aliases/tenants.
- Compatibilidad de usuarios con permisos legacy y cero perfiles administrativos.
- Concurrencia basica de login/menu y ausencia de N+1.
- Fallo de BD RBAC usa fail closed administrativo sin tumbar permisos legacy segun politica aprobada.
- Tablas ausentes o version incompatible no provocan DDL automatico, no conceden `ADM_*` y generan observabilidad sanitizada.
- E2E Contexto Historico y Homonimia con permisos de consulta/operacion diferenciados.
- Build y suites completas impactadas en backend y frontend.

## EVIDENCIA

Registrar comandos exactos, ambiente, datos anonimizados, resultado esperado/real, `requestId`, duracion y enlaces a reportes. No adjuntar JWT, secretos, SQL sensible ni datos personales.

## CRITERIOS DE ACEPTACION

- Cero acceso administrativo no autorizado.
- Cero regresiones del login, menu y permisos legacy.
- Contrato de menu sin cambios incompatibles.
- Nueva opcion demostrable mediante script SQL incremental ejecutado manualmente y no mediante una rama en `MenuL`.
- Pruebas de backend, frontend, repository, contract, DI y E2E en PASS.
- Riesgos residuales, expiracion de JWT, despliegue y rollback documentados.

## DOCUMENTACION TECNICA

Actualizar `Docs/Administracion/Seguridad/Core/SCRUM-[ID]-rbac-administrador/05-Pruebas.md` y documentos relacionados con matriz trazable, evidencia y dictamen final.

## OBSERVABILIDAD Y ESTANDAR ENTERPRISE

Logs estructurados con `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.
Prohibido registrar tokens, passwords, connection strings, contenido documental o SQL sensible.
Sanitizacion obligatoria; prohibido devolver `ex.Message` crudo. Errores con `Code`, `UserMessage` y `requestId`.

## ENTREGABLE FINAL

Informe de pruebas, matriz ejecutada, defectos encontrados, evidencia E2E, comandos/resultados, riesgos residuales y dictamen APROBADO/RECHAZADO con causas verificables.

## RESTRICCIONES CRITICAS

Verificar ruta fisica canonica de controllers en `DocuArchi.Api/Controllers/Administracion/<Componente>/`, `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI. Controller sin SQL, sin acceso directo a repositories y con delegacion a service/use case. API critica usa `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`, con `Code`, `UserMessage` y `requestId`. Repository obligatorio con `DapperCrudEngine` + `QueryOptions`.

Ejecutar build, unit tests, pruebas focales, contract, repository, DI y E2E real en `Tools/e2e-agent/`, o aportar justificacion formal verificable.

Documentacion obligatoria: `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md` y `Diagramas/04-Clases.md`. Documentar funciones, parametros, retorno y errores.

## ANEXO OPSXJ OBLIGATORIO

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
- Validar con openspec.cmd validate scrum-364-test-base-admiistracion.

## Verification Design

SCRUM-364 is a QA and evidence change. The production implementation remains
in the prior RBAC deliveries: persistence (BE-01), claims (BE-02) and
declarative menu filtering (BE-03). The coordinator therefore adds focused
tests and technical documentation rather than duplicating production code.

`AdministracionMenuRbacTests` constructs the real `MenuL` with mocked
boundary interfaces. It verifies the security-relevant result of the existing
algorithm in three cases: a protected node without its required permission is
removed, an authorized child preserves its ancestor and an unavailable RBAC
source fails closed for every administrative node.

The live matrix is deliberately not simulated. SQL provision must be executed
manually by a DBA or authorized operator; the test environment must expose a
running API and isolated identities; and FE-01 must exist in the React
repository before route and frontend tampering tests can be executed. Missing
prerequisites remain explicit blockers in the QA verdict.

## Scope Decision

- `DocuArchiCore`: test project, OpenSpec and QA documentation change.
- `DocuArchi.Api`: incorpora dos switches de entorno para el host E2E local
  (`Hosting:EnableHttpsRedirection` y
  `Hosting:DisableDefaultLoggingProviders`), ambos seguros por defecto en
  producción. Permiten que la prueba HTTP local no falle por el certificado de
  desarrollo o por permisos de Windows Event Log.
- `MiApp.Services`, `MiApp.Repository`, `MiApp.DTOs` and `MiApp.Models`:
  inspected for evidence only; no code changes are needed.
- `DocuArchiCore.react`: a required external dependency for the full matrix;
  its implementation is not present in the local source tree.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/503

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchi.Api | implementation | repo_build | none | Compilación 0 errores y Swagger disponible con la configuración segura por defecto. |
| 2 | DocuArchiCore | final_integration | full_reconstruct | DocuArchi.Api | Reconstrucción multi-repo, matriz E2E disponible y revisión RBAC vigente. |
