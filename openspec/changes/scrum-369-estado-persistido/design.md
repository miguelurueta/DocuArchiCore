## Context

- Jira issue key: SCRUM-369
- Jira summary: ESTADO-PERSISTIDO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-369

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT-07 - Estado persistido y plan de dependencias desde orchestrate:new

## ROL ESPERADO

Actua como arquitecto e implementador senior de PowerShell, OpenSpec, GitHub Actions y Jira para el tooling `Tools/jira-open`. Implementa cambios pequenos, compatibles, verificables e idempotentes. No modifiques codigo productivo de los modulos de negocio.

## Problema

`opsxj:orchestrate:new` crea el cambio, el PR coordinador y `sync.md`, pero el plan operativo queda repartido entre Markdown, GitHub y memoria del operador. No existe una fuente de verdad versionada con dependencias, PRs, SHA, CI y estados. Esto aumenta el tiempo de cambios multi-repo y obliga a reconstruir el contexto al reanudar.

## Objetivo

Crear y mantener `openspec/changes/<change>/orchestration-state.json` como fuente de verdad de la orquestacion. `sync.md` sigue siendo una vista humana compatible, derivada de ese estado.

## Alcance

1. Extender `Invoke-OrchestrateNew` en `Tools/jira-open/opsxj.ps1`.
2. Crear funciones pequeñas para leer, validar, actualizar atomicamente y proyectar el estado a `sync.md`.
3. Generar el grafo a partir del PR Plan de `design.md`; no inferir dependencias desde orden de carpetas ni nombres de repos.
4. Soportar plantillas declarativas de topologia, como `dto-service-api-core`, solo cuando el plan no defina dependencias explicitas.
5. Conservar formato, columnas y consumidores actuales de `sync.md`.

## Contrato del estado

El JSON debe incluir al menos:

```json
{
  "schemaVersion": "1.0",
  "issueKey": "SCRUM-000",
  "changeName": "change-name",
  "phase": "planning",
  "updatedAtUtc": "",
  "repos": [
    {
      "name": "MiApp.Services",
      "impact": "yes",
      "impactType": "implementation_required",
      "dependsOn": ["MiApp.DTOs"],
      "branch": "change-name",
      "pr": { "url": "n/a", "number": null, "state": "planned" },
      "validation": { "mode": "repo_build", "runId": "", "conclusion": "pending" },
      "merge": { "sha": "", "mergedAtUtc": "" }
    }
  ],
  "archive": { "state": "not_started", "prUrl": "", "commitSha": "" }
}
```

Estados permitidos por repo: `planned`, `pr_created`, `waiting_dependencies`, `ci_pending`, `ci_failed`, `ready_to_merge`, `merged`, `blocked`, `not_required`.

## Reglas

- El estado se versiona con el cambio OpenSpec y debe ser JSON valido.
- Ninguna ejecucion debe borrar SHA, URL de PR o resultado CI previamente confirmado sin una reconciliacion remota explicita.
- `orchestrate:new` debe ser idempotente: una segunda ejecucion reutiliza el estado/PR existentes.
- El PR coordinador puede ser borrador mientras el plan este incompleto; no presentar como listo un cambio sin estrategia valida.
- Si un PR Plan y una plantilla discrepan, bloquear con mensaje accionable; no adivinar dependencias.
- No incluir tokens, secretos, payloads Jira ni contenido documental en el estado o logs.

## Pruebas obligatorias

Agregar pruebas focales que demuestren:

1. `orchestrate:new` crea estado y proyecta `sync.md`.
2. DTOs -> Services -> API -> Core genera dependencias correctas.
3. Reejecutar `orchestrate:new` no duplica PR, rama ni nodos.
4. Conflicto entre PR Plan y plantilla bloquea con siguiente accion.
5. Estados `no_code_change` y `traceability_only` permanecen compatibles.
6. JSON corrupto o schema no soportado bloquea sin modificar `sync.md`.
7. Suite existente de `orchestrate:new` sigue pasando.

## Entrega

Reportar archivos modificados, esquema final, ejemplo del grafo DTOs -> Services -> API -> Core, compatibilidad con `sync.md`, pruebas y riesgos residuales.

## CONTEXTO Y LIMITES DE CAPA

Este cambio es exclusivamente de tooling en `Tools/jira-open`, OpenSpec, CI y documentación. No crea una API de negocio, controller, DTO, modelo, tabla ni migración. No modifica `MiApp.Repository`.

