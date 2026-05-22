## 1. Discovery and Baseline

- [x] 1.1 Revisar Jira SCRUM-210 y fijar alcance/no-alcance del sprint.
- [x] 1.2 Confirmar dominios oficiales: `Radicacion`, `Workflow`, `GestorDocumental`, `GestionCorrespondencia`.
- [x] 1.3 Levantar baseline de rutas/controladores desde codigo real (sin suposiciones).
- [x] 1.4 Verificar restricciones: no cambios de rutas, contratos, DTOs, AppResponses, frontend.

## 2. Spec and Design Refinement

- [x] 2.1 Refinar `specs/jira-scrum-210/spec.md` con requisitos testables de compatibilidad legacy.
- [x] 2.2 Refinar `design.md` con decisiones, riesgos, mitigaciones y plan de validacion.
- [x] 2.3 Validar consistencia con `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 2.4 Ejecutar validacion OpenSpec del change y corregir hallazgos.

## 3. Documentation Deliverables

- [x] 3.1 Crear `Docs/Architecture/ApiOrganizacion/API_GUIDELINES.md` con convenciones, seguridad y AppResponses.
- [x] 3.2 Crear `Docs/Architecture/ApiOrganizacion/API_INVENTORY_LEGACY.md` con tabla completa de endpoints actuales.
- [x] 3.3 Crear `Docs/Architecture/ApiOrganizacion/API_ROUTE_CANONICAL_MATRIX.md` (roadmap only, sin migracion).
- [x] 3.4 Crear `Docs/Architecture/ApiOrganizacion/API_PR_CHECKLIST.md` como gate de revision API.
- [x] 3.5 Crear `Docs/Architecture/ApiOrganizacion/API_SPRINT_REPORT.md` con evidencia y riesgos residuales.

## 4. Swagger Organization (Non-Functional)

- [x] 4.1 Aplicar/ajustar tags de dominio para agrupacion visual en Swagger.
- [x] 4.2 Ajustar summaries/descriptions cuando falten, sin tocar contratos ni logica.
- [x] 4.3 Verificar que no se alteren templates de rutas ni comportamiento runtime.

## 5. Non-Regression Validation

- [x] 5.1 Ejecutar `dotnet build` y registrar resultado en `API_SPRINT_REPORT.md`.
- [x] 5.2 Ejecutar `dotnet test` aplicable y registrar evidencia (o limitacion explicita).
- [x] 5.3 Revisar diff final para confirmar:
- [x] 5.4 Sin cambios en rutas legacy.
- [x] 5.5 Sin cambios en payloads/contracts/AppResponses.
- [x] 5.6 Sin cambios de frontend.

## 6. Closure

- [x] 6.1 Confirmar frase obligatoria en reporte: `Sin cambios de frontend ni de rutas legacy.`
- [x] 6.2 Actualizar `sync.md` con estado de avance.
- [x] 6.3 Dejar change listo para `openspec validate` y revision PR.
