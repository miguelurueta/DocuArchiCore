# Riesgos y compatibilidad

## Compatibilidad

El POST canónico y la rama ManualConnector permanecen vigentes. El DTO de Radicación conserva significado público aunque las columnas físicas legacy tengan nombres cruzados. No se migra histórico productivo.

## Riesgos

- Un key ring no compartido invalida previews entre réplicas.
- Datos ambiguos o responsables sin relación Workflow bloquean la terminación por diseño.
- La consulta HTTP de bandeja requiere credencial separada de Carolina; la persistencia operacional sigue siendo verificable.
- Repository, Services y Core requieren publicación coordinada para no desplegar versiones incompatibles.
- Los radicados de prueba `2600466700069` y `2600466700070` se cerraron antes de la corrección del
  marcador legacy; no deben presentarse como evidencia de esa invariante. La corrección no altera
  retrospectivamente registros ya comprometidos.
- El radicado `2600466700071` fue contaminado por preparación SQL y no constituye evidencia E2E
  válida. Se conserva sólo para auditoría forense y fue reemplazado por la ejecución no invasiva
  aprobada sobre `2600466700073`.
- Los registros productivos abiertos previos a la corrección pueden carecer de selección o vínculos
  técnicos. La compatibilidad se limita a ManagedDestination, sólo acepta nulos/cero y rechaza todo
  vínculo contradictorio; no requiere migrar el histórico.

## Mitigaciones

TTL corto, fingerprint recalculado, cardinalidad `Limit=2`, SQL parametrizado, transacción, idempotencia, feature flag, pruebas de regresión y E2E real.

## Rollback

Deshabilitar `RADICACION_TERMINATION_POLICY` y revertir PRs en orden API → Services → Repository → DTOs → Models. No revertir manualmente estados ya confirmados; respetar auditoría e idempotencia.
