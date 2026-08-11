## Context

- Jira issue key: SCRUM-370
- Jira summary: PUBLIS-RENAUDABLE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-370

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT-08 - Publish reanudable y reconciliacion remota

## ROL ESPERADO

Actua como arquitecto e implementador senior del orquestador OPSXJ. Continua sobre PROMPT-07 y PROMPT-06. No crees PRs falsos, no cambies la clasificacion de impacto por ausencia de diff historico y no omitas gates de seguridad.

## Problema

`opsxj:orchestrate:publish` es esencialmente una operacion de deteccion de diff. Cuando se reintenta despues de que los PRs fueron fusionados, un satelite puede quedar como `traceability_only` aunque si tuvo implementacion real. SCRUM-368 requirio manejar manualmente el orden DTOs -> Services -> API -> Core, relanzar CI y actualizar trazabilidad.

## Objetivo

Transformar publish en una operacion reanudable y reconciliada:

```text
planned -> pr_created -> waiting_dependencies -> ci_pending
        -> ready_to_merge -> merged
```

Agregar `-Resume` y `-AutoMerge` a `orchestrate:publish`. El comportamiento existente sin esas banderas debe conservar compatibilidad.

## Implementacion requerida

1. Leer `orchestration-state.json` antes de evaluar diffs.
2. Consultar GitHub para reconciliar PR, SHA, checks y merge; GitHub es fuente de verdad para estado remoto, el JSON conserva el ultimo snapshot.
3. Si un PR esta fusionado, conservar `implementation_required`, registrar merge SHA/fecha y avanzar nodos dependientes.
4. Solo marcar `traceability_only` si el nodo nunca tuvo PR, nunca tuvo merge y no tiene diff real desde su base.
5. Para nodos con dependencias pendientes, registrar `waiting_dependencies` y devolver salida estructurada; no abrir PR dependiente prematuramente.
6. Tras detectar que una dependencia fue fusionada, relanzar el CI del siguiente nodo solo cuando el commit de la dependencia sea nuevo respecto al ultimo `validation.dependencySha` registrado.
7. `-AutoMerge` debe requerir todos los checks requeridos PASS y un estado `ready_to_merge`; sin bandera, solo devolver siguiente accion.
8. Actualizar `sync.md` desde el estado persistido despues de cada transicion relevante.
9. Publicar evidencia solo despues de estabilizar `sync.md`; nunca cambiar artefactos versionados despues de capturar un SHA sin regenerar evidencia.

## Reglas de seguridad

- No hacer merge automatico por defecto.
- No usar `-ForceIncompleteTasks` como ruta normal.
- No consultar o registrar secretos.
- No depender de que una rama de feature sobreviva al merge; usar PR merged + merge SHA como fallback valido.
- Toda llamada remota debe tener timeout, clasificacion transitoria y reintento acotado.

## Pruebas obligatorias

1. PR fusionado se conserva como `implementation_required` en un `publish --resume`.
2. Un satelite sin PR ni diff queda `traceability_only`.
3. Services espera DTOs y API espera Services; no hay PR dependiente anticipado.
4. Merge DTOs relanza CI Services una sola vez para el nuevo SHA.
5. CI fallido deja `ci_failed`; `-Resume` permite recuperarlo sin recrear PR.
6. `-AutoMerge` rechaza checks pendientes, omitidos cuando sean requeridos o fallidos.
7. Reejecucion completa no duplica PRs ni pierde SHA/URL/fechas.
8. Las pruebas actuales de composition, dependencies, publish y validation evidence siguen pasando.

## Entrega

Reportar diagrama de estados, cambios de compatibilidad, salida JSON de `publish --resume`, pruebas y una comparacion de tiempo objetivo contra SCRUM-368.

## CONTEXTO Y LIMITES DE CAPA

