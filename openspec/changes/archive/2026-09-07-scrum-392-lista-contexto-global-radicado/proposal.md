## Why

Los consumidores documentales necesitan obtener un contexto canónico de un
radicado sin depender de sesión legacy ni inferir su origen. También se requiere
un modo `CONSULTA` estrictamente de lectura que no pueda elevar privilegios al
manipular parámetros del cliente.

## What Changes

- Agregar `GET /api/gestor-documental/radicados/{radicado}/contexto-documental`.
- Resolver explícitamente contextos `RADICACION` y `WORKFLOW`, sin fallback ni
  precedencia implícita.
- Incorporar la política central `CONSULTA -> consulta -> documentsOnly` y
  limitar permisos efectivos a `pdf.view` y `pdf.zoom`.
- Revalidar identidad, contexto, acceso al recurso y capacidad en listado,
  visualización y mutaciones; no implementar `contextToken` en v1.
- Sembrar configuración MySQL 5.1 idempotente, sin tablas nuevas ni asignación
  masiva de perfiles.
- Entregar contratos, errores sanitizados, DI modular, Swagger, pruebas y
  documentación técnica end-to-end.

## Capabilities

### New Capabilities
- jira-scrum-392: Contexto documental global y modo CONSULTA de solo lectura.

### Modified Capabilities
- listado-documentos-radicado: valida el contexto canónico y elimina acciones
  mutables para CONSULTA.
- permisos-visor-pdf: incorpora la implementación `consulta` con allowlist
  máxima posterior a la precedencia configurada.
- visualizacion-documento: revalida permiso y pertenencia antes de emitir URL
  temporal.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-392
- OpenSpec change path: openspec/changes/scrum-392-lista-contexto-global-radicado/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
