# Documento técnico para frontend

## Objetivo y seguridad

Frontend debe resolver primero el contexto y usar exactamente sus valores para consultar documentos. Nunca debe inferir gabinete/campo ni habilitar eliminación por recibir `SourceModule`; el backend revalida claims y políticas.

## Tabla De Flujo

| Paso | Acción | Conserva | Estado UI |
|---|---|---|---|
| 1 | GET contexto | radicado, tipo, fuente | loading-context |
| 2 | Guardar data canónica | gabinete, campo, scope, sourceModule | context-ready |
| 3 | POST listado | contexto + página/filtros | loading-documents |
| 4 | Renderizar Rows | rowId, Values, Meta, Pagination | ready/empty |

Campos obligatorios para el segundo paso: `NombreGabinete`, `CampoRadicado`, `Radicado`, `DocumentRelationScope` y `SourceModule`. Al cambiar radicado o fuente se descarta el contexto previo y se reinicia Page a 1.

## Request y Response

Request 1: radicado y fuente explícita. Response 1: contexto canónico. Request 2: contexto, vista y paginación. Response 2: `Rows` y `Pagination`.

## Valores Que Frontend Debe Conservar

Radicado, `NombreGabinete`, `CampoRadicado`, `DocumentRelationScope`, `SourceModule`, página y tamaño de página durante la consulta activa.

## Estados UI

Estados recomendados: idle, resolving, loading, ready, empty, forbidden, not-found, conflict y error. No reintentar un 409 con otra fuente automática. Un 401 conduce al flujo de sesión; 404 muestra no encontrado; 500 configuración requiere soporte.

## Manejo De Errores

Usar HTTP y el primer código funcional del envelope; preservar requestId para soporte y no mostrar detalles internos.

Ejemplo E2E: radicado `2600466700062` → contexto 200 → listado 200 → tres documentos. Tipos TypeScript deben modelar propiedades del envelope y tolerar la convención vigente de las estructuras UI. Checklist: token presente, query explícita, contexto renovado, scope `documentsOnly`, filas y total consistentes.
