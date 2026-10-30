## Why

El alta de Radicación resuelve la identidad Workflow desde el destinatario, mientras la autorización posterior identifica al actor autenticado por Relacion_Gestion. Una tarea nueva puede quedar con propietario y actividad de otra persona. SCRUM-485 corrige esa preparación sin reasignar tareas históricas.

## What Changes

- Resolver la identidad única del actor usando la consulta canónica de autorización y contrastar su relación de Gestión.
- Validar cuenta, grupo, actividad, ruta y propietario específico de flujo antes del alta.
- Mantener separados radicador, propietario inicial y destinatario responsable de respuesta; preservar módulo 3 y tareas existentes.
- Añadir diagnóstico compatible, pruebas focales, HTTP Production, persistencia aislada y escenario E2E; documentar bloqueos reales.

## Capabilities

### New Capabilities
- jira-scrum-485: Propietario inicial Workflow coherente con el actor de Radicación.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-485
- OpenSpec change path: openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Contexto multi-repo: openspec/context/multi-repo-context.md.
- Implementación propuesta: MiApp.Services y ampliación focal de MiApp.Repository. DocuArchi.Api se revisa y prueba como frontera HTTP; no se demuestra necesidad de cambiar controller ni DI. Sin cambios de DTOs públicos ni esquemas.
- Documentación propia: Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/.
- Legibilidad de metodos: Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08).
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
