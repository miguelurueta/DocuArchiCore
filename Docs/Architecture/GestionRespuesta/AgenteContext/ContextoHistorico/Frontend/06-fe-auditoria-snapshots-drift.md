# FE 06 - Auditoria de snapshots y drift de configuracion

## Integración obligatoria con núcleo OCR — 2026-10-23

Leer y aplicar [contrato común de administración](../Contrato-Administracion-Historica-Nucleo-OCR.md) antes de implementar. Forma parte de este prompt y debe acompañar cualquier traspaso o publicación en Jira.

Consumir snapshots existentes por job/procesador y comparar con configuración actual sin reconstruir pasado. Distinguir drift de configuración y cambio de versión/evidencia documental. Respetar permiso auditoría y ámbito; ausencia de snapshot es estado explícito, no objeto fabricado.

Cerrar esta entrega con pruebas de su frontera y documentación por SCRUM; distinguir contrato propuesto, código implementado y comportamiento probado. No cambiar APIs/consumidores ajenos ni certificar integración por una revisión textual.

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

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Alcance: consumir contratos publicados; no implementar APIs .NET ni modificar contratos backend desde esta entrega. Reutilizar tratamiento de errores existente, mostrar mensaje funcional autorizado y correlación segura; probar compatibilidad con módulos existentes. La evidencia ERR-01..08 del proveedor se enlaza, no se certifica desde React.

## DOCUMENTACION TECNICA Y VERIFICACION

Crear carpeta técnica propia por SCRUM según convención del repo React, con 01-Resumen.md, 02-Cambios-Tecnicos.md, 04-Contratos.md, 05-Pruebas.md y 06-Observabilidad.md. Documentar funciones, parámetros, retorno y errores, rutas/DTOs/permisos consumidos y commits backend. Inventariar pruebas existentes antes de extenderlas. Ejecutar build/typecheck y pruebas unit/focal Vitest y E2E Playwright según impacto; reportar comandos y límites, sin confundir mocks con API real. No registrar passwords, tokens, SQL sensible ni contenido documental. Entregar archivos, contratos consumidos, evidencia y bloqueos.