Si durante el discovery se demuestra indispensable modificar una API de negocio, detener el cambio y crear el prompt/alcance específico. Ese cambio separado deberá usar ruta física canónica de controller, `[ApiController]`, `[Authorize]`, `ActionResult<AppResponses<T>>`, Swagger/OpenAPI y el contrato de error `errors[].Code`, `errors[].UserMessage` y `requestId` sanitizado. Está prohibido devolver `ex.Message` crudo, SQL, secretos o stack traces. El controller no puede ejecutar SQL ni acceder directamente a repositories; debe delegar al service/use case.

Si excepcionalmente cambia un repository, solo puede usar `DapperCrudEngine + QueryOptions`, SQL parametrizado y allowlists existentes; no Entity Framework ni SQL concatenado.

## RESTRICCIONES CRITICAS

- No hacer `git push origin main`, `git push --force`, `git reset --hard`, `git clean`, `git checkout --`, `git restore` ni `git stash` sobre el checkout del usuario.
- No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.
- No crear PRs duplicados ni inferir dependencias desde nombres de carpetas.
- `sync.md` conserva compatibilidad; el nuevo JSON no elimina columnas, URLs ni estados existentes.
- La evidencia de estado debe ser atómica, JSON válido, versionada y libre de secretos.

## DOCUMENTACION TECNICA

Crear o actualizar documentación bajo `Docs/Architecture/orquestador/Core/SCRUM-[ID]-orquestacion-opsxj/` con `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `07-Observabilidad.md`, `09-Riesgos-Y-Compatibilidad.md` y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`. Aunque no hay API/frontend de negocio, los documentos 05 y 06 deben declarar explícitamente `no_aplica` y explicar el contrato CLI/JSON.

`04-Funciones.md` debe documentar funciones, parámetros, retorno y errores. Los diagramas deben ser Mermaid o renderizables.

## PRUEBAS Y OBSERVABILIDAD

Ejecutar build, pruebas unitarias y pruebas focales de tooling; contract/DI/repository/E2E solo si aplica y con justificación explícita si no aplica. Los logs estructurados deben incluir `requestId` o `flowRunId`, `usuarioId` cuando exista, `durationMs`, `errorCode` y `metaStatus`, sin secretos.

## CRITERIOS DE ACEPTACION

- El estado persistido y `sync.md` representan el mismo grafo sin perder compatibilidad.
- Reintentar `orchestrate:new` no duplica PRs, ramas ni nodos.
- Un error de JSON, dependencia o validación devuelve mensaje seguro, código funcional y siguiente acción.
- La suite existente y las pruebas nuevas pasan.

## ENTREGABLE FINAL

Entregar esquema del estado, archivos modificados, comandos/resultados de build y pruebas, documentación, riesgos, compatibilidad y siguiente paso para PROMPT-08.

## PLANTILLA ENTERPRISE TRANSVERSAL

La ruta obligatoria de documentación es `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/` o `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`. Para un FIX se debe ubicar documentación existente, actualizar documentación existente y solicitar ruta al usuario si no se encuentra.

Rutas esperadas de tooling: `Tools/jira-open/opsxj.ps1`, `Tools/jira-open/ci-pr-validation.ps1`, `Tools/jira-open/test-opsxj-*.ps1` y `.github/workflows/reusable-multirepo-backend-build.yml`. No crear componentes fuera de esas rutas. Si se autoriza una API en otro cambio, usar `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI y `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Sanitizacion`.

La Sanitizacion debe cubrir SQL, rutas, secretos, stack trace y excepciones técnicas. No ex.Message crudo hacia frontend. No SQL, no acceso directo a repositories, delegar a service/use case. La DI debe estar en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; `Program.cs` solo usa `builder.Services.Add<Modulo>(builder.Configuration)`.

Toda prueba E2E debe ejecutarse en `Tools/e2e-agent/` o contar con justificación formal. Si aplica repository, usar `DapperCrudEngine + QueryOptions`.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-369-estado-persistido.
- Persistir el estado después de resolver el PR coordinador y antes de proyectar `sync.md`.
- Validar estado existente antes del guard de workspace para devolver errores de JSON accionables.
- Conservar `sync.md` como proyección, sin eliminar sus columnas ni sus consumidores.

## PR Composition Strategy

Strategy: single_repo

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

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | tooling suite PASS |
