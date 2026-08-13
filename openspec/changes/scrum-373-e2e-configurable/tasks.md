## 1. Descubrimiento y arquitectura

- [x] 1.1 Revisar SCRUM-373 y confirmar que el alcance es E2E configurable, reutilizable y descubrible.
- [x] 1.2 Inspeccionar el agente E2E, runners SCRUM-293/325/362/364, carga, concurrencia, documentación y puntos mínimos de OPSXJ.
- [x] 1.3 Confirmar repositorio único y no aplicabilidad de tablas, Controllers, DTOs, Models, Services, Repositories, AutoMapper, DI y API de producto.
- [x] 1.4 Leer `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md` y aplicar sus reglas de documentación, seguridad y separación de responsabilidades.

## 2. Especificación

- [x] 2.1 Refinar propuesta, diseño y especificación con requisitos testeables para inventario, escenarios, carga por identidad y OPSXJ.
- [x] 2.2 Incluir referencia a `openspec/context/OPSXJ_BACKEND_RULES.md` y registrar las reglas no aplicables a capas backend.
- [x] 2.3 Definir la ruta documental `Docs/Architecture/AgentePruebasE2E/Core/SCRUM-373-e2e-configurable-reutilizable/`.

## 3. Inventario local

- [x] 3.1 Implementar módulo y comando `e2e:inventory` sin red, configuración local ni secretos.
- [x] 3.2 Clasificar evidencia derivada y recomendaciones estables por ámbito.
- [x] 3.3 Agregar pruebas de detección de runners, cobertura vacía, orden y sanitización.

## 4. Escenarios declarativos seguros

- [x] 4.1 Implementar esquema versionado, cargador y validación de escenarios sin secretos.
- [x] 4.2 Implementar `scenario:dry` y `scenario:run` reutilizando autenticación, HTTP, contrato, enmascaramiento y reporte existentes.
- [x] 4.3 Asegurar claims requeridos/prohibidos, expectativas HTTP/contrato y manipulación body/query/header controlada.
- [x] 4.4 Agregar denegación predeterminada de mutaciones y aprobaciones explícitas para mutación/destrucción.
- [x] 4.5 Agregar ejemplo RBAC no ejecutable automáticamente y pruebas unitarias del runner y esquema.

## 5. Carga y concurrencia por identidad

- [x] 5.1 Agregar perfiles de autenticación locales y resolución segura de alias.
- [x] 5.2 Implementar `--auth-per-user` con perfiles suficientes y tokens aislados por usuario virtual.
- [x] 5.3 Actualizar reportes y pruebas para distinguir token único de identidades aisladas.

## 6. Integración ligera con OPSXJ

- [x] 6.1 Actualizar la tarea E2E generada para exigir inventario y evidencia de decisión, sin ejecución automática.
- [x] 6.2 Actualizar el validador de prompts y sus pruebas PowerShell para requerir exploración E2E documentada.

## 7. Documentación técnica

- [x] 7.1 Actualizar `Tools/e2e-agent/README.md` y documentación de carga/configuración con comandos exactos y límites.
- [x] 7.2 Crear resumen, arquitectura, modelo de escenarios, comandos, estrategia de pruebas e integración OPSXJ bajo la carpeta SCRUM-373.
- [x] 7.3 Documentar que una prueba unitaria de concurrencia no equivale a una E2E HTTP multiidentidad.

## 8. Validación

- [x] 8.1 Ejecutar pruebas Node focales y regresiones de carga/concurrencia.
- [x] 8.2 Ejecutar las pruebas PowerShell focales de OPSXJ y `openspec.cmd validate scrum-373-e2e-configurable --strict`.
- [x] 8.3 Ejecutar `e2e:inventory` real local; no ejecutar E2E viva sin ambiente autorizado y documentar esa limitación.

## 9. Revisión y publicación

- [x] 9.1 Ejecutar revisión arquitectónica sobre el diff, registrar `architecture-review.json` ligado a HEAD y corregir blockers.
- [ ] 9.2 Ejecutar `opsxj:orchestrate:publish` únicamente con revisión aprobada y vigente. <!-- opsxj:post-publish -->
- [ ] 9.3 Entregar archivos, pruebas, documentación, evidencia y riesgos residuales. <!-- opsxj:post-publish -->
