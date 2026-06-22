# Riesgos Y Compatibilidad

## Riesgos

- El endpoint depende de que el read model ya exista y este poblado.
- La prueba focal no pudo ejecutarse por `EmailContractsTests.cs`, bloqueo previo al cambio.
- `fragments_json` se interpreta como lista simple de strings en esta fase base.
- Sin backfill ni incremental, `contextStatus` refleja solo datos ya preparados.

## Compatibilidad

- No se modifica ningun endpoint existente.
- No se cambia estructura de tablas.
- No se introducen dependencias externas.
- No se devuelve contenido documental completo ni paths.

## Decisiones Pendientes

- Definir gobierno completo de estados y calidad en prompt posterior.
- Implementar backfill e indexacion incremental en prompts posteriores.
- Definir contrato final de fragmentos cuando exista extractor documental.
