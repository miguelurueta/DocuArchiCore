# FE 06 - Auditoria de snapshots y drift de configuracion

## Contexto

El backend debe exponer snapshots de configuracion OCR/Office y drift entre configuracion historica y configuracion actual. El frontend debe permitir auditar sin mostrar JSON sensible crudo.

## Objetivo

Implementar la tab `Auditoria` para:

- buscar snapshots;
- ver detalle sanitizado;
- comparar drift;
- detectar fallback recurrente;
- relacionar fallos con cambios de configuracion.

## Componentes Esperados

```text
components/auditoria/ContextoHistoricoAuditoriaTab.tsx
components/auditoria/SnapshotsTable.tsx
components/auditoria/SnapshotDetailDrawer.tsx
components/auditoria/DriftComparisonPanel.tsx
components/auditoria/FallbacksPanel.tsx
hooks/useContextoHistoricoSnapshots.ts
hooks/useContextoHistoricoDrift.ts
services/contextoHistoricoAuditoria.service.ts
types/contextoHistoricoAuditoria.types.ts
adapters/contextoHistoricoAuditoriaAdapter.ts
```

## Endpoints de Referencia

```text
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/snapshots
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/snapshots/{processorType}/{jobId}
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/drift
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/drift/operation/{operationId}
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/fallbacks
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/auditoria
```

## UI

Snapshots:

- processorType;
- jobId;
- operationId;
- profileKey;
- provider;
- usedFallback;
- fallbackReason;
- snapshotHash;
- resolvedAt;
- status.

Drift:

- campo;
- valor historico sanitizado;
- valor actual sanitizado;
- severidad;
- recomendacion;
- requiere reproceso.

Fallbacks:

- frecuencia;
- razon;
- processorType;
- periodo;
- impacto.

## Reglas

- No mostrar `SelectedConfigJson` raw.
- Mostrar snapshot normalizado.
- Enmascarar paths y valores sensibles.
- No mostrar SQL ni contenido documental.
- Permitir copiar `operationId`, `jobId`, `snapshotHash`, no payload completo.

## Estados

- snapshot ausente;
- snapshot invalido;
- drift critico;
- fallback recurrente;
- configuracion corregida posterior al fallo;
- sin hallazgos.

## Testing

Vitest:

- adapter parsea snapshot normalizado;
- drift se ordena por severidad;
- raw JSON sensible no se renderiza;
- drawer abre/cierra sin perder filtros.

Playwright:

- buscar por operationId;
- abrir snapshot;
- ver drift;
- confirmar sanitizacion.
