# Documento Tecnico Frontend

## Objetivo Frontend

No aplica integracion directa de frontend. SCRUM-324 no expone endpoint ni modifica payloads UI.

## Alcance UI

No hay formularios, botones, tablas ni rutas nuevas para React.

## Valores Que Frontend Debe Conservar

No aplica. La trazabilidad ocurre entre servicios internos mediante `operationId`, `stableSourceId` y `docprocJobId`.

## Manejo De Errores

No aplica manejo UI directo. Si un endpoint existente expone resultados historicos en una fase posterior, debe traducir `low_quality`, `pending_ocr`, `unsupported`, `failed` y `skipped_duplicate` como estados no indexados completamente.

## Checklist

- No consumir este servicio desde frontend.
- No enviar texto documental desde UI para esta persistencia.
- No registrar contenido documental en consola o local storage.
