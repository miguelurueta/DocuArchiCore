# FE 04 - Fallidos, integridad y artefactos de Contexto Historico

## Contexto

El soporte administrativo necesita diagnosticar fallos, integridad y artefactos sin acceso directo a SQL ni filesystem.

## Objetivo

Implementar tabs:

- `Fallidos`;
- `Integridad`;
- `Artefactos`.

## Componentes Esperados

```text
components/ContextoHistoricoFallidosTab.tsx
components/ContextoHistoricoIntegridadTab.tsx
components/ContextoHistoricoArtefactosTab.tsx
components/ContextoHistoricoRiskBadge.tsx
hooks/useContextoHistoricoFallidos.ts
hooks/useContextoHistoricoIntegridad.ts
hooks/useContextoHistoricoArtefactos.ts
services/contextoHistoricoDiagnostico.service.ts
types/contextoHistoricoDiagnostico.types.ts
adapters/contextoHistoricoDiagnosticoAdapter.ts
```

## Endpoints de Referencia

```text
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/fallidos
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/integridad
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/artefactos
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/artefactos/resumen
```

## UI Fallidos

Tabla con:

- errorCode;
- categoria;
- processorType;
- operationId;
- idRespuestaRadicado;
- documentContextId;
- primer/ultimo fallo;
- cantidad;
- retryable;
- mensaje sanitizado.

Filtros:

- errorCode;
- estado;
- processorType;
- retryable;
- fechas;
- operationId.

## UI Integridad

Mostrar hallazgos por severidad:

- critico;
- alto;
- medio;
- bajo;
- informativo.

Agrupar por:

- documentos sin fragmentos;
- fragmentos sin hash;
- eventos sin operationId;
- jobs sin snapshot;
- artefactos huerfanos;
- mismatch docproc/contexto historico.

## UI Artefactos

Tabla/panel con:

- artifactId;
- processorType;
- artifactType;
- sizeBytes;
- mimeType;
- hash;
- accessPolicy;
- storageProvider;
- sanitizedLocation;
- jobId;
- operationId.

No mostrar:

- internalPath;
- physicalPath;
- rootPath;
- bytes;
- base64;
- URLs firmadas.

## Acciones

Solo lectura en esta fase:

- refrescar;
- copiar `requestId`;
- copiar `operationId`;
- exportar metadata sanitizada si existe contrato backend.

No ejecutar retries desde estas tabs.

## Testing

Vitest:

- adapters clasifican severidad;
- paths sensibles se bloquean;
- fallidos retryable se muestran sin ejecutar accion;
- artefactos sin hash se marcan.

Playwright:

- navegar tabs;
- aplicar filtros;
- verificar que no hay paths fisicos ni contenido documental;
- validar vacios y errores 403.
