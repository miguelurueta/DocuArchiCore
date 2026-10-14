# Riesgos y compatibilidad

## Compatibilidad

El contrato HTTP/JSON, controller, OpenAPI, DTO público y wrapper no cambian. Tampoco cambian
frontend, esquema, consultas Repository, `CloseRadication` ni el motor de terminación Workflow.
Repository sólo cambia la forma CLR de la fila read-only para compatibilidad de materialización.

## Riesgos residuales

- `WorkflowManagedDestination` falla cerrado hasta disponer de un resolvedor compartido con token
  opaco revalidable.
- El GET es un preview; el comando posterior debe repetir autorización y estado.
- La E2E SCRUM-417 usa un fixture técnico desechable cuando no existe una fila natural; el riesgo se
  limita con IDs nuevos, snapshots, cleanup obligatorio en `finally` y verificación de ausencia.
- Las ocho integraciones omitidas siguen condicionadas a contenedores; no se declaran ejecutadas.
- El preview usa ASP.NET Core Data Protection. En múltiples instancias todas deben montar el mismo
  key ring y conservar propósito/versión. La modalidad falla cerrado si
  `SharedKeyRingConfirmed=false` o si el TTL queda fuera de 30 segundos a 15 minutos.
- Operaciones debe verificar que la ruta persistente configurada sea realmente compartida antes de
  escalar a varios hosts. Perder o aislar claves invalida previews pendientes, no transiciones ya
  confirmadas.

## Rollback

Deshabilitar `FeatureFlags:RADICACION_TERMINATION_POLICY` o revertir, en orden inverso, API,
Services, Repository y Models. No existe migración ni estado de negocio nuevo que compensar.
