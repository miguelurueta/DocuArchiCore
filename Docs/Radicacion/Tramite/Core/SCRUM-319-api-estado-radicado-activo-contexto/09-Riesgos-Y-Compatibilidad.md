# Riesgos Y Compatibilidad

## Compatibilidad

- Endpoint nuevo; no rompe endpoints existentes.
- No cambia contrato de listado de pendientes.
- No modifica estados.
- No usa ASMX.
- No usa Session legacy.

## Riesgos Residuales

- Si existen multiples activos estado 0, se retorna el mas reciente y se marca `multiple-active-warning`; la correccion de datos queda fuera de alcance.
- `ContextoDocumental` depende de datos disponibles en `tipo_doc_entrante` y `system_plantilla_radicado`.

## Mitigaciones

- Tests focales cubren multiples activos, sin activo, error repository y claims.
- E2E real valida API/BD reales.
- Query parametrizada con `QueryOptions.RawParameters`.
