## Context

- Jira issue key: SCRUM-363
- Jira summary: INTEGRACION-MENU-INICIO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-363

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT BE-03 - Filtrado declarativo y jerarquico del menu Administrador

## ROL ESPERADO

Actua como arquitecto senior backend especializado en autorizacion, menus jerarquicos y compatibilidad de contratos.

## DEPENDENCIAS

Implementar despues de BE-01 y BE-02, con evidencia de que el SQL requerido fue ejecutado manualmente. El endpoint existente `POST /api/Menu/inicioMenu`, `RaMenuPrincipalDto` y el consumidor React no deben cambiar de shape.

## OBJETIVO

Extender el servicio real de menu para filtrar nodos mediante `adm_menu_permiso` y claims `perm`, sin agregar condiciones codificadas por Contexto Historico, Homonimia ni opciones futuras.

## REGLAS FUNCIONALES

- Cargar el menu con el mecanismo existente y respetar filtros legacy vigentes.
- Nodo sin asociaciones activas en `adm_menu_permiso`: conserva el comportamiento legacy.
- Nodo con una o varias asociaciones activas: es navegable si el usuario posee al menos uno de los permisos activos asociados.
- La semantica OR anterior debe quedar explicitamente probada; una futura semantica AND requerira otro contrato.
- Conservar todos los ancestros necesarios de un descendiente autorizado, aunque el ancestro sea solo contenedor.
- Excluir contenedores sin permiso propio y sin descendientes visibles.
- No rescatar un descendiente rechazado solo porque su padre sea visible.
- Aplicar `VisibleNode`, tipo de modulo, sesion y orden actuales sin regresion.
- Evitar consultas N+1: obtener asociaciones en una consulta acotada y filtrar en memoria o mediante una consulta compuesta probada.
- El permiso del menu controla visibilidad; cada API conserva autorizacion independiente.
- No filtrar por nombres, URLs, prefijos de ruta o listas hardcodeadas de `ValueNode` para opciones administrativas.
- Si `adm_menu_permiso` no existe o es incompatible, fallar cerrado para el menu administrativo, registrar el incidente sanitizado y no crear/reparar el esquema desde la aplicacion.

## CONTRATO

Mantener `POST /api/Menu/inicioMenu`, `AppResponses<object>` y `data = List<RaMenuPrincipalDto>` con campos, casing y codigos HTTP actuales. Sanitizar errores existentes que expongan detalles tecnicos dentro del alcance tocado.

## PRUEBAS OBLIGATORIAS

- Usuario sin `ADM_*`: no recibe el arbol Administrador.
- Usuario con permiso de hijo: recibe hijo y todos sus padres.
- Usuario con solo `ADM_MENU_VER` y sin hijos: comportamiento del nodo raiz definido y probado.
- Dos permisos asociados: semantica OR.
- Asociacion, permiso o nodo inactivo.
- Nodo legacy sin asociacion mantiene comportamiento.
- Arbol de al menos tres niveles, padre vacio, hermano no autorizado y orden estable.
- Ninguna consulta N+1; medir cantidad de consultas con multiples nodos.
- Esquema administrativo ausente no ejecuta DDL/seeds y no muestra opciones administrativas.
- Contract test del DTO y E2E con JWT real para usuario autorizado/no autorizado.

## CRITERIOS DE ACEPTACION

- Agregar una opcion futura requiere datos en `ra_menu_principal` y `adm_menu_permiso`, no editar `MenuL`.
- El Sidebar React actual pinta el arbol sin adaptadores especiales.
- No aparecen padres vacios ni desaparecen hijos autorizados.
- El endpoint mantiene compatibilidad y no expone SQL, tokens ni `ex.Message`.

## DOCUMENTACION TECNICA

Actualizar documentacion transversal con algoritmo jerarquico, reglas OR, complejidad, consultas, contratos, pruebas, despliegue y rollback.

## OBSERVABILIDAD Y ESTANDAR ENTERPRISE

Logs estructurados con `requestId`, `usuarioId`, `durationMs`, `errorCode`, `metaStatus`, cantidad de nodos leidos y visibles; no registrar el JWT ni permisos completos.
Prohibido registrar tokens, passwords, connection strings, contenido documental o SQL sensible. Errores con `Code`, `UserMessage` y `requestId`.

Repository con `DapperCrudEngine` y `QueryOptions`. Controller sin SQL ni acceso directo a repositories. DI mediante extension modular; no registrar servicios uno a uno en `Program.cs`.

## ENTREGABLE FINAL

Implementacion, algoritmo documentado, contract tests, pruebas de jerarquia/performance, evidencia E2E, archivos modificados, riesgos y rollback.

## RESTRICCIONES CRITICAS

Ruta fisica canonica del controller existente: `DocuArchi.Api/Controllers/Account/MenuController.cs`; si se crea uno administrativo, usar `DocuArchi.Api/Controllers/Administracion/Menu/`. Todo controller debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI; controller sin SQL, sin acceso directo a repositories y con delegacion a service/use case. API critica usa `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`, con `Code`, `UserMessage` y `requestId`; sanitizacion de errores tecnicos obligatoria.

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
- Validar con openspec.cmd validate scrum-363-integracion-menu-inicio.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR #486 (`scrum-363-integracion-menu-inicio` -> `main`).

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | contract_support | repo_build | none | DTO internal resolution contract compiles |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | repository batch query and fail-closed resolution tests |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Repository | hierarchical OR filter tests and service build |
| 4 | DocuArchi.Api | final_integration | full_reconstruct | MiApp.Services | controller contract/error sanitization and CI full reconstruct |
