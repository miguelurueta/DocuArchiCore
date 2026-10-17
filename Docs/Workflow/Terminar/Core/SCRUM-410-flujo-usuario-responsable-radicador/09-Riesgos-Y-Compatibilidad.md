# Riesgos y compatibilidad

## Compatibilidad

- No cambia ruta HTTP.
- No cambia DTO request/response.
- No cambia DI.
- No cambia tablas.
- La rectificación SCRUM-419 cambia únicamente la columna fuente de
  `WorkflowVirtualDestinationRepository.ResponsibleUser`.
- El cambio es compatible con terminacion ordinaria de ruta y flujo existente.

## Riesgos residuales

| Riesgo | Estado |
|---|---|
| Falta E2E viva mutante para confirmar fixture real | Pendiente |
| Observabilidad por fase solicitada en prompt | Pendiente |
| Full reconstruct contra HEAD final | Pendiente |
| PR satelite `MiApp.Services` requerido antes del PR final | Pendiente |
| Colisión entre ID externo e interno capaz de producir usuario destino incorrecto | Corregida por fuente única, sin fallback |

## Criterio de rollback

Si la E2E real crea sucesor con actividad o usuario incorrecto, revertir los cambios de `MiApp.Services` y conservar tests/documentacion como evidencia del hallazgo.

