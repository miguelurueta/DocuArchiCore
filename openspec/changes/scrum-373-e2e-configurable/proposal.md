## Why

`Tools/e2e-agent/` ya concentra probes, flujos declarativos, runners E2E vivos, pruebas de carga y reportes. La evidencia útil está fragmentada entre los archivos de prueba, los módulos del agente y la documentación; por eso una solicitud de E2E puede ignorar capacidades existentes y proponer un runner paralelo o una prueba no real.

Además, `load.authPerUser` se normaliza y se reporta, pero la carga actual reutiliza un token de login para todos los usuarios virtuales. No puede presentarse como concurrencia entre identidades o perfiles RBAC.

## What Changes

- Agregar un inventario local, determinista y sin red en `Tools/e2e-agent` para encontrar runners, flujos, carga, concurrencia y documentación por ámbito funcional.
- Agregar escenarios declarativos versionados para E2E semánticas —en especial autorización y resultados negativos— reutilizando la autenticación, cliente HTTP, validación de contrato, enmascaramiento y reportes existentes.
- Implementar de forma real `authPerUser` para carga: cada usuario virtual recibe un perfil local y un login aislado; los tokens no se comparten entre usuarios virtuales.
- Actualizar la tarea y el validador de prompts de `opsxj:orchestrate:new` para exigir la decisión y evidencia de exploración E2E, sin ejecutar Node, API, login ni base de datos desde el orquestador.
- Crear documentación técnica y comandos reproducibles en `Docs/Architecture/AgentePruebasE2E/Core/SCRUM-373-e2e-configurable-reutilizable/`.

## Non-goals

- No se modifica `DocuArchi.Api`, su hosting, HTTPS, logging, SQL, datos, perfiles ni permisos.
- No se reemplazan runners `*.live.e2e.test.js` existentes.
- No se ejecuta una E2E viva sin configuración local y autorización explícita.
- No se añade un framework o cliente HTTP paralelo.

## Capabilities

### New Capabilities

- `e2e-inventory`: descubrimiento local y sanitizado de cobertura y comandos E2E reutilizables.
- `e2e-declared-scenarios`: validación, planificación y ejecución segura de escenarios semánticos versionados.
- `e2e-load-identities`: carga con perfiles y tokens aislados por usuario virtual.

### Modified Capabilities

- `opsxj-orchestrate-new`: orientación y validación de trazabilidad E2E; no ejecución E2E.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-373
- Repositorio impactado: `DocuArchiCore` únicamente.
- Rutas principales: `Tools/e2e-agent/`, `Tools/jira-open/opsxj.ps1`, pruebas asociadas y documentación técnica.
- No hay cambios en controllers, DTOs, models, services, repositories, DI ni contratos HTTP de la aplicación.
