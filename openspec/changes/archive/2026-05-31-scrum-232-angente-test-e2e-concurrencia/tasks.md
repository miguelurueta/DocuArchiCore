## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-232 y confirmar que el alcance es `ANGENTE-TEST-E2E-CONCURRENCIA`.
- [x] 1.2 Confirmar que el impacto funcional es `Tools/e2e-agent` y documentacion relacionada, sin crear Controllers/DTOs/Models .NET.
- [x] 1.3 Confirmar que no se requiere estructura de tabla ni acceso directo a base de datos.

## 2. Specs

- [x] 2.1 Completar `specs/jira-scrum-232/spec.md` con requisitos finales de carga ligera.
- [x] 2.2 Incluir referencia explicita a `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 2.3 Verificar escenarios testables por requisito.

## 3. Application

- [x] 3.1 Agregar comandos `flow:load` y `probe:load` al CLI y `package.json`.
- [x] 3.2 Implementar guardas de carga, validacion de parametros y limites seguros.
- [x] 3.3 Implementar scheduler concurrente liviano para usuarios virtuales e iteraciones.
- [x] 3.4 Implementar metricas de carga, percentiles, throughput y error rate.
- [x] 3.5 Integrar `flow:load` con planner generico, `input-file`, placeholders y validacion existente.
- [x] 3.6 Integrar `probe:load` con discovery Swagger, filtros y probe tecnico existente.
- [x] 3.7 Generar reportes JSON/HTML por carpeta unica de ejecucion.

## 4. Documentation

- [x] 4.1 Crear `Tools/e2e-agent/docs/LOAD_TESTING.md`.
- [x] 4.2 Actualizar `Tools/e2e-agent/README.md` con comandos de carga ligera.
- [x] 4.3 Actualizar guia de configuracion con seccion `load`.

## 5. Test

- [x] 5.1 Agregar pruebas unitarias de guardas, scheduler, metricas, placeholders y reportes.
- [x] 5.2 Ejecutar `npm.cmd --prefix Tools/e2e-agent test`.
- [x] 5.3 Ejecutar `openspec.cmd validate scrum-232-angente-test-e2e-concurrencia`.
- [x] 5.4 Publicar cambios en la rama del SCRUM y dejar PR actualizado.
