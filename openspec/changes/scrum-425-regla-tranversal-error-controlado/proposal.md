## Why
SCRUM-425 exige que los prompts de APIs nuevas o cambios al manejo de errores requieran diagnóstico seguro, preservación de causa y compatibilidad. El revisor anterior comprobaba principalmente nombres de campos.

## What Changes
- Fuente normativa ERR-01 a ERR-08 e instrucciones/plantilla del coordinador.
- Detección acotada de alcance, normalización y hallazgos accionables.
- Fixtures locales y documentación de límites, preservando reporte y exit codes.
- Ampliación solicitada: instrucciones de construcción y gate de evidencia de implementación ERR-01..08, reutilizando la revisión arquitectónica de publicación. Todas las revisiones futuras declaran aplicabilidad; APIs aportan código, pruebas y resultados verificables.

## Capabilities
### New Capabilities
- jira-scrum-425: Revisión textual de requisitos de diagnóstico API.
### Modified Capabilities
- None.

## Impact
Solo DocuArchiCore: Tools/jira-open, instrucciones, Docs y OpenSpec. Sin cambios de APIs, DTOs, servicios, repositorios ni SQL. Referencias: openspec/context/OPSXJ_BACKEND_RULES.md y Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-425.
Las pruebas son locales: sin Jira/GitHub, login ni E2E runtime.
