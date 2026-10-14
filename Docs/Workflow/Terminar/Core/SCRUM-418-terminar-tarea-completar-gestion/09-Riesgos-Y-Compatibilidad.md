# Riesgos y compatibilidad

## Compatibilidad

El POST canónico y la rama ManualConnector permanecen vigentes. El DTO de Radicación conserva significado público aunque las columnas físicas legacy tengan nombres cruzados. No se migra histórico productivo.

## Riesgos

- Un key ring no compartido invalida previews entre réplicas.
- Datos ambiguos o responsables sin relación Workflow bloquean la terminación por diseño.
- La consulta HTTP de bandeja requiere credencial separada de Carolina; la persistencia operacional sigue siendo verificable.
- Repository, Services y Core requieren publicación coordinada para no desplegar versiones incompatibles.

## Mitigaciones

TTL corto, fingerprint recalculado, cardinalidad `Limit=2`, SQL parametrizado, transacción, idempotencia, feature flag, pruebas de regresión y E2E real.

## Rollback

Deshabilitar `RADICACION_TERMINATION_POLICY` y revertir PRs en orden API → Services → Repository → DTOs → Models. No revertir manualmente estados ya confirmados; respetar auditoría e idempotencia.
