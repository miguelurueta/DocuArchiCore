# Riesgos y compatibilidad

## Compatibilidad

El contrato HTTP/JSON, controller, OpenAPI, DTO público y wrapper no cambian. Tampoco cambian
frontend, esquema, Repository, `CloseRadication` ni el motor de terminación Workflow.

## Riesgos residuales

- `WorkflowManagedDestination` falla cerrado hasta disponer de un resolvedor compartido con token
  opaco revalidable.
- El GET es un preview; el comando posterior debe repetir autorización y estado.
- SCRUM-379/390 aportan E2E live del motor y preview subyacentes, pero no constituyen una nueva
  corrida live del ensamblaje HTTP SCRUM-417. La capa añadida tiene 23 pruebas focales.
- La autenticación local actual exige segundo factor; no se leyó ni reutilizó el OTP generado.

## Rollback

Deshabilitar `FeatureFlags:RADICACION_TERMINATION_POLICY` o revertir, en orden inverso, API,
Services y Models. No existe migración ni estado de negocio nuevo que compensar.
