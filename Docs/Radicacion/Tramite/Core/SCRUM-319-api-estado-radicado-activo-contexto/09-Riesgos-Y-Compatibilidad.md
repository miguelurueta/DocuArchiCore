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
- Confundir la ruta efectiva de una tarea activa con la ruta configurada del tipo documental.
- Consumidores existentes que leen `ContextoDocumental.IdRutaWorkflow` durante la migración.

## Mitigaciones

- Tests focales cubren multiples activos, sin activo, error repository y claims.
- E2E real valida API/BD reales.
- Query parametrizada con `QueryOptions.RawParameters`.
- `data.IdRutaWorkflow` es el valor canónico; `IdRutaWorkflowConfigurada` no se usa como
  fallback y el campo anidado permanece como alias temporal con igualdad validada.
- Retirar el alias exige una versión de contrato o aprobación explícita de breaking change.

La validación local de SCRUM-365 debe complementarse con CI y evidencia del artefacto
mergeado antes del despliegue.
