# Riesgos Y Compatibilidad

## Compatibilidad

- El request mantiene campos existentes.
- El response agrega campos sin remover propiedades previas.
- `failed` interno se publica como `partial` para evitar estado publico no aceptado en consultas exitosas.

## Riesgos Residuales

- El DTO histórico conserva `List<string>`. Con SCRUM-430 habilitado, el lector admite además el formato estructurado persistido y conserva los IDs originales para citas comunes; sin versión/extracción verificable devuelve contexto parcial sin esas citas. El productor actual todavía no garantiza esa procedencia completa. Véanse [riesgos y activación de SCRUM-430](../../../Core/SCRUM-430-agentcontext-contrato-transversal/09-Riesgos-Y-Compatibilidad.md).
- Las pruebas originales de contrato/código son estáticas. La E2E live con login real se ejecutó posteriormente y pasó durante SCRUM-430, con el flag apagado; el bloque nuevo se verificó por separado con datos sintéticos aislados. Véase [verificación posterior](07-Pruebas.md#verificación-posterior-de-compatibilidad--scrum-430).
