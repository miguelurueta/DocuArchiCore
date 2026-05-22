## 1. Discovery and Baseline

- [ ] 1.1 Revisar Jira SCRUM-210 y fijar alcance/no-alcance del sprint.
- [ ] 1.2 Confirmar dominios oficiales: `Radicacion`, `Workflow`, `GestorDocumental`, `GestionCorrespondencia`.
- [ ] 1.3 Levantar baseline de rutas/controladores desde codigo real (sin suposiciones).
- [ ] 1.4 Verificar restricciones: no cambios de rutas, contratos, DTOs, AppResponses, frontend.

## 2. Spec and Design Refinement

- [ ] 2.1 Refinar `specs/jira-scrum-210/spec.md` con requisitos testables de compatibilidad legacy.
- [ ] 2.2 Refinar `design.md` con decisiones, riesgos, mitigaciones y plan de validacion.
- [ ] 2.3 Validar consistencia con `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [ ] 2.4 Ejecutar validacion OpenSpec del change y corregir hallazgos.

## 3. Documentation Deliverables

- [ ] 3.1 Crear `Docs/Architecture/API_GUIDELINES.md` con convenciones, seguridad y AppResponses.
- [ ] 3.2 Crear `Docs/Architecture/API_INVENTORY_LEGACY.md` con tabla completa de endpoints actuales.
- [ ] 3.3 Crear `Docs/Architecture/API_ROUTE_CANONICAL_MATRIX.md` (roadmap only, sin migracion).
- [ ] 3.4 Crear `Docs/Architecture/API_PR_CHECKLIST.md` como gate de revision API.
- [ ] 3.5 Crear `Docs/Architecture/API_SPRINT_REPORT.md` con evidencia y riesgos residuales.

## 4. Swagger Organization (Non-Functional)

- [ ] 4.1 Aplicar/ajustar tags de dominio para agrupacion visual en Swagger.
- [ ] 4.2 Ajustar summaries/descriptions cuando falten, sin tocar contratos ni logica.
- [ ] 4.3 Verificar que no se alteren templates de rutas ni comportamiento runtime.

## 5. Non-Regression Validation

- [ ] 5.1 Ejecutar `dotnet build` y registrar resultado en `API_SPRINT_REPORT.md`.
- [ ] 5.2 Ejecutar `dotnet test` aplicable y registrar evidencia (o limitacion explicita).
- [ ] 5.3 Revisar diff final para confirmar:
- [ ] 5.4 Sin cambios en rutas legacy.
- [ ] 5.5 Sin cambios en payloads/contracts/AppResponses.
- [ ] 5.6 Sin cambios de frontend.

## 6. Closure

- [ ] 6.1 Confirmar frase obligatoria en reporte: `Sin cambios de frontend ni de rutas legacy.`
- [ ] 6.2 Actualizar `sync.md` con estado de avance.
- [ ] 6.3 Dejar change listo para `openspec validate` y revision PR.
