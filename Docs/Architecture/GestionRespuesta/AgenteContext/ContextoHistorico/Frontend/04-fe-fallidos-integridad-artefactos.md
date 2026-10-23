# FE 04 - Fallidos, integridad y artefactos de Contexto Historico

## Integración obligatoria con núcleo OCR — 2026-10-23

Leer y aplicar [contrato común de administración](../Contrato-Administracion-Historica-Nucleo-OCR.md) antes de implementar. Forma parte de este prompt y debe acompañar cualquier traspaso o publicación en Jira.

Usar /admin/consultas para fallidos/integridad/artefactos y /admin/artefactos/resumen solo para la proyección específica de BE-13. Distinguir pendiente/excluido/pausado de fallo; no ofrecer reintento que API/política no permitan ni recomendar purga por asociación histórica ausente.

Cerrar esta entrega con pruebas de su frontera y documentación por SCRUM; distinguir contrato propuesto, código implementado y comportamiento probado. No cambiar APIs/consumidores ajenos ni certificar integración por una revisión textual.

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
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/fallidos
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/integridad
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/artefactos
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

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Alcance: consumir contratos publicados; no implementar APIs .NET ni modificar contratos backend desde esta entrega. Reutilizar tratamiento de errores existente, mostrar mensaje funcional autorizado y correlación segura; probar compatibilidad con módulos existentes. La evidencia ERR-01..08 del proveedor se enlaza, no se certifica desde React.

## DOCUMENTACION TECNICA Y VERIFICACION

Crear carpeta técnica propia por SCRUM según convención del repo React, con 01-Resumen.md, 02-Cambios-Tecnicos.md, 04-Contratos.md, 05-Pruebas.md y 06-Observabilidad.md. Documentar funciones, parámetros, retorno y errores, rutas/DTOs/permisos consumidos y commits backend. Inventariar pruebas existentes antes de extenderlas. Ejecutar build/typecheck y pruebas unit/focal Vitest y E2E Playwright según impacto; reportar comandos y límites, sin confundir mocks con API real. No registrar passwords, tokens, SQL sensible ni contenido documental. Entregar archivos, contratos consumidos, evidencia y bloqueos.