El alcance es tooling de orquestación, GitHub CI y OpenSpec. No crear endpoints, controllers, DTOs, modelos, tablas ni migraciones de negocio. Si una futura necesidad exige API, debe declararse en un cambio independiente con ruta física canónica, `[ApiController]`, `[Authorize]`, `ActionResult<AppResponses<T>>`, Swagger/OpenAPI y `AppResponses<T>` con `errors[].Code`, `errors[].UserMessage` y `requestId` sanitizado. Está prohibido exponer `ex.Message`, SQL, rutas internas o secretos; el controller nunca ejecuta SQL ni acceso directo a repositories, y delega a service/use case.

No modificar repositories. Si excepcionalmente se requiere, usar exclusivamente `DapperCrudEngine + QueryOptions`, SQL parametrizado y allowlists existentes.

## RESTRICCIONES CRITICAS

- No degradar `implementation_required` a `traceability_only` si GitHub confirma que existió PR fusionado.
- No usar merge automático por defecto ni `-ForceIncompleteTasks` como atajo.
- No eliminar ramas, worktrees ni evidencia de un operador sin una operación explícita de cleanup recuperable.
- No hacer force push, push directo a `main`, reset, clean, restore, stash o checkout destructivo.
- No loguear tokens, passwords, connection strings, contenido documental o SQL sensible.
- Todo error remoto debe incluir clasificación segura, `errorCode`, `metaStatus`, duración y siguiente acción; nunca secreto o excepción cruda.

## DOCUMENTACION TECNICA

Crear o actualizar `Docs/Architecture/orquestador/Core/SCRUM-[ID]-publish-resume-opsxj/`: `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `07-Observabilidad.md`, `09-Riesgos-Y-Compatibilidad.md` y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`. Los documentos API/frontend deben indicar `no_aplica` y describir el contrato CLI/JSON.

Documentar funciones, parámetros, retorno y errores; incluir los estados, el grafo, la condición de auto-merge y cómo reanudar un fallo.

## OBSERVABILIDAD Y PRUEBAS

Los eventos estructurados deben incluir `requestId` o `flowRunId`, `usuarioId` cuando exista, `durationMs`, `errorCode`, `metaStatus`, repo, PR, SHA, dependencia y CI. Ejecutar build, pruebas unitarias y focales; contract/DI/repository/E2E según aplique y justificar explícitamente los no aplicables.

## CRITERIOS DE ACEPTACION

- `publish --resume` produce el mismo estado tras una interrupción o avanza de forma segura.
- GitHub y `orchestration-state.json` no discrepan silenciosamente; toda discrepancia bloquea con siguiente acción.
- `-AutoMerge` solo opera con checks requeridos PASS.
- No se exponen secretos ni errores técnicos en salida o logs.
- Todas las suites existentes y nuevas pasan.

## ENTREGABLE FINAL

Entregar archivos modificados, diagrama de estados, JSON de ejemplo, resultado de build/unit/focal, documentación, observabilidad, riesgos y comparación de tiempos contra SCRUM-368.

## PLANTILLA ENTERPRISE TRANSVERSAL

La ruta obligatoria de documentación es `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/` o `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`. Para un FIX se debe ubicar documentación existente, actualizar documentación existente y solicitar ruta al usuario si no se encuentra.

Rutas esperadas: `Tools/jira-open/opsxj.ps1`, `Tools/jira-open/ci-pr-validation.ps1`, `Tools/jira-open/test-opsxj-*.ps1` y `.github/workflows/reusable-multirepo-backend-build.yml`. No crear componentes fuera de ellas. Si otro cambio habilita una API, su ruta debe ser `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, con `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.

La Sanitizacion debe cubrir SQL, rutas, secretos, stack trace y excepciones técnicas. No ex.Message crudo hacia frontend. No SQL, no acceso directo a repositories, delegar a service/use case. La DI debe vivir en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; `Program.cs` solo conserva `builder.Services.Add<Modulo>(builder.Configuration)`.

Toda prueba E2E debe ejecutarse en `Tools/e2e-agent/` o contar con justificación formal. Si aplica repository, usar `DapperCrudEngine + QueryOptions`.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-370-publis-renaudable.

## PR Composition Strategy

Strategy: pending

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

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |