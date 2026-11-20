## Why

SCRUM-495 crea una búsqueda de radicados por consecutivo para la plantilla seleccionada. El consumidor necesita una identidad documental y contexto reconocible sin depender de los filtros configurables de Consulta Previa ni de una tabla fija.

## What Changes

- Añadir `POST /api/radicacion/radicados/autocomplete` autenticado y de sólo lectura, con request, respuestas y errores del contrato v1 de Prompt BE-05.
- Reutilizar resolución documental SCRUM-491 y selector operativo SCRUM-496; validar plantilla/tipo, tabla y esquema antes de buscar.
- Buscar contiene literal, ordenar establemente y calcular `hasMore` con `limite+1` identidades válidas, conservando contexto y fecha civil.
- Planificar pruebas HTTP Production, E2E real con login/API/MySQL local, coste de consulta y regresiones del detalle/alta. Registrar LEG y revisión manual de nombres de tipos separadas.

## Capabilities

### New Capabilities

- `jira-scrum-495`: autocomplete documental por plantilla seleccionada, contrato v1, aislamiento, diagnóstico seguro y aceptación verificable.

### Modified Capabilities

Ninguna. Detalle, alta y las acciones existentes conservan sus contratos; su compatibilidad se verifica como regresión.

## Impact

- `DocuArchi.Api`: controller, binding local, DI modular y OpenAPI.
- `MiApp.DTOs`: request/data/item nuevos con JSON explícito.
- `MiApp.Models`: criterios y resultados internos de búsqueda documental.
- `MiApp.Repository`: lectura parametrizada del componente Radicador/Radicados/Autocomplete.
- `MiApp.Services`: reglas de búsqueda y catálogo de errores del nuevo endpoint.
- `DocuArchiCore`: coordinación, pruebas, contrato de traspaso y documentación propia por SCRUM.

Contexto: `openspec/context/multi-repo-context.md`, `openspec/context/OPSXJ_BACKEND_RULES.md` y `sync.md`. Priman AGENTS, las normas LEG/ERR/DOC actuales y las instrucciones del usuario: DI modular, MySQL local sin Docker y React fuera de implementación. No se crean tablas, migraciones, permisos de propietario ni se modifican datos históricos. El refinamiento no acredita implementación ni E2E ejecutada.

Fuente funcional: `Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-05-autocomplete-radicados.md` y su contrato/exploración/guía vinculados. Carpeta propia: `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/`.
