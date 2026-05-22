## Context

- Jira issue key: SCRUM-210
- Jira summary: IMPLEMENTACION-ORGANIZACION-APIS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-210

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

La organizacion actual de APIs presenta heterogeneidad de rutas, convenciones y agrupacion en Swagger, lo que aumenta friccion de mantenimiento y onboarding. El sprint requiere ordenar la capa de documentacion y gobierno de APIs sin modificar comportamiento runtime.

## Goals

- Definir lineamientos oficiales de diseño y gobierno de API.
- Inventariar endpoints legacy con trazabilidad tecnica.
- Establecer matriz de ruta actual vs ruta canonica futura.
- Mejorar agrupacion visual en Swagger mediante tags y metadatos descriptivos.
- Dejar checklist de PR API bloqueante para evitar regresiones de convenciones.

## Non-Goals

- No cambiar rutas actuales de endpoints.
- No cambiar contratos JSON (request/response).
- No modificar DTOs, AppResponses, claims o logica de negocio.
- No realizar cambios de frontend.
- No introducir versionado de APIs en este sprint.

## Scope

Incluye:
- Documentacion tecnica y de gobierno API en `Docs/Architecture/ApiOrganizacion`.
- Inventario de endpoints con estado documental.
- Matriz de rutas canonicias futuras (solo definicion, no implementacion).
- Agrupacion y etiquetado Swagger sin impacto funcional.
- Validacion de no regresion con build/tests.

Excluye:
- Refactor de controllers/services/repositories.
- Cambios de payload, status codes o semantica de errores.
- Cambios de autenticacion/autorizacion.

## Design Decisions

1. Compatibilidad legacy first
- Cualquier ambiguedad se resuelve conservando comportamiento actual.
- Se prioriza trazabilidad y estandar documental sobre refactor tecnico.

2. Canonicalization strategy
- Las rutas canonicas se definen en una matriz de roadmap.
- Las rutas legacy permanecen activas e intactas.

3. Swagger-only metadata changes
- Se permiten tags, summary y description para agrupacion por dominio.
- No se permite alteracion de atributos que cambien matching de rutas o contrato.

4. Governance by checklist
- El checklist de PR se vuelve gate documental para evitar dispersion futura.

## Deliverables

- `Docs/Architecture/ApiOrganizacion/API_GUIDELINES.md`
- `Docs/Architecture/ApiOrganizacion/API_INVENTORY_LEGACY.md`
- `Docs/Architecture/ApiOrganizacion/API_ROUTE_CANONICAL_MATRIX.md`
- `Docs/Architecture/ApiOrganizacion/API_PR_CHECKLIST.md`
- `Docs/Architecture/ApiOrganizacion/API_SPRINT_REPORT.md`

## Validation Plan

- `dotnet build` de la solucion/proyecto API.
- `dotnet test` (o evidencia explicita de tests no ejecutables en entorno).
- Verificacion de que no hubo cambios en:
  - atributos `[Route]` y templates de endpoints legacy
  - contratos de DTO/AppResponses
  - codigo frontend

## Risks and Mitigations

- Riesgo: inventario incompleto por endpoints con rutas no convencionales.
  - Mitigacion: descubrimiento por grep de atributos `Route`, `HttpGet`, `HttpPost`, `HttpPut`, `HttpDelete`.

- Riesgo: confundir ruta canonica futura con migration inmediata.
  - Mitigacion: marcar explicitamente "roadmap only" en matriz canonica.

- Riesgo: cambios Swagger que accidentalmente afecten contrato.
  - Mitigacion: limitar cambios a metadatos descriptivos y validar diff.

## Acceptance Criteria

- Swagger agrupado por dominio mediante tags definidos.
- Inventario legacy completo y rastreable por controlador/ruta.
- Matriz canonica creada sin implementar cambios de rutas actuales.
- Checklist PR API creado y usable.
- Build estable y evidencia de validacion publicada.
- Frase en reporte final: `Sin cambios de frontend ni de rutas legacy.`
