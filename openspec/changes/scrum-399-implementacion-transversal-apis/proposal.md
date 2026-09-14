## Why

SCRUM-399 requiere consolidar transversalmente la documentación, trazabilidad y validación automática de la API de cálculo de retención ya implementada y publicada por SCRUM-398, evitando duplicar código o pruebas E2E sin cambios funcionales.

## What Changes

- Documentar el flujo real Cliente → Controller → Service → Repository → Respuesta con firmas, decisiones, seguridad, filtros y errores comprobados contra el código.
- Incorporar un contrato automático que valide sintaxis del diagrama y correspondencia estructural de sus símbolos.
- Reutilizar la evidencia E2E real de SCRUM-398 mientras no cambien API, Service, Repository, DTO, DI o persistencia.
- Registrar build, pruebas focales/documentales y riesgos o elementos no verificables.
- No modificar lógica de aplicación ni crear implementaciones duplicadas en repositorios satélite.

## Capabilities

### New Capabilities
- `jira-scrum-399`: validación y documentación transversal de la API de retención archivística existente.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-399
- OpenSpec: `openspec/changes/scrum-399-implementacion-transversal-apis/`
- Documentación: `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-399-instrumentos-calculo-retencion/`
- Pruebas: infraestructura documental existente en `tests/TramiteDiasVencimiento.Tests/`
- Repositorios satélite: trazabilidad solamente; no requieren cambios funcionales ni PR.
